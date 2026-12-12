namespace GreenhouseControl
{
    // Оформление и расположение элементов главного окна.
    public partial class MainForm
    {
        private readonly LevelBar _moistureBar = new();
        private readonly Label _systemStatus = new();
        private readonly Label _moistureStatus = new();

        private void ApplyModernDesign()
        {
            SuspendLayout();

            Text = "Greenhouse Control | Smart Greenhouse";
            ClientSize = new Size(1120, 760);
            MinimumSize = new Size(1120, 760);
            MaximumSize = new Size(1120, 760);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Theme.Background;
            ForeColor = Color.White;
            Font = Theme.CreateFont(10);

            BuildSidebar();
            BuildHeaderAndFooter();
            BuildTemperatureCard();
            BuildWateringCard();

            ResumeLayout(true);
        }

        private void BuildSidebar()
        {
            var sidebar = new Panel
            {
                Bounds = new Rectangle(0, 0, 220, 760),
                BackColor = Theme.Sidebar
            };

            Controls.Add(sidebar);

            Label logo = Theme.AddLabel(
                sidebar, "GH", new Rectangle(25, 32, 43, 43),
                12, Theme.Text, bold: true);
            logo.TextAlign = ContentAlignment.MiddleCenter;
            logo.BackColor = Theme.Primary;

            Theme.AddLabel(
                sidebar, "GREENHOUSE", new Rectangle(80, 32, 125, 23),
                12, Theme.Text, bold: true);

            Theme.AddLabel(
                sidebar, "CONTROL SYSTEM", new Rectangle(81, 55, 125, 18),
                8, Theme.MutedText);

            sidebar.Controls.Add(new Panel
            {
                Bounds = new Rectangle(22, 105, 176, 1),
                BackColor = Theme.Divider
            });

            Theme.AddLabel(
                sidebar, "НАВИГАЦИЯ", new Rectangle(25, 145, 170, 25),
                9, Theme.MutedText, bold: true);

            Theme.PlaceMenuButton(
                btnHistory, sidebar, "История данных",
                new Rectangle(18, 190, 184, 48));

            Theme.PlaceMenuButton(
                btnSettings, sidebar, "Настройки системы",
                new Rectangle(18, 250, 184, 48));

            Theme.AddLabel(
                sidebar, "РЕЖИМ РАБОТЫ", new Rectangle(25, 650, 170, 22),
                8, Theme.MutedText, bold: true);

            Theme.AddLabel(
                sidebar, "Симуляция датчиков", new Rectangle(25, 678, 180, 25),
                10, Theme.Text);
        }

        private void BuildHeaderAndFooter()
        {
            Theme.AddLabel(
                this, "Панель управления", new Rectangle(250, 30, 600, 45),
                25, Theme.Text, bold: true);

            Theme.AddLabel(
                this, "Мониторинг температуры и управление поливом",
                new Rectangle(252, 76, 600, 27),
                10, Theme.MutedText);

            Theme.PlaceLabel(
                _systemStatus, this, new Rectangle(870, 43, 220, 32),
                9, Theme.ReadyText, bold: true);

            Theme.AddLabel(
                this, "GREENHOUSE CONTROL  •  SMART MONITORING",
                new Rectangle(250, 665, 600, 25),
                9, Theme.MutedText);
        }

        private void BuildTemperatureCard()
        {
            var card = new CardPanel
            {
                Bounds = new Rectangle(250, 135, 390, 500)
            };

            Controls.Add(card);

            Theme.AddLabel(
                card, "ТЕМПЕРАТУРА ВОЗДУХА", new Rectangle(24, 22, 340, 25),
                9, Theme.MutedText, bold: true);

            Theme.PlaceLabel(
                lblTemperature, card, new Rectangle(24, 65, 342, 55),
                23, Theme.Text, bold: true);

            Theme.PlaceLabel(
                lblTemperatureStatus, card, new Rectangle(24, 125, 342, 42),
                11, Theme.MutedText);

            Theme.PlaceButton(
                btnTempDown, card, "−  Уменьшить",
                new Rectangle(24, 210, 160, 46), Theme.SecondaryButton);

            Theme.PlaceButton(
                btnTempUp, card, "+  Увеличить",
                new Rectangle(205, 210, 160, 46), Theme.PrimaryButton);

            Theme.PlaceButton(
                btnCheckTemperature, card, "Проверить температуру",
                new Rectangle(24, 275, 341, 45), Theme.SecondaryButton);

            Theme.AddLabel(
                card, "Контроль микроклимата теплицы",
                new Rectangle(24, 365, 342, 25),
                9, Theme.MutedText);
        }

        private void BuildWateringCard()
        {
            var card = new CardPanel
            {
                Bounds = new Rectangle(665, 135, 425, 500)
            };

            Controls.Add(card);

            Theme.AddLabel(
                card, "СИСТЕМА ОРОШЕНИЯ", new Rectangle(24, 22, 370, 25),
                9, Theme.MutedText, bold: true);

            Theme.PlaceLabel(
                lblWateringStatus, card, new Rectangle(24, 60, 377, 43),
                19, Theme.Text, bold: true);

            Theme.PlaceButton(
                btnStartWatering, card, "Включить полив",
                new Rectangle(24, 120, 178, 47), Theme.PrimaryButton);

            Theme.PlaceButton(
                btnStopWatering, card, "Выключить полив",
                new Rectangle(215, 120, 185, 47), Theme.DangerButton);

            Theme.AddLabel(
                card, "ВЛАЖНОСТЬ ПОЧВЫ", new Rectangle(24, 200, 370, 23),
                9, Theme.MutedText, bold: true);

            Theme.PlaceLabel(
                lblMoisture, card, new Rectangle(24, 230, 377, 40),
                19, Theme.Text, bold: true);

            Theme.PlaceLabel(
                lblModeStatus, card, new Rectangle(24, 272, 377, 27),
                10, Theme.MutedText);

            Theme.PlaceButton(
                btnMoistureUp, card, "+  Влажность",
                new Rectangle(24, 320, 178, 45), Theme.PrimaryButton);

            Theme.PlaceButton(
                btnMoistureDown, card, "−  Влажность",
                new Rectangle(215, 320, 185, 45), Theme.SecondaryButton);

            card.Controls.Add(chkAutomaticMode);
            chkAutomaticMode.AutoSize = false;
            chkAutomaticMode.Bounds = new Rectangle(24, 390, 280, 35);
            chkAutomaticMode.BackColor = Color.Transparent;
            chkAutomaticMode.ForeColor = Theme.Text;
            chkAutomaticMode.Font = Theme.CreateFont(10, bold: true);
            chkAutomaticMode.Cursor = Cursors.Hand;

            Theme.AddLabel(
                card, "УРОВЕНЬ ВЛАЖНОСТИ", new Rectangle(24, 435, 190, 20),
                8, Theme.MutedText, bold: true);

            Theme.PlaceLabel(
                _moistureStatus, card, new Rectangle(220, 435, 180, 20),
                9, Theme.MutedText);
            _moistureStatus.TextAlign = ContentAlignment.MiddleRight;

            _moistureBar.Bounds = new Rectangle(24, 465, 376, 12);
            card.Controls.Add(_moistureBar);
        }
    }
}
