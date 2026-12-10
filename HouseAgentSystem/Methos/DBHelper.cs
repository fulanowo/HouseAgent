using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 数据库访问辅助类：负责 SqlConnection 的创建、打开与关闭，
    /// 并提供执行 SQL 的常用方法。
    /// 连接字符串优先读取 App.config 中 name = "HouseAgentSystemDB" 的配置项。
    /// </summary>
    public sealed class DBHelper : IDisposable
    {
        /// <summary>App.config 中 connectionStrings 的配置名称。</summary>
        public const string ConnectionName = "HouseAgentSystemDB";

        /// <summary>未配置 connectionStrings 时使用的默认连接字符串（LocalDB 实例 + Windows 身份验证）。</summary>
        private const string FallbackConnectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HouseAgentDB;Integrated Security=True;Connect Timeout=15";

        private static string _connectionString;
        private SqlConnection _connection;
        private SqlTransaction _transaction;
        private bool _disposed;

        /// <summary>
        /// 当前使用的连接字符串。为空时自动从 App.config 读取，读取不到则使用默认值。
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_connectionString))
                {
                    ConnectionStringSettings settings =
                        ConfigurationManager.ConnectionStrings[ConnectionName];
                    _connectionString =
                        settings != null && !string.IsNullOrWhiteSpace(settings.ConnectionString)
                            ? settings.ConnectionString
                            : FallbackConnectionString;
                }
                return _connectionString;
            }
            set { _connectionString = value; }
        }

        /// <summary>使用配置文件中的连接字符串创建实例。</summary>
        public DBHelper()
            : this(ConnectionString)
        {
        }

        /// <summary>使用指定的连接字符串创建实例。</summary>
        public DBHelper(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentNullException(nameof(connectionString), "数据库连接字符串不能为空。");
            }

            _connection = new SqlConnection(connectionString);
        }

        /// <summary>底层的 SqlConnection 对象，供特殊场景直接使用。</summary>
        public SqlConnection Connection
        {
            get { return _connection; }
        }

        /// <summary>连接是否已打开。</summary>
        public bool IsOpen
        {
            get { return _connection != null && _connection.State == ConnectionState.Open; }
        }

        /// <summary>当前事务，没有则为 null。</summary>
        public SqlTransaction Transaction
        {
            get { return _transaction; }
        }

        /// <summary>
        /// 打开数据库连接。如果连接已打开则不重复打开；如果连接已断开则先释放再重新打开。
        /// </summary>
        /// <returns>已打开的 SqlConnection。</returns>
        public SqlConnection Open()
        {
            ThrowIfDisposed();

            if (_connection == null)
            {
                _connection = new SqlConnection(ConnectionString);
            }

            if (_connection.State == ConnectionState.Broken)
            {
                _connection.Close();
            }

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }

        /// <summary>
        /// 关闭数据库连接。未结束的事务会被回滚并释放，连接能够被安全地重复调用关闭。
        /// </summary>
        public void Close()
        {
            if (_transaction != null)
            {
                try
                {
                    _transaction.Rollback();
                }
                catch (InvalidOperationException)
                {
                    // 事务已结束，忽略。
                }
                finally
                {
                    _transaction.Dispose();
                    _transaction = null;
                }
            }

            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }

        /// <summary>切换当前连接使用的数据库。</summary>
        public void ChangeDatabase(string databaseName)
        {
            ThrowIfDisposed();
            if (string.IsNullOrWhiteSpace(databaseName))
            {
                throw new ArgumentNullException(nameof(databaseName));
            }

            Open();
            _connection.ChangeDatabase(databaseName);
        }

        /// <summary>开启事务（会自动打开连接）。</summary>
        public SqlTransaction BeginTransaction()
        {
            ThrowIfDisposed();

            if (_transaction != null)
            {
                throw new InvalidOperationException("已经有活动的事务，请先提交或回滚。");
            }

            Open();
            _transaction = _connection.BeginTransaction();
            return _transaction;
        }

        /// <summary>提交当前事务。</summary>
        public void Commit()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("当前没有可以提交的事务。");
            }

            _transaction.Commit();
            _transaction.Dispose();
            _transaction = null;
        }

        /// <summary>回滚当前事务。</summary>
        public void Rollback()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("当前没有可以回滚的事务。");
            }

            _transaction.Rollback();
            _transaction.Dispose();
            _transaction = null;
        }

        /// <summary>执行增删改语句，返回受影响的行数。</summary>
        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(sql, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        /// <summary>执行查询并返回第一行第一列的值。</summary>
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(sql, parameters))
            {
                return command.ExecuteScalar();
            }
        }

        /// <summary>执行查询并把结果填充到 DataTable。</summary>
        public DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(sql, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        /// <summary>执行查询并返回 DataSet（适合多结果集）。</summary>
        public DataSet ExecuteDataSet(string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(sql, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet);
                return dataSet;
            }
        }

        /// <summary>
        /// 执行查询并返回 SqlDataReader。调用方负责关闭 Reader（使用 using）。
        /// 注意：Reader 未关闭前不能复用本连接。
        /// </summary>
        public SqlDataReader ExecuteReader(string sql, params SqlParameter[] parameters)
        {
            SqlCommand command = CreateCommand(sql, parameters);
            return command.ExecuteReader(CommandBehavior.Default);
        }

        /// <summary>创建并返回命令对象（已绑定连接与事务、已添加参数）。</summary>
        public SqlCommand CreateCommand(string sql, params SqlParameter[] parameters)
        {
            ThrowIfDisposed();
            if (string.IsNullOrWhiteSpace(sql))
            {
                throw new ArgumentNullException(nameof(sql), "SQL 语句不能为空。");
            }

            Open();

            SqlCommand command = _connection.CreateCommand();
            command.CommandText = sql;
            command.CommandType = CommandType.Text;
            command.CommandTimeout = 30;

            if (_transaction != null)
            {
                command.Transaction = _transaction;
            }

            if (parameters != null && parameters.Length > 0)
            {
                foreach (SqlParameter parameter in parameters)
                {
                    if (parameter == null)
                    {
                        continue;
                    }
                    if (parameter.Value == null)
                    {
                        parameter.Value = DBNull.Value;
                    }
                    command.Parameters.Add(parameter);
                }
            }

            return command;
        }

        /// <summary>创建查询参数（值为 null 时自动转换为 DBNull）。</summary>
        public static SqlParameter CreateParameter(string name, object value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name), "参数名不能为空。");
            }

            if (!name.StartsWith("@", StringComparison.Ordinal))
            {
                name = "@" + name;
            }

            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>创建带类型的查询参数。</summary>
        public static SqlParameter CreateParameter(string name, SqlDbType type, object value)
        {
            SqlParameter parameter = CreateParameter(name, value);
            parameter.SqlDbType = type;
            return parameter;
        }

        /// <summary>
        /// 如果连接字符串中指定的数据库不存在，则自动创建（连接到 master 执行 CREATE DATABASE）。
        /// </summary>
        public static void EnsureDatabaseExists()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConnectionString);
            string databaseName = builder.InitialCatalog;

            if (string.IsNullOrWhiteSpace(databaseName))
            {
                throw new InvalidOperationException("连接字符串中没有指定数据库名（Initial Catalog）。");
            }

            builder.InitialCatalog = "master";
            using (SqlConnection master = new SqlConnection(builder.ConnectionString))
            {
                master.Open();

                using (SqlCommand exists = master.CreateCommand())
                {
                    exists.CommandText = "SELECT DB_ID(@name)";
                    exists.Parameters.Add(CreateParameter("@name", databaseName));
                    object databaseId = exists.ExecuteScalar();
                    if (databaseId != null && databaseId != DBNull.Value)
                    {
                        return;
                    }
                }

                using (SqlCommand create = master.CreateCommand())
                {
                    // 数据库名不能参数化，这里对标识符做转义。
                    create.CommandText = "CREATE DATABASE [" + databaseName.Replace("]", "]]") + "]";
                    create.ExecuteNonQuery();
                }
            }
        }

        /// <summary>测试数据库能否连接，成功返回 true，并输出失败原因。</summary>
        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    message = string.Format("连接成功：{0} / {1}", connection.DataSource, connection.Database);
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "连接失败：" + ex.Message;
                return false;
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(DBHelper), "DBHelper 已被释放。");
            }
        }

        /// <summary>释放连接、事务等资源。</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            try
            {
                Close();
            }
            finally
            {
                if (_connection != null)
                {
                    _connection.Dispose();
                    _connection = null;
                }
                _disposed = true;
            }
        }
    }
}
