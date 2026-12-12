namespace GreenhouseControl
{
    // Полоса уровня влажности от 0 до 100%.
    public class LevelBar : Panel
    {
        private readonly Panel _fill = new Panel();

        public LevelBar()
        {
            BackColor = Theme.Track;
            Controls.Add(_fill);
        }

        public void ShowLevel(double percent)
        {
            _fill.Location = new Point(0, 0);
            _fill.Height = Height;
            _fill.Width = (int)Math.Round(Width * percent / 100);

            if (percent <= MoistureSensor.DryLevel)
                _fill.BackColor = Theme.LevelLow;
            else if (percent <= MoistureSensor.WetLevel)
                _fill.BackColor = Theme.LevelNormal;
            else
                _fill.BackColor = Theme.LevelHigh;
        }
    }
}
