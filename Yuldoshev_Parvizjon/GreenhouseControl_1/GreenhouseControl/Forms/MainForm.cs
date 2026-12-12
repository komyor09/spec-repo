namespace GreenhouseControl
{
    // Главное окно: показывает данные и обрабатывает кнопки.
    // Внешний вид окна описан в файле MainForm.Layout.cs.
    public partial class MainForm : Form
    {
        private readonly Greenhouse _greenhouse;
        private readonly IStorage _storage;
        private readonly System.Windows.Forms.Timer _timer;
        private bool _saveError;

        public MainForm(IStorage storage)
        {
            InitializeComponent();

            _storage = storage;
            _greenhouse = new Greenhouse("Теплица №1", 22, 45);

            var settings = _storage.GetSettings();

            _greenhouse.Temperature.SetLimits(
                settings.MinTemperature,
                settings.MaxTemperature);

            SaveTemperature();

            btnTempUp.Click += btnTempUp_Click;
            btnTempDown.Click += btnTempDown_Click;
            btnCheckTemperature.Click += btnCheckTemperature_Click;
            btnStartWatering.Click += btnStartWatering_Click;
            btnStopWatering.Click += btnStopWatering_Click;
            btnMoistureUp.Click += btnMoistureUp_Click;
            btnMoistureDown.Click += btnMoistureDown_Click;
            chkAutomaticMode.CheckedChanged += chkAutomaticMode_CheckedChanged;
            btnHistory.Click += btnHistory_Click;
            btnSettings.Click += btnSettings_Click;

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000;
            _timer.Tick += Timer_Tick;

            ApplyModernDesign();
            UpdateDisplay();

            _timer.Start();
        }

        // ---------- Таймер: срабатывает каждую секунду ----------

        private void Timer_Tick(object? sender, EventArgs e)
        {
            bool previousState = _greenhouse.IsWatering;

            _greenhouse.UpdateWatering();
            SaveWateringIfChanged(previousState);

            _greenhouse.UpdateMoisture();
            UpdateDisplay();
        }

        // ---------- Кнопки температуры ----------

        private void btnTempUp_Click(object? sender, EventArgs e)
        {
            ChangeTemperature(1);
        }

        private void btnTempDown_Click(object? sender, EventArgs e)
        {
            ChangeTemperature(-1);
        }

        private void btnCheckTemperature_Click(object? sender, EventArgs e)
        {
            UpdateDisplay();
        }

        private void ChangeTemperature(double step)
        {
            TemperatureSensor sensor = _greenhouse.Temperature;

            sensor.SetValue(sensor.Value + step);
            SaveTemperature();
            UpdateDisplay();
        }

        // ---------- Кнопки полива и влажности ----------

        private void btnStartWatering_Click(object? sender, EventArgs e)
        {
            bool previousState = _greenhouse.IsWatering;

            _greenhouse.StartWatering();
            SaveWateringIfChanged(previousState);
            UpdateDisplay();
        }

        private void btnStopWatering_Click(object? sender, EventArgs e)
        {
            bool previousState = _greenhouse.IsWatering;

            _greenhouse.StopWatering();
            SaveWateringIfChanged(previousState);
            UpdateDisplay();
        }

        private void btnMoistureUp_Click(object? sender, EventArgs e)
        {
            ChangeMoisture(5);
        }

        private void btnMoistureDown_Click(object? sender, EventArgs e)
        {
            ChangeMoisture(-5);
        }

        private void ChangeMoisture(double step)
        {
            MoistureSensor sensor = _greenhouse.Moisture;

            sensor.SetValue(sensor.Value + step);
            UpdateDisplay();
        }

        private void chkAutomaticMode_CheckedChanged(
            object? sender, EventArgs e)
        {
            if (chkAutomaticMode.Checked)
                _greenhouse.Mode = new AutomaticMode();
            else
                _greenhouse.Mode = new ManualMode();

            UpdateDisplay();
        }

        // ---------- Другие окна ----------

        private void btnHistory_Click(object? sender, EventArgs e)
        {
            using var historyForm = new HistoryForm(_storage);
            historyForm.ShowDialog(this);
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm(
                _greenhouse.Temperature.MinTemperature,
                _greenhouse.Temperature.MaxTemperature);

            if (settingsForm.ShowDialog(this) != DialogResult.OK)
                return;

            double min = settingsForm.MinimumTemperature;
            double max = settingsForm.MaximumTemperature;

            try
            {
                _storage.SaveSettings(min, max);
                _greenhouse.Temperature.SetLimits(min, max);
                UpdateDisplay();

                MessageBox.Show(
                    "Настройки успешно сохранены!",
                    "Greenhouse Control",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить настройки.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ---------- Сохранение в базу ----------

        private void SaveTemperature()
        {
            try
            {
                _storage.SaveTemperature(_greenhouse.Temperature.Value);
                _saveError = false;
            }
            catch (Exception)
            {
                // Программа продолжит работу, а в окне появится ошибка.
                _saveError = true;
            }
        }

        private void SaveWateringIfChanged(bool previousState)
        {
            if (previousState == _greenhouse.IsWatering)
                return;

            try
            {
                _storage.SaveWatering(
                    _greenhouse.IsWatering,
                    _greenhouse.Mode.Name,
                    _greenhouse.Moisture.Value);
                _saveError = false;
            }
            catch (Exception)
            {
                _saveError = true;
            }
        }

        // ---------- Вывод данных на экран ----------

        private void UpdateDisplay()
        {
            lblTemperature.Text = _greenhouse.Temperature.GetText();
            lblTemperatureStatus.Text = _greenhouse.Temperature.GetStatus();
            lblTemperatureStatus.ForeColor = _greenhouse.Temperature.IsNormal
                ? Theme.MutedText
                : Theme.WarningText;

            lblMoisture.Text = _greenhouse.Moisture.GetText();
            _moistureStatus.Text = _greenhouse.Moisture.GetStatus();
            _moistureBar.ShowLevel(_greenhouse.Moisture.Value);

            lblWateringStatus.Text = _greenhouse.IsWatering
                ? "Полив: включён"
                : "Полив: выключен";
            lblWateringStatus.ForeColor = _greenhouse.IsWatering
                ? Theme.ActiveText
                : Theme.Text;

            lblModeStatus.Text =
                $"Режим: {_greenhouse.Mode.Name.ToLower()}";

            // В автоматическом режиме кнопки полива недоступны.
            btnStartWatering.Enabled = !chkAutomaticMode.Checked;
            btnStopWatering.Enabled = !chkAutomaticMode.Checked;

            _systemStatus.Text = _saveError
                ? "●  ОШИБКА ЗАПИСИ"
                : "●  СИСТЕМА ГОТОВА";
            _systemStatus.ForeColor = _saveError
                ? Theme.WarningText
                : Theme.ReadyText;
        }
    }
}
