namespace GreenhouseControl
{
    // Цвета приложения и оформление стандартных элементов.
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(12, 22, 17);
        public static readonly Color Sidebar = Color.FromArgb(15, 32, 24);
        public static readonly Color Card = Color.FromArgb(25, 43, 34);
        public static readonly Color CardBorder = Color.FromArgb(49, 72, 57);
        public static readonly Color CardAccent = Color.FromArgb(89, 166, 112);
        public static readonly Color Divider = Color.FromArgb(48, 69, 55);
        public static readonly Color Track = Color.FromArgb(42, 61, 49);
        public static readonly Color Primary = Color.FromArgb(49, 126, 82);

        public static readonly Color Text = Color.FromArgb(237, 244, 239);
        public static readonly Color MutedText = Color.FromArgb(164, 187, 170);
        public static readonly Color ReadyText = Color.FromArgb(133, 210, 157);
        public static readonly Color ActiveText = Color.FromArgb(125, 210, 150);
        public static readonly Color WarningText = Color.FromArgb(230, 130, 110);

        public static readonly Color LevelLow = Color.FromArgb(205, 82, 73);
        public static readonly Color LevelNormal = Color.FromArgb(219, 171, 77);
        public static readonly Color LevelHigh = Color.FromArgb(75, 165, 105);

        public static readonly Color PrimaryButton = Primary;

        public static readonly Color SecondaryButton = Color.FromArgb(39, 65, 51);

        public static readonly Color DangerButton = Color.FromArgb(139, 65, 59);

        private static readonly Color ButtonPressed = Color.FromArgb(35, 91, 60);

        public static Font CreateFont(float size, bool bold = false) =>
            new("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);

        public static Label AddLabel(
            Control parent,
            string text,
            Rectangle bounds,
            float fontSize,
            Color color,
            bool bold = false)
        {
            var label = new Label { Text = text };
            PlaceLabel(label, parent, bounds, fontSize, color, bold);
            return label;
        }

        public static void PlaceLabel(
            Label label,
            Control parent,
            Rectangle bounds,
            float fontSize,
            Color color,
            bool bold = false)
        {
            parent.Controls.Add(label);

            label.AutoSize = false;
            label.Bounds = bounds;
            label.BackColor = Color.Transparent;
            label.ForeColor = color;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = CreateFont(fontSize, bold);
        }

        public static void PlaceButton(
            Button button,
            Control parent,
            string text,
            Rectangle bounds,
            Color color)
        {
            parent.Controls.Add(button);

            button.Text = text;
            button.Bounds = bounds;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(color, 0.2f);
            button.FlatAppearance.MouseDownBackColor = ButtonPressed;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = CreateFont(9, bold: true);
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        public static void PlaceMenuButton(
            Button button, Control parent, string text, Rectangle bounds)
        {
            PlaceButton(button, parent, text, bounds, SecondaryButton);

            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(17, 0, 0, 0);
        }
    }
}
