using System.Drawing;
using System.Drawing.Drawing2D;

namespace RecruitmentManagementSystem.Helpers
{
    public static class IconFactory
    {
        public static Bitmap CreateBrandBadge(int size = 28)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var bgBrush = new SolidBrush(UiTheme.PrimaryAccent))
                using (var path = CreateRoundedRect(new Rectangle(1, 1, size - 2, size - 2), 7))
                {
                    g.FillPath(bgBrush, path);
                }

                using (var pen = new Pen(Color.White, 2f))
                {
                    int mid = size / 2;
                    g.DrawEllipse(pen, mid - 4, 6, 8, 8);
                    g.DrawArc(pen, 6, 15, size - 12, 10, 180, 180);
                }
            }
            return bmp;
        }

        public static Bitmap CreateNavGlyph(string key, Color color, int size = 18)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var pen = new Pen(color, 1.7f))
                using (var brush = new SolidBrush(color))
                {
                    switch (key)
                    {
                        case "dashboard":
                            g.DrawRectangle(pen, 2, 2, 5, 5);
                            g.DrawRectangle(pen, 10, 2, 5, 5);
                            g.DrawRectangle(pen, 2, 10, 5, 5);
                            g.DrawRectangle(pen, 10, 10, 5, 5);
                            break;
                        case "vacancies":
                            g.DrawRectangle(pen, 2, 5, 13, 10);
                            g.DrawRectangle(pen, 6, 2, 5, 3);
                            break;
                        case "applicants":
                            g.DrawEllipse(pen, 5, 2, 7, 7);
                            g.DrawArc(pen, 2, 10, 13, 8, 180, 180);
                            break;
                        case "applications":
                            g.DrawRectangle(pen, 3, 2, 11, 13);
                            g.DrawLine(pen, 6, 6, 11, 6);
                            g.DrawLine(pen, 6, 9, 11, 9);
                            g.DrawLine(pen, 6, 12, 9, 12);
                            break;
                        case "screening":
                            g.DrawEllipse(pen, 2, 2, 10, 10);
                            g.DrawLine(pen, 11, 11, 15, 15);
                            break;
                        case "interviews":
                            g.DrawRectangle(pen, 2, 3, 13, 12);
                            g.DrawLine(pen, 2, 7, 15, 7);
                            g.DrawLine(pen, 5, 1, 5, 4);
                            g.DrawLine(pen, 12, 1, 12, 4);
                            break;
                        case "evaluations":
                            g.DrawPolygon(pen, new[]
                            {
                                new Point(9, 2), new Point(11, 7), new Point(16, 7),
                                new Point(12, 10), new Point(13, 15), new Point(9, 12),
                                new Point(5, 15), new Point(6, 10), new Point(2, 7),
                                new Point(7, 7)
                            });
                            break;
                        case "hiring":
                            g.DrawEllipse(pen, 2, 2, 13, 13);
                            g.DrawLines(pen, new[] { new Point(5, 9), new Point(8, 12), new Point(13, 6) });
                            break;
                        case "history":
                            g.DrawArc(pen, 2, 2, 13, 13, 30, 300);
                            g.DrawLine(pen, 9, 5, 9, 9);
                            g.DrawLine(pen, 9, 9, 12, 11);
                            break;
                        case "reports":
                            g.FillRectangle(brush, 3, 9, 2, 6);
                            g.FillRectangle(brush, 8, 5, 2, 10);
                            g.FillRectangle(brush, 13, 2, 2, 13);
                            break;
                        default:
                            g.FillEllipse(brush, 4, 4, 9, 9);
                            break;
                    }
                }
            }
            return bmp;
        }

        private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
