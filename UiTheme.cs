using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Math_Solver
{
    /// <summary>
    /// Central color palette and typography for the application, plus small
    /// factory/extension helpers so <see cref="Form1"/> can build a
    /// consistent, modern flat-dark UI without repeating styling code.
    /// </summary>
    internal static class UiTheme
    {
        // Palette -----------------------------------------------------------
        public static readonly Color Background = Color.FromArgb(18, 18, 26);
        public static readonly Color Surface = Color.FromArgb(27, 27, 38);
        public static readonly Color SurfaceAlt = Color.FromArgb(34, 34, 47);
        public static readonly Color Border = Color.FromArgb(46, 46, 62);
        public static readonly Color Accent = Color.FromArgb(124, 92, 250);
        public static readonly Color AccentHover = Color.FromArgb(143, 114, 252);
        public static readonly Color AccentPressed = Color.FromArgb(104, 74, 224);
        public static readonly Color KeyFace = Color.FromArgb(40, 40, 54);
        public static readonly Color KeyHover = Color.FromArgb(53, 53, 71);
        public static readonly Color TextPrimary = Color.FromArgb(240, 240, 245);
        public static readonly Color TextSecondary = Color.FromArgb(158, 158, 178);
        public static readonly Color Success = Color.FromArgb(93, 222, 150);
        public static readonly Color Danger = Color.FromArgb(248, 113, 133);

        // Typography ----------------------------------------------------------
        public static readonly Font FontTitle = new Font("Segoe UI Semibold", 17f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontSubtitle = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontSectionHeader = new Font("Segoe UI Semibold", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontLabel = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontInput = new Font("Segoe UI", 13f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontKey = new Font("Segoe UI Semibold", 11f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontKeySmall = new Font("Segoe UI Semibold", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontResult = new Font("Cascadia Mono", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontStatus = new Font("Segoe UI Semibold", 9f, FontStyle.Regular, GraphicsUnit.Point);

        /// <summary>Builds a rounded-rectangle path, used both for painting and for clipping regions.</summary>
        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            if (d <= 0 || d > bounds.Width || d > bounds.Height)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Creates a flat card-style panel with a subtly rounded, bordered background.</summary>
        public static Panel CreateCard(int x, int y, int w, int h)
        {
            var panel = new Panel
            {
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                BackColor = Surface
            };
            panel.Paint += (s, e) => PaintCard(panel, e.Graphics);
            panel.Resize += (s, e) => panel.Invalidate();
            return panel;
        }

        private static void PaintCard(Control panel, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using (var path = RoundedRect(bounds, 10))
            using (var fill = new SolidBrush(Surface))
            using (var pen = new Pen(Border))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }

        /// <summary>Creates a flat, hover-aware button in the accent (primary action) style.</summary>
        public static Button CreateAccentButton(string text, int x, int y, int w, int h, EventHandler onClick)
        {
            var button = CreateFlatButton(text, x, y, w, h, Accent, TextPrimary, onClick);
            button.Font = UiTheme.FontKey;
            AddHover(button, Accent, AccentHover, AccentPressed);
            return button;
        }

        /// <summary>Creates a flat, hover-aware button in the neutral "key" style used by the calculator grid.</summary>
        public static Button CreateKeyButton(string text, EventHandler onClick)
        {
            var button = CreateFlatButton(text, 0, 0, 0, 0, KeyFace, TextPrimary, onClick);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(4);
            button.Font = text.Length > 3 ? FontKeySmall : FontKey;
            AddHover(button, KeyFace, KeyHover, Accent);
            return button;
        }

        /// <summary>Creates a flat, hover-aware secondary/ghost button (outlined, no fill emphasis).</summary>
        public static Button CreateGhostButton(string text, int x, int y, int w, int h, EventHandler onClick)
        {
            var button = CreateFlatButton(text, x, y, w, h, SurfaceAlt, TextSecondary, onClick);
            button.Font = FontKeySmall;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Border;
            AddHover(button, SurfaceAlt, KeyHover, KeyHover);
            return button;
        }

        private static Button CreateFlatButton(string text, int x, int y, int w, int h, Color back, Color fore, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            if (onClick != null) button.Click += onClick;
            return button;
        }

        private static void AddHover(Button button, Color normal, Color hover, Color pressed)
        {
            button.MouseEnter += (s, e) => button.BackColor = hover;
            button.MouseLeave += (s, e) => button.BackColor = normal;
            button.MouseDown += (s, e) => button.BackColor = pressed;
            button.MouseUp += (s, e) => button.BackColor = button.ClientRectangle.Contains(button.PointToClient(Cursor.Position)) ? hover : normal;
        }

        /// <summary>Creates a section-header label used above cards/groups.</summary>
        public static Label CreateSectionHeader(string text, int x, int y, int w = 220)
        {
            return new Label
            {
                Text = text.ToUpperInvariant(),
                UseMnemonic = false, // labels have no accelerator target; '&' must render literally
                Left = x,
                Top = y,
                Width = w,
                Height = 20,
                Font = FontSectionHeader,
                ForeColor = Accent
            };
        }

        /// <summary>Creates a standard field label.</summary>
        public static Label CreateLabel(string text, int x, int y, int w = 120)
        {
            return new Label
            {
                Text = text,
                UseMnemonic = false,
                Left = x,
                Top = y,
                Width = w,
                Height = 22,
                Font = FontLabel,
                ForeColor = TextSecondary
            };
        }

        /// <summary>Creates a themed single-line text box.</summary>
        public static TextBox CreateTextBox(int x, int y, int w, int h = 30)
        {
            return new TextBox
            {
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                BackColor = SurfaceAlt,
                ForeColor = TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = FontLabel
            };
        }
    }
}
