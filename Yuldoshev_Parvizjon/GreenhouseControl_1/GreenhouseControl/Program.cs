namespace GreenhouseControl
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                IStorage storage = new DatabaseHelper();
                Application.Run(new MainForm(storage));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось запустить программу.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
