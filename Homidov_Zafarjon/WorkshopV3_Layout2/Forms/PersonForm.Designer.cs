// Код размещения элементов формы. Изменяйте через конструктор Visual Studio.
using System.Drawing;
using System.Windows.Forms;

namespace RepairWorkshop_OOP_V3.Forms;
partial class PersonForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label labelName = null!, labelExtra = null!;
    private TextBox textName = null!, textExtra = null!;
    private Button buttonOk = null!, buttonCancel = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose();
        base.Dispose(disposing); }
    private void InitializeComponent()
    {
        labelName = new Label();
        labelName.Name = "labelName";
        labelExtra = new Label();
        labelExtra.Name = "labelExtra";
        textName = new TextBox();
        textName.Name = "textName";
        textExtra = new TextBox();
        textExtra.Name = "textExtra";
        buttonOk = new Button();
        buttonOk.Name = "buttonOk";
        buttonCancel = new Button();
        buttonCancel.Name = "buttonCancel";
        SuspendLayout();
        Name = "PersonForm";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        labelName.Text = "Имя:";
        labelName.Location = new Point(20,20);
        labelName.AutoSize = true;
        textName.Location = new Point(20,48);
        textName.Size = new Size(350,27);
        labelExtra.Text = "Телефон / специализация:";
        labelExtra.Location = new Point(20,95);
        labelExtra.AutoSize = true;
        textExtra.Location = new Point(20,123);
        textExtra.Size = new Size(350,27);
        buttonOk.Text = "Сохранить";
        buttonOk.Location = new Point(160,175);
        buttonOk.Size = new Size(100,35);
        buttonOk.Click += buttonOk_Click;
        buttonCancel.Text = "Отмена";
        buttonCancel.Location = new Point(270,175);
        buttonCancel.Size = new Size(100,35);
        buttonCancel.DialogResult = DialogResult.Cancel;
        Text = "Данные человека";
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400,235);
        Controls.AddRange(new Control[] { labelName,textName,labelExtra,textExtra,buttonOk,buttonCancel });
        AcceptButton = buttonOk;
        CancelButton = buttonCancel;
        Font = new Font("Segoe UI",10);
        StartPosition = FormStartPosition.CenterParent;
        ResumeLayout(false);
        PerformLayout();
    }
}
