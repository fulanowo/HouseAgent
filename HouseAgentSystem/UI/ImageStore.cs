using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HouseAgentSystem.UI
{
    /// <summary>
    /// 房源图片的保存与读取。新增/修改时把用户选择的图片复制到
    /// 程序目录下的 HouseImages，数据库只保存相对路径，避免原图被移动后失效。
    /// </summary>
    internal static class ImageStore
    {
        /// <summary>图片子目录名，同时作为数据库相对路径的前缀。</summary>
        private const string FolderName = "HouseImages";

        /// <summary>
        /// 把选择的图片复制到程序目录，返回形如 HouseImages\xxx.jpg 的相对路径。
        /// </summary>
        public static string SaveCopy(string sourcePath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
            {
                return null;
            }
            if (!File.Exists(sourcePath))
            {
                throw new FileNotFoundException("选择的图片文件不存在。", sourcePath);
            }

            string folder = Path.Combine(Application.StartupPath, FolderName);
            Directory.CreateDirectory(folder);

            string extension = Path.GetExtension(sourcePath);
            if (string.IsNullOrEmpty(extension))
            {
                extension = ".jpg";
            }

            string fileName = Guid.NewGuid().ToString("N") + extension.ToLowerInvariant();
            string destination = Path.Combine(folder, fileName);
            File.Copy(sourcePath, destination, false);
            return FolderName + "\\" + fileName;
        }

        /// <summary>把数据库里的相对路径还原成绝对路径；空值返回 null。</summary>
        public static string ResolvePath(string storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath))
            {
                return null;
            }

            string path = storedPath.Trim();
            return Path.IsPathRooted(path)
                ? path
                : Path.Combine(Application.StartupPath, path);
        }

        /// <summary>读取图片；文件不存在或格式不支持时返回 null。</summary>
        public static Image Load(string storedPath)
        {
            string path = ResolvePath(storedPath);
            if (path == null || !File.Exists(path))
            {
                return null;
            }

            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image source = Image.FromStream(stream))
                {
                    return new Bitmap(source);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>给 PictureBox 换图，并释放上一张图，避免 GDI 句柄泄漏。</summary>
        public static void SetPicture(PictureBox box, string storedPath)
        {
            if (box == null)
            {
                return;
            }

            Image old = box.Image;
            box.Image = Load(storedPath);
            if (old != null)
            {
                old.Dispose();
            }
        }

        /// <summary>删除本程序 HouseImages 目录下的副本；用户原图不会被删除。</summary>
        public static void DeleteCopy(string storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath) || Path.IsPathRooted(storedPath))
            {
                return;
            }

            string path = ResolvePath(storedPath);
            string folder = Path.GetFullPath(Path.Combine(Application.StartupPath, FolderName))
                .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

            try
            {
                if (path != null
                    && Path.GetFullPath(path).StartsWith(folder, StringComparison.OrdinalIgnoreCase)
                    && File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // 图片删除失败不影响业务数据，忽略即可。
            }
        }
    }
}