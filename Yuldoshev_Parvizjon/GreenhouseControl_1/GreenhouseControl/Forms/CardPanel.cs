namespace GreenhouseControl
{
    // Карточка: обычная панель, к которой добавлены рамка и полоска.
    public class CardPanel : Panel
    {
        public CardPanel()
        {
            BackColor = Theme.Card;

            Panel accent = new Panel
            {
                Bounds = new Rectangle(24, 0, 55, 3),
                BackColor = Theme.CardAccent
            };

            Controls.Add(accent);
        }

        // Дополняем стандартное рисование панели своей рамкой.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using Pen pen = new Pen(Theme.CardBorder);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }
}
