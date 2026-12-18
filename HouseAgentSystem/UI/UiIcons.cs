using System.Drawing;
using System.Drawing.Drawing2D;

namespace HouseAgentSystem.UI
{
    /// <summary>
    /// 工具栏图标工厂：图标全部用 GDI+ 现场绘制，不依赖外部图片文件。
    /// 返回的 Image 缓存在静态字段中，随进程存活，调用方不需要释放。
    /// </summary>
    internal static class UiIcons
    {
        private const int IconSize = 24;

        private static Image _house;
        private static Image _customers;
        private static Image _contract;
        private static Image _chart;
        private static Image _search;
        private static Image _edit;
        private static Image _delete;
        private static Image _close;
        private static Image _clear;

        /// <summary>房源（房子）图标。</summary>
        public static Image House
        {
            get { return _house ?? (_house = CreateHouse()); }
        }

        /// <summary>客户（两个人）图标。</summary>
        public static Image Customers
        {
            get { return _customers ?? (_customers = CreateCustomers()); }
        }

        /// <summary>合同（文件）图标。</summary>
        public static Image Contract
        {
            get { return _contract ?? (_contract = CreateContract()); }
        }

        /// <summary>业绩（柱状图）图标。</summary>
        public static Image Chart
        {
            get { return _chart ?? (_chart = CreateChart()); }
        }

        /// <summary>查找（放大镜）图标。</summary>
        public static Image Search
        {
            get { return _search ?? (_search = CreateSearch()); }
        }

        /// <summary>修改（铅笔）图标。</summary>
        public static Image Edit
        {
            get { return _edit ?? (_edit = CreateEdit()); }
        }

        /// <summary>删除（红叉）图标。</summary>
        public static Image Delete
        {
            get { return _delete ?? (_delete = CreateCross(Color.FromArgb(217, 83, 79))); }
        }

        /// <summary>关闭（灰叉）图标。</summary>
        public static Image Close
        {
            get { return _close ?? (_close = CreateCross(Color.FromArgb(110, 110, 110))); }
        }

        /// <summary>清空（橡皮擦）图标。</summary>
        public static Image Clear
        {
            get { return _clear ?? (_clear = CreateClear()); }
        }

        private static Image CreateHouse()
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush roof = new SolidBrush(Color.FromArgb(224, 123, 57)))
                {
                    g.FillPolygon(roof, new Point[]
                    {
                        new Point(12, 2), new Point(23, 11), new Point(1, 11)
                    });
                }

                using (SolidBrush wall = new SolidBrush(Color.FromArgb(250, 240, 225)))
                using (Pen border = new Pen(Color.FromArgb(160, 105, 50), 1.2f))
                {
                    g.FillRectangle(wall, 4, 10, 16, 11);
                    g.DrawRectangle(border, 4, 10, 16, 11);
                }

                using (SolidBrush door = new SolidBrush(Color.FromArgb(150, 95, 40)))
                {
                    g.FillRectangle(door, 9, 14, 5, 7);
                }

