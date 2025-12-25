using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace QuickTaskPro.Services
{
    public static class IconFactory
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        extern static bool DestroyIcon(IntPtr handle);

        public static Icon CreateAppIcon()
        {
            using (Bitmap bmp = new Bitmap(256, 256))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Draw a rounded rectangle background
                int margin = 16;
                int size = 256 - 2 * margin;
                Rectangle rect = new Rectangle(margin, margin, size, size);
                int radius = 40;

                using (GraphicsPath path = CreateRoundedRectPath(rect, radius))
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.FromArgb(45, 45, 48), Color.FromArgb(30, 30, 30), 45f))
                    {
                        g.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(Color.FromArgb(80, 80, 80), 4))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                // Draw a stylized "Q" or Grid
                // Let's draw a 2x2 grid with the top-left one highlighted (SQL Center concept)
                int gridSize = 80;
                int gap = 16;
                int startX = 128 - gridSize - gap / 2;
                int startY = 128 - gridSize - gap / 2;

                // Top Left (Blue - SQL Center)
                FillRoundedRect(g, new Rectangle(startX, startY, gridSize, gridSize), 12, Color.FromArgb(0, 120, 215));
                
                // Others (Gray)
                Color grayColor = Color.FromArgb(80, 80, 80);
                FillRoundedRect(g, new Rectangle(startX + gridSize + gap, startY, gridSize, gridSize), 12, grayColor);
                FillRoundedRect(g, new Rectangle(startX, startY + gridSize + gap, gridSize, gridSize), 12, grayColor);
                FillRoundedRect(g, new Rectangle(startX + gridSize + gap, startY + gridSize + gap, gridSize, gridSize), 12, grayColor);

                IntPtr hIcon = bmp.GetHicon();
                Icon icon = Icon.FromHandle(hIcon);
                // We clone it to manage the handle properly if needed, but Icon.FromHandle usually requires us to keep it or destroy it.
                // For simplicity in this context, we return a clone and destroy the handle, or just return it.
                // The Icon class wraps the handle. If we destroy it, the Icon might become invalid.
                // Actually, Icon.FromHandle creates a wrapper. The documentation says "You are responsible for calling the DestroyIcon method".
                // However, the Icon object itself doesn't own the handle in a way that it destroys it on Dispose if it was created FromHandle? 
                // Actually, System.Drawing.Icon.FromHandle does NOT take ownership.
                // So we should clone it.
                Icon result = (Icon)icon.Clone();
                DestroyIcon(hIcon);
                return result;
            }
        }

        public static Icon CreateSqlIcon()
        {
            using (Bitmap bmp = CreateSqlImage(256))
            {
                IntPtr hIcon = bmp.GetHicon();
                Icon icon = Icon.FromHandle(hIcon);
                Icon result = (Icon)icon.Clone();
                DestroyIcon(hIcon);
                return result;
            }
        }

        public static Bitmap CreateSqlImage(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                int margin = size / 8;
                int w = size - 2 * margin;
                int h = size - 2 * margin;
                int cylinderHeight = h / 4;

                Rectangle rectTop = new Rectangle(margin, margin, w, cylinderHeight);
                // Body rect needs to account for the curves
                Rectangle rectBody = new Rectangle(margin, margin + cylinderHeight / 2, w, h - cylinderHeight);
                Rectangle rectBottom = new Rectangle(margin, margin + h - cylinderHeight, w, cylinderHeight);

                Color baseColor = Color.FromArgb(0, 120, 215);
                Color topColor = Color.FromArgb(60, 160, 240);
                Color outlineColor = Color.White;

                // Draw Body (Rectangle + Bottom Ellipse)
                using (SolidBrush brush = new SolidBrush(baseColor))
                {
                    g.FillRectangle(brush, rectBody);
                    g.FillEllipse(brush, rectBottom);
                }

                // Draw Top Ellipse
                using (SolidBrush brush = new SolidBrush(topColor))
                {
                    g.FillEllipse(brush, rectTop);
                }
                
                // Draw Outlines
                float penWidth = Math.Max(1, size / 32f);
                using (Pen pen = new Pen(outlineColor, penWidth))
                {
                    // Top ellipse outline
                    g.DrawEllipse(pen, rectTop);
                    
                    // Sides
                    g.DrawLine(pen, margin, margin + cylinderHeight / 2, margin, margin + h - cylinderHeight / 2);
                    g.DrawLine(pen, margin + w, margin + cylinderHeight / 2, margin + w, margin + h - cylinderHeight / 2);
                    
                    // Bottom arc (0 to 180 degrees is top half, 180 to 360 is bottom half? No, GDI+ angles are clockwise from x-axis)
                    // 0 is right, 90 is down, 180 is left.
                    // We want the bottom half of the ellipse. 0 to 180.
                    g.DrawArc(pen, rectBottom, 0, 180);
                }

                // Add a "SQL" text if size is large enough
                if (size >= 32)
                {
                    using (Font font = new Font("Arial", size / 4f, FontStyle.Bold))
                    using (SolidBrush brush = new SolidBrush(Color.White))
                    {
                        StringFormat sf = new StringFormat();
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        g.DrawString("SQL", font, brush, new Rectangle(margin, margin + cylinderHeight, w, h - cylinderHeight), sf);
                    }
                }
            }
            return bmp;
        }

        private static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void FillRoundedRect(Graphics g, Rectangle rect, int radius, Color color)
        {
            using (GraphicsPath path = CreateRoundedRectPath(rect, radius))
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPath(brush, path);
            }
        }
    }
}
