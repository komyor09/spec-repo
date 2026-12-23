using System.Drawing.Drawing2D;

namespace ClinicApp;

// Единый вид приложения: цвета, шрифт, таблицы, кнопки, вкладки.
// Всё применяется из кода форм — файлы *.Designer.cs не изменяются.
public static class UiTheme
{
    public static readonly Color Accent = Color.FromArgb(0x1F, 0x6F, 0xB2);
    public static readonly Color AccentLight = Color.FromArgb(0xE8, 0xF0, 0xF7);
    public static readonly Color FormBack = Color.FromArgb(0xF4, 0xF6, 0xFA);
    public static readonly Color TextColor = Color.FromArgb(0x1F, 0x29, 0x37);
    public static readonly Color Muted = Color.FromArgb(0x6B, 0x72, 0x80);
    public static readonly Color GridLine = Color.FromArgb(0xE3, 0xE8, 0xEF);
    public static readonly Color Stripe = Color.FromArgb(0xF7, 0xFA, 0xFC);
    public static readonly Color Border = Color.FromArgb(0xCB, 0xD5, 0xE1);
    public static readonly Color Danger = Color.FromArgb(0xDC, 0x26, 0x26);

    public static readonly Font BaseFont = new Font("Segoe UI", 10f);
    public static readonly Font BoldFont = new Font("Segoe UI", 10f, FontStyle.Bold);

    // Цвета статусов записи: массив из трёх цветов — по одному на статус (тема 3.3).
    // Порядок совпадает с перечислением AppointmentStatus: Planned, Completed, Cancelled.
    private static readonly Color[] StatusColors =
    {
        Accent,   // запланирована
        Muted,    // приём прошёл
        Danger    // отменена
    };

    // Общее для формы: шрифт, цвет фона, иконка программы.
    public static void ApplyForm(Form form)
    {
        form.Font = BaseFont;
        form.BackColor = FormBack;
        form.ForeColor = TextColor;

        try
        {
            form.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }
        catch (Exception)
        {
            // не смогли взять иконку — окно останется со стандартной, не страшно
        }
    }

    // Таблица: светлая шапка с акцентом, зебра, высокие строки, мягкие линии.
    public static void ApplyGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Color.White;
        grid.GridColor = GridLine;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.RowTemplate.Height = 32;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 38;

        DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
        header.BackColor = AccentLight;
        header.ForeColor = TextColor;
        header.Font = BoldFont;
        header.Alignment = DataGridViewContentAlignment.MiddleLeft;
        header.Padding = new Padding(4, 0, 4, 0);
        header.SelectionBackColor = AccentLight;
        header.SelectionForeColor = TextColor;
        header.WrapMode = DataGridViewTriState.False;

        DataGridViewCellStyle cell = grid.DefaultCellStyle;
        cell.BackColor = Color.White;
        cell.ForeColor = TextColor;
        cell.Font = BaseFont;
        cell.Padding = new Padding(4, 0, 4, 0);
        cell.SelectionBackColor = Accent;
        cell.SelectionForeColor = Color.White;

