namespace RepairWorkshop_OOP_V3.Forms;

public partial class PersonForm : Form
{
    public string PersonName { get { return textName.Text.Trim(); } }
    public string Extra { get { return textExtra.Text.Trim(); } }

    public PersonForm()
    {
        InitializeComponent();
    }

    // Перегрузка конструктора. this() вызывает первый конструктор.
    public PersonForm(string title, bool master, string name = "", string extra = "") : this()
    {
        Text = title;
        labelExtra.Text = master ? "Специализация:" : "Телефон:";
        textName.Text = name;
        textExtra.Text = extra;
    }

    private void buttonOk_Click(object sender, EventArgs e)
    {
        if (PersonName == "" || Extra == "")
        {
            MessageBox.Show("Заполните оба поля.");
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
