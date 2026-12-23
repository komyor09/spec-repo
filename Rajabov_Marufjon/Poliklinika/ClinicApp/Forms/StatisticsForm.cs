namespace ClinicApp;

// Окно «Статистика»: итоги по записям (темы 11.2, 11.3, 5.3, 8.3).
// Строится целиком в коде — файл Designer ему не нужен.
public sealed class StatisticsForm : BaseForm
{
    private const int PageSize = 5;   // сколько врачей показываем на одной странице

    private readonly IStatisticsService _statistics;

    private readonly Label _totals = new Label();
    private readonly Label _revenue = new Label();
    private readonly Label _leader = new Label();
    private readonly DataGridView _grid = new DataGridView();
    private readonly Button _btnPrev = new Button();
    private readonly Button _btnNext = new Button();
    private readonly Label _pageInfo = new Label();

    private StatisticsReport _report = null!;
    private int _pageNumber = 1;

    public StatisticsForm(IStatisticsService statistics)
    {
        _statistics = statistics;

        Text = "Статистика";
        ClientSize = new Size(780, 540);
        StartPosition = FormStartPosition.CenterParent;

        BuildUi();
        ApplyTheme();

        RefreshPage();
    }

    // Расставляет надписи, таблицу и кнопки перелистывания.
    private void BuildUi()
    {
        _totals.AutoSize = true;
        _totals.Location = new Point(20, 14);
        _totals.Font = UiTheme.BoldFont;

        _revenue.AutoSize = true;
        _revenue.Location = new Point(20, 40);

        _leader.AutoSize = true;
        _leader.Location = new Point(20, 64);
        _leader.ForeColor = UiTheme.Accent;

        _grid.Location = new Point(20, 98);
        _grid.Size = new Size(740, 340);
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _grid.ReadOnly = true;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        UiTheme.ApplyGrid(_grid);

        _btnPrev.Text = "← Назад";
        _btnNext.Text = "Вперёд →";
        UiTheme.ApplyButton(_btnPrev);
        UiTheme.ApplyButton(_btnNext);

        int buttonsTop = ClientSize.Height - 52;
        _btnPrev.Location = new Point(20, buttonsTop);
        _btnNext.Location = new Point(130, buttonsTop);
        _btnPrev.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        _pageInfo.AutoSize = true;
        _pageInfo.Location = new Point(260, buttonsTop + 9);
        _pageInfo.ForeColor = UiTheme.Muted;

        _btnPrev.Click += btnPrev_Click;
        _btnNext.Click += btnNext_Click;

        Controls.AddRange(new Control[] { _totals, _revenue, _leader, _grid, _btnPrev, _btnNext, _pageInfo });
    }

    // Пересчитывает отчёт и показывает нужную страницу списка врачей.
    private void RefreshPage()
    {
        _report = _statistics.Build();

        _totals.Text =
            $"Всего записей: {_report.Total} (запланировано: {_report.Planned}, " +
            $"прошло: {_report.Completed}, отменено: {_report.Cancelled})";

        // Money печатается через свой ToString: «12 400 руб.»
        _revenue.Text = "Выручка по активным записям: " + _report.TotalRevenue;

        // Обобщённый метод Paginate<T> режет список врачей на страницы (тема 11.3).
        Page<DoctorStat> page = _report.ByDoctor.Paginate(_pageNumber, PageSize);
        _pageNumber = page.PageNumber;

        _grid.DataSource = page.Items
            .Select(stat => new
            {
                Врач = stat.Doctor.FullName,
                Специальность = stat.Doctor.Specialty,
                Приёмов = stat.Count,
                Выручка = stat.Revenue.ToString()
            })
            .ToList();

        UiTheme.SetColumns(_grid, (280, false), (140, false), (90, true), (140, true));

        // Короткое имя возвращается кортежем из двух значений (тема 4.3).
        if (_report.Leader == null)
        {
            _leader.Text = "Активных записей пока нет.";
        }
        else
        {
            (string surname, string initials) = Formats.ShortName(_report.Leader.Doctor.FullName);
            _leader.Text =
                $"Лидер по выручке: {surname} {initials}, {_report.Leader.Doctor.Specialty} — {_report.Leader.Revenue}";
        }

        _pageInfo.Text = $"Страница {page.PageNumber} из {page.TotalPages} · всего врачей с записями: {page.TotalCount}";
        _btnPrev.Enabled = page.HasPreviousPage;
        _btnNext.Enabled = page.HasNextPage;
    }

    private void btnPrev_Click(object? sender, EventArgs e)
    {
        _pageNumber--;
        RefreshPage();
    }

    private void btnNext_Click(object? sender, EventArgs e)
    {
        _pageNumber++;
        RefreshPage();
    }
}