        DataGridViewCellStyle stripe = grid.AlternatingRowsDefaultCellStyle;
        stripe.BackColor = Stripe;
        stripe.ForeColor = TextColor;
        stripe.Padding = new Padding(4, 0, 4, 0);
        stripe.SelectionBackColor = Accent;
        stripe.SelectionForeColor = Color.White;
    }

    // Ширины колонок: вес — доля ширины таблицы, Right — числа прижаты вправо.
    // Вызывать после каждой привязки DataSource: колонки создаются заново.
    public static void SetColumns(DataGridView grid, params (float Weight, bool Right)[] columns)
    {
        int count = Math.Min(grid.Columns.Count, columns.Length);

        for (int i = 0; i < count; i++)
        {
            DataGridViewColumn column = grid.Columns[i];
            column.FillWeight = columns[i].Weight;
            column.MinimumWidth = 40;

            // Вместо длинного «Номер» в первой колонке — короткий знак «№».
            if (column.HeaderText == "Номер")
            {
                column.HeaderText = "№";
            }

            if (columns[i].Right)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                DataGridViewCellStyle header = new DataGridViewCellStyle(grid.ColumnHeadersDefaultCellStyle);
                header.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.HeaderCell.Style = header;
            }
        }
    }

    // Формат чисел в колонке (например, «1 500 руб.»).
    public static void FormatColumn(DataGridView grid, int columnIndex, string format)
    {
        if (columnIndex < grid.Columns.Count)
        {
            grid.Columns[columnIndex].DefaultCellStyle.Format = format;
        }
    }

    // Красит текст в колонке статуса: цвет берётся из массива StatusColors по номеру статуса.
    public static void ColorStatusColumn(DataGridView grid, int columnIndex)
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            string text = row.Cells[columnIndex].Value?.ToString() ?? "";

            // Текст статуса → его номер в перечислении AppointmentStatus.
            int index = text switch
            {
                Formats.StatusPlanned => (int)AppointmentStatus.Planned,
                Formats.StatusCompleted => (int)AppointmentStatus.Completed,
                Formats.StatusCancelled => (int)AppointmentStatus.Cancelled,
                _ => -1
            };

            if (index >= 0)
            {
                row.Cells[columnIndex].Style.ForeColor = StatusColors[index];
                row.Cells[columnIndex].Style.SelectionForeColor = Color.White;
            }

            row.DefaultCellStyle.SelectionForeColor = Color.White;
        }
    }

    // Вкладки: шире, выбранная — белая с акцентной полоской снизу.
    public static void ApplyTabs(TabControl tabs)
    {
        tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabs.SizeMode = TabSizeMode.Fixed;
        tabs.ItemSize = new Size(140, 36);
        tabs.Font = BaseFont;

        foreach (TabPage page in tabs.TabPages)
        {
            page.BackColor = FormBack;
        }

        tabs.DrawItem += (sender, e) => DrawTab(tabs, e);
    }

    private static void DrawTab(TabControl tabs, DrawItemEventArgs e)
    {
        TabPage page = tabs.TabPages[e.Index];
        Rectangle bounds = e.Bounds;
        bool selected = e.Index == tabs.SelectedIndex;

        using (SolidBrush background = new SolidBrush(selected ? Color.White : AccentLight))
        {
            e.Graphics.FillRectangle(background, bounds);
        }

        if (selected)
        {
            using SolidBrush line = new SolidBrush(Accent);
            e.Graphics.FillRectangle(line, bounds.X, bounds.Bottom - 3, bounds.Width, 3);
        }

        TextRenderer.DrawText(
            e.Graphics,
            page.Text,
            selected ? BoldFont : BaseFont,
            bounds,
            selected ? Accent : TextColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    // Главная кнопка: акцентная заливка, белый жирный текст.
    public static void ApplyPrimaryButton(Button button)
    {
        PrepareButton(button);
        button.Font = BoldFont;
        button.BackColor = Accent;
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(0x18, 0x5C, 0x96);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(0x14, 0x4C, 0x7C);
        FitWidth(button);
    }

    // Обычная кнопка: белая с тонкой рамкой.
    public static void ApplyButton(Button button)
    {
        PrepareButton(button);
        button.Font = BaseFont;
        button.BackColor = Color.White;
        button.ForeColor = TextColor;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = AccentLight;
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(0xD6, 0xE4, 0xF0);
        FitWidth(button);
    }

    // Опасная кнопка (удалить, отменить): как обычная, но с красным текстом.
    public static void ApplyDangerButton(Button button)
    {
        ApplyButton(button);
        button.ForeColor = Danger;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(0xFD, 0xEC, 0xEC);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(0xFB, 0xD9, 0xD9);
    }

    private static void PrepareButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
        button.Height = 36;
    }

    // После смены шрифта кнопка может стать уже текста — расширяем.
    private static void FitWidth(Button button)
    {
        int needed = TextRenderer.MeasureText(button.Text, button.Font).Width + 36;
        if (button.Width < needed)
        {
            button.Width = needed;
        }
    }

    // Кнопки в нижней панели — в ряд с одинаковыми промежутками по центру высоты.
    public static void LayoutButtons(Panel panel)
    {
        int x = 10;

        foreach (Control control in panel.Controls.Cast<Control>().OrderBy(item => item.Left))
        {
            control.Left = x;
            control.Top = (panel.Height - control.Height) / 2;
            x = control.Right + 10;
        }
    }

    // Кнопки диалога — справа внизу: сначала «ОК», за ней «Отмена».
    public static void PlaceDialogButtons(Form form, Button ok, Button cancel, int top)
    {
        int right = form.ClientSize.Width - 20;

        cancel.Left = right - cancel.Width;
        ok.Left = cancel.Left - 10 - ok.Width;
        cancel.Top = top;
        ok.Top = top;
    }
}
