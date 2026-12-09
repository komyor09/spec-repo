using Poliklinika.Core.Models;
using Poliklinika.Core.Services;

namespace ClinicApp;

/// <summary>Диалог добавления и изменения врача.</summary>
public partial class DoctorEditForm : Form
{
    private readonly IClinicService _service;
    private readonly Doctor? _doctor;

    public DoctorEditForm(IClinicService service, Doctor? doctor)
    {
        _service = service;
        _doctor = doctor;
        InitializeComponent();

        // В списке показываем русские названия специальностей.
        foreach (DoctorKind kind in Enum.GetValues<DoctorKind>())
        {
            cmbKind.Items.Add(new KindItem(kind));
        }

        if (doctor == null)
        {
            Text = "Новый врач";
            cmbKind.SelectedIndex = 0;
            numCabinet.Value = 101;
        }
        else
        {
            Text = "Изменение врача";
            txtFullName.Text = doctor.FullName;
            numCabinet.Value = Math.Clamp(doctor.Cabinet, 1, 500);

            foreach (KindItem item in cmbKind.Items)
            {
                if (item.Kind == doctor.Kind)
                {
                    cmbKind.SelectedItem = item;
                    break;
                }
            }

            // Специальность врача при изменении не меняем.
            cmbKind.Enabled = false;
        }
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        if (cmbKind.SelectedItem is not KindItem selectedKind)
        {
            MessageBox.Show("Выберите специальность.", "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int cabinet = (int)numCabinet.Value;

        try
        {
            if (_doctor == null)
            {
                _service.AddDoctor(txtFullName.Text, selectedKind.Kind, cabinet);
            }
            else
            {
                _service.UpdateDoctor(_doctor.Id, txtFullName.Text, cabinet);
            }

            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException exception)
        {
            MessageBox.Show(exception.Message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Один пункт выпадающего списка специальностей.</summary>
    private sealed class KindItem
    {
        public KindItem(DoctorKind kind)
        {
            Kind = kind;
            Title = DoctorFactory.GetTitle(kind);
        }

        public DoctorKind Kind { get; }

        public string Title { get; }

        public override string ToString() => Title;
    }
}
