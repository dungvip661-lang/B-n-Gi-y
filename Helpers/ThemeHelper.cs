using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyGiay.Helpers
{
    public static class ThemeHelper
    {
        public static readonly Color Background = Color.FromArgb(244, 246, 250);
        public static readonly Color Surface = Color.White;
        public static readonly Color Primary = Color.FromArgb(71, 85, 105);
        public static readonly Color PrimaryDark = Color.FromArgb(30, 41, 59);
        public static readonly Color Accent = Color.FromArgb(249, 115, 22);
        public static readonly Color AccentDark = Color.FromArgb(194, 65, 12);
        public static readonly Color TextDark = Color.FromArgb(31, 41, 55);

        private static readonly Dictionary<int, Color> ColorMap = new Dictionary<int, Color>
        {
            { Color.LimeGreen.ToArgb(), Color.FromArgb(22, 163, 74) },
            { Color.Lime.ToArgb(), Color.FromArgb(22, 163, 74) },
            { Color.LightCoral.ToArgb(), Color.FromArgb(220, 38, 38) },
            { Color.Khaki.ToArgb(), Color.FromArgb(217, 119, 6) },
            { Color.CornflowerBlue.ToArgb(), Color.FromArgb(37, 99, 235) },
            { Color.PaleTurquoise.ToArgb(), Color.FromArgb(13, 148, 136) },
            { Color.Turquoise.ToArgb(), Color.FromArgb(13, 148, 136) },
            { Color.Gold.ToArgb(), Color.FromArgb(249, 115, 22) },
            { Color.Yellow.ToArgb(), Color.FromArgb(249, 115, 22) },
            { Color.LightSteelBlue.ToArgb(), Color.FromArgb(71, 85, 105) },
            { Color.Cyan.ToArgb(), Color.FromArgb(8, 145, 178) },
        };

        public static void Apply(Form form)
        {
            if (form == null) return;
            form.BackColor = Background;
            ApplyRecursive(form);
        }

        private static void ApplyRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                switch (c)
                {
                    case Button b:
                        StyleButton(b);
                        break;
                    case Panel p:
                        StylePanel(p);
                        break;
                    case PictureBox pic:
                        if (pic.BackColor.ToArgb() == Color.LightSteelBlue.ToArgb())
                            pic.BackColor = Primary;
                        break;
                    case GroupBox g:
                        g.ForeColor = Primary;
                        break;
                    case DataGridView dgv:
                        StyleGrid(dgv);
                        break;
                    case Label lb:
                        if (lb.ForeColor.ToArgb() == Color.Black.ToArgb())
                            lb.ForeColor = TextDark;
                        break;
                    case TabControl tab:
                        tab.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
                        break;
                }

                if (c.HasChildren)
                    ApplyRecursive(c);
            }
        }

        private static void StyleButton(Button b)
        {
            Color newColor;
            bool isMapped = ColorMap.TryGetValue(b.BackColor.ToArgb(), out newColor);
            bool isDefaultBg = b.BackColor.ToArgb() == SystemColors.Control.ToArgb() || b.UseVisualStyleBackColor;

            // Căn chỉnh Icon và Chữ nằm sát nhau ở giữa Button
            if (b.Image != null)
            {
                b.ImageAlign = ContentAlignment.MiddleCenter;
                b.TextAlign = ContentAlignment.MiddleCenter;
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
                b.Padding = new Padding(0);
            }

            if (isMapped)
            {
                b.BackColor = newColor;
                b.UseVisualStyleBackColor = false;
            }
            else if (isDefaultBg && b.Image != null)
            {
                newColor = Primary;
                b.BackColor = newColor;
                b.UseVisualStyleBackColor = false;
            }
            else if (isDefaultBg)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = Background;
                b.Cursor = Cursors.Hand;
                if (b.ForeColor.ToArgb() == Color.Black.ToArgb() ||
                    b.ForeColor.ToArgb() == SystemColors.ControlText.ToArgb())
                {
                    b.ForeColor = Primary;
                }
                return;
            }
            else
            {
                newColor = b.BackColor;
            }

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Lighten(newColor, 0.12);
            b.FlatAppearance.MouseDownBackColor = Darken(newColor, 0.12);
            b.Cursor = Cursors.Hand;
            b.ForeColor = IsDark(newColor) ? Color.White : TextDark;

            // Chỉ bo góc nhẹ (4px) nếu không phải là nút Xác nhận
            if (b.Name != "btnXacNhan" && !b.Text.Contains("Xác nhận"))
            {
                RoundCorners(b, 4);
            }
        }
        private static void StylePanel(Panel p)
        {
            if (p.BackColor.ToArgb() == Color.LightSteelBlue.ToArgb())
            {
                p.BackColor = Primary;
            }
        }

        private static void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.BackgroundColor = Surface;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = Math.Max(dgv.ColumnHeadersHeight, 38);

            dgv.DefaultCellStyle.SelectionBackColor = Accent;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.BackColor = Surface;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.RowHeadersDefaultCellStyle.BackColor = Surface;
            dgv.RowTemplate.Height = Math.Max(dgv.RowTemplate.Height, 32);
        }

        private static bool IsDark(Color c)
        {
            double luminance = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255;
            return luminance < 0.55;
        }

        private static Color Lighten(Color c, double amount)
        {
            int r = c.R + (int)((255 - c.R) * amount);
            int g = c.G + (int)((255 - c.G) * amount);
            int bch = c.B + (int)((255 - c.B) * amount);
            return Color.FromArgb(Math.Min(255, r), Math.Min(255, g), Math.Min(255, bch));
        }

        private static Color Darken(Color c, double amount)
        {
            int r = (int)(c.R * (1 - amount));
            int g = (int)(c.G * (1 - amount));
            int bch = (int)(c.B * (1 - amount));
            return Color.FromArgb(Math.Max(0, r), Math.Max(0, g), Math.Max(0, bch));
        }

        private static void RoundCorners(Control c, int radius)
        {
            if (radius < 2 || c.Width <= 0 || c.Height <= 0) return;

            void Apply()
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                int d = radius * 2;
                var path = new GraphicsPath();
                path.StartFigure();
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(Math.Max(0, c.Width - d), 0, d, d, 270, 90);
                path.AddArc(Math.Max(0, c.Width - d), Math.Max(0, c.Height - d), d, d, 0, 90);
                path.AddArc(0, Math.Max(0, c.Height - d), d, d, 90, 90);
                path.CloseFigure();
                c.Region = new Region(path);
            }

            Apply();
            c.Resize -= RoundCornersResizeHandler;
            c.Resize += RoundCornersResizeHandler;

            void RoundCornersResizeHandler(object sender, EventArgs e) => Apply();
        }
    }
}