                using (SolidBrush window = new SolidBrush(Color.FromArgb(120, 180, 230)))
                {
                    g.FillRectangle(window, 15, 13, 3, 3);
                }
            }
            return bmp;
        }

        private static Image CreateCustomers()
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush blue = new SolidBrush(Color.FromArgb(46, 134, 193)))
                {
                    g.FillEllipse(blue, 2, 3, 8, 8);
                    g.FillPie(blue, 0, 9, 12, 16, 180, 180);
                }

                using (SolidBrush teal = new SolidBrush(Color.FromArgb(26, 188, 156)))
                {
                    g.FillEllipse(teal, 14, 6, 7, 7);
                    g.FillPie(teal, 12, 12, 10, 14, 180, 180);
                }
            }
            return bmp;
        }

        private static Image CreateContract()
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Point[] page =
                {
                    new Point(5, 2), new Point(14, 2), new Point(19, 7),
                    new Point(19, 22), new Point(5, 22)
                };

                using (SolidBrush paper = new SolidBrush(Color.White))
                using (Pen border = new Pen(Color.FromArgb(150, 150, 150), 1.2f))
                {
                    g.FillPolygon(paper, page);
                    g.DrawPolygon(border, page);
                }

                using (Pen fold = new Pen(Color.FromArgb(150, 150, 150), 1.2f))
                {
                    g.DrawLine(fold, 14, 2, 14, 7);
                    g.DrawLine(fold, 14, 7, 19, 7);
                }

                using (Pen line = new Pen(Color.FromArgb(90, 140, 200), 1.4f))
                {
                    g.DrawLine(line, 8, 10, 16, 10);
                    g.DrawLine(line, 8, 13, 16, 13);
                    g.DrawLine(line, 8, 16, 13, 16);
                }

                using (SolidBrush seal = new SolidBrush(Color.FromArgb(39, 174, 96)))
                {
                    g.FillEllipse(seal, 13, 16, 5, 5);
                }
            }
            return bmp;
        }

        private static Image CreateChart()
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush green = new SolidBrush(Color.FromArgb(76, 175, 80)))
                {
                    g.FillRectangle(green, 3, 13, 4, 8);
                }
                using (SolidBrush orange = new SolidBrush(Color.FromArgb(255, 167, 38)))
                {
                    g.FillRectangle(orange, 9, 8, 4, 13);
                }
                using (SolidBrush blue = new SolidBrush(Color.FromArgb(33, 150, 243)))
                {
                    g.FillRectangle(blue, 15, 3, 4, 18);
                }
                using (Pen axis = new Pen(Color.FromArgb(120, 120, 120), 1.4f))
                {
                    g.DrawLine(axis, 2, 21, 21, 21);
                    g.DrawLine(axis, 2, 2, 2, 21);
                }
            }
            return bmp;
        }

        private static Image CreateSearch()
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen pen = new Pen(Color.FromArgb(46, 134, 193), 2.4f))
                {
                    g.DrawEllipse(pen, 3, 3, 12, 12);
                    g.DrawLine(pen, 14, 14, 21, 21);
                }
            }
            return bmp;
        }

        private static Image CreateEdit()
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Point[] body =
                {
                    new Point(4, 20), new Point(6, 15), new Point(15, 6),
                    new Point(18, 9), new Point(9, 18)
                };

                using (SolidBrush fill = new SolidBrush(Color.FromArgb(255, 193, 7)))
                using (Pen border = new Pen(Color.FromArgb(180, 130, 10), 1.2f))
                {
                    g.FillPolygon(fill, body);
                    g.DrawPolygon(border, body);
                }

                using (SolidBrush tip = new SolidBrush(Color.FromArgb(90, 90, 90)))
                {
                    g.FillPolygon(tip, new Point[]
                    {
                        new Point(4, 20), new Point(6, 15), new Point(8, 18)
                    });
                }

                using (SolidBrush eraser = new SolidBrush(Color.FromArgb(231, 76, 60)))
                {
                    g.FillPolygon(eraser, new Point[]
                    {
                        new Point(15, 6), new Point(18, 9), new Point(20, 7), new Point(17, 4)
                    });
                }
            }
            return bmp;
        }

        private static Image CreateCross(Color color)
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen pen = new Pen(color, 3.2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 6, 6, 18, 18);
                    g.DrawLine(pen, 18, 6, 6, 18);
                }
            }
            return bmp;
        }

        private static Image CreateClear()
        {
            Bitmap bmp = NewCanvas();
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Point[] body =
                {
                    new Point(4, 15), new Point(13, 4), new Point(21, 10),
                    new Point(13, 21), new Point(7, 21)
                };

                using (SolidBrush fill = new SolidBrush(Color.FromArgb(255, 193, 7)))
                using (Pen border = new Pen(Color.FromArgb(180, 130, 10), 1.2f))
                {
                    g.FillPolygon(fill, body);
                    g.DrawPolygon(border, body);
                }

                using (SolidBrush tip = new SolidBrush(Color.FromArgb(76, 175, 80)))
                {
                    g.FillPolygon(tip, new Point[]
                    {
                        new Point(4, 15), new Point(13, 4), new Point(17, 7), new Point(8, 18)
                    });
                }

                using (Pen line = new Pen(Color.FromArgb(180, 130, 10), 1.4f))
                {
                    g.DrawLine(line, 9, 21, 20, 21);
                }
            }
            return bmp;
        }

        private static Bitmap NewCanvas()
        {
            return new Bitmap(IconSize, IconSize);
        }
    }
}
