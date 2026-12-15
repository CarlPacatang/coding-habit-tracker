using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

// Main habit dashboard window separated from Program.cs
public class DashboardForm : Form
{
    private readonly IHabitRepository _repository;
    private readonly HabitAnalyticsService _analytics;
    private readonly AuthenticatedSession _session;

    private List<CodingHabit> _allHabits = new();

    private readonly TextBox _habitNameInput;
    private readonly ComboBox _statusCombo;
    private readonly DateTimePicker _datePicker;
    private readonly TextBox _searchInput;
    private readonly ComboBox _filterCombo;
    private readonly DataGridView _grid;

    private readonly Label _lblTotal;
    private readonly Label _lblToday;
    private readonly Label _lblCompleted;
    private readonly Label _lblRate;

    public bool SignOutRequested { get; private set; }

    public DashboardForm(IHabitRepository repository, HabitAnalyticsService analytics, AuthenticatedSession session)
    {
        _repository = repository;
        _analytics = analytics;
        _session = session;

        var sidebarBg = Color.FromArgb(15, 23, 42);
        var sidebarCardBg = Color.FromArgb(30, 41, 59);
        var indigo = Color.FromArgb(79, 70, 229);
        var green = Color.FromArgb(22, 163, 74);
        var sky = Color.FromArgb(14, 165, 233);
        var amber = Color.FromArgb(217, 119, 6);
        var red = Color.FromArgb(220, 38, 38);
        var slate = Color.FromArgb(100, 116, 139);
        var pageBg = Color.FromArgb(241, 245, 249);

        Text = $"Coding Habit Tracker — {_session.Username}";
        Size = new Size(1140, 690);
        MinimumSize = new Size(980, 600);
        BackColor = pageBg;
        Font = new Font("Segoe UI", 10);
        StartPosition = FormStartPosition.CenterScreen;

        // LEFT SIDEBAR
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 285, BackColor = sidebarBg };

        var brandLabel = new Label
        {
            Text = "CODING HABIT TRACKER",
            Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold),
            ForeColor = Color.FromArgb(129, 140, 248),
            Location = new Point(24, 22),
            AutoSize = true
        };

        var userBadge = new Panel { Location = new Point(24, 44), Size = new Size(236, 52), BackColor = sidebarCardBg };
        var userTitle = new Label
        {
            Text = _session.Username,
            Font = new Font("Segoe UI Semibold", 11),
            ForeColor = Color.White,
            Location = new Point(12, 7),
            AutoSize = true
        };
        var userSub = new Label
        {
            Text = "Connected  •  coding_habit_db",
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(12, 29),
            AutoSize = true
        };
        userBadge.Controls.AddRange(new Control[] { userTitle, userSub });

        Label FieldCaption(string text, int top) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI Semibold", 8f),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(24, top),
            AutoSize = true
        };

        _habitNameInput = new TextBox
        {
            Location = new Point(24, 136),
            Width = 236,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "e.g., Java OOP, SQL JOINs..."
        };

        _statusCombo = new ComboBox
        {
            Location = new Point(24, 198),
            Width = 236,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _statusCombo.Items.AddRange(new object[] { "Completed", "In Progress", "Planned" });
        _statusCombo.SelectedIndex = 0;

        _datePicker = new DateTimePicker
        {
            Location = new Point(24, 260),
            Width = 236,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "yyyy-MM-dd"
        };

        var btnCreate = new Button { Text = "Save New Habit", Location = new Point(24, 314), Width = 236 };
        var btnUpdate = new Button { Text = "Update Selected", Location = new Point(24, 360), Width = 236 };
        var btnDelete = new Button { Text = "Delete Selected", Location = new Point(24, 406), Width = 236 };
        var btnClear = new Button { Text = "Clear Form", Location = new Point(24, 452), Width = 236 };

        StyleButton(btnCreate, green);
        StyleButton(btnUpdate, amber);
        StyleButton(btnDelete, red);
        StyleButton(btnClear, slate);

        var btnSignOut = new Button
        {
            Text = "Sign Out",
            Location = new Point(24, 592),
            Size = new Size(236, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = sidebarCardBg,
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI Semibold", 9.5f),
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        btnSignOut.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
        btnSignOut.Click += (sender, args) =>
        {
            SignOutRequested = true;
            Close();
        };

        sidebar.Controls.AddRange(new Control[]
        {
            brandLabel, userBadge,
            FieldCaption("HABIT NAME", 116), _habitNameInput,
            FieldCaption("STATUS", 178), _statusCombo,
            FieldCaption("DATE (FOR NEW HABITS)", 240), _datePicker,
            btnCreate, btnUpdate, btnDelete, btnClear,
            btnSignOut
        });

        // RIGHT MAIN CONTENT
        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(26), BackColor = pageBg };
        var topbar = new Panel { Dock = DockStyle.Top, Height = 200, BackColor = pageBg };

        var pageTitle = new Label
        {
            Text = "Habit Dashboard",
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            ForeColor = sidebarBg,
            Location = new Point(0, 0),
            AutoSize = true
        };

        var pageHint = new Label
        {
            Text = "Select any row to edit or delete it. Use search and status filter to narrow your logs.",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(2, 35),
            AutoSize = true
        };

        var cardTotal = BuildStatCard("TOTAL LOGS", indigo, new Point(0, 66), out _lblTotal);
        var cardToday = BuildStatCard("LOGGED TODAY", green, new Point(206, 66), out _lblToday);
        var cardCompleted = BuildStatCard("COMPLETED", sky, new Point(412, 66), out _lblCompleted);
        var cardRate = BuildStatCard("COMPLETION RATE", amber, new Point(618, 66), out _lblRate);

        _searchInput = new TextBox
        {
            Location = new Point(0, 156),
            Width = 310,
            Font = new Font("Segoe UI", 10),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Search habit name or date..."
        };

        _filterCombo = new ComboBox
        {
            Location = new Point(324, 156),
            Width = 170,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _filterCombo.Items.AddRange(new object[] { "All Statuses", "Completed", "In Progress", "Planned" });
        _filterCombo.SelectedIndex = 0;

        topbar.Controls.AddRange(new Control[]
        {
            pageTitle, pageHint,
            cardTotal, cardToday, cardCompleted, cardRate,
            _searchInput, _filterCombo
        });

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BorderStyle = BorderStyle.None,
            BackgroundColor = Color.White,
            GridColor = Color.FromArgb(226, 232, 240),
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 42,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        _grid.RowTemplate.Height = 38;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = sidebarBg;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = sidebarBg;
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
        _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        _grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
        _grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

        _grid.Columns.Add("id", "ID");
        _grid.Columns.Add("date", "Date");
        _grid.Columns.Add("name", "Habit");
        _grid.Columns.Add("status", "Status");
        _grid.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        _grid.Columns[0].Width = 60;
        _grid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        _grid.Columns[1].Width = 120;
        _grid.Columns[2].FillWeight = 220;
        _grid.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        _grid.Columns[3].Width = 130;

        _grid.CellFormatting += (sender, cellArgs) =>
        {
            if (cellArgs.ColumnIndex == 3 && cellArgs.Value is string statusText)
            {
                cellArgs.CellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
                cellArgs.CellStyle.ForeColor = statusText == "Completed"
                    ? green
                    : statusText == "In Progress" ? indigo : amber;
            }
        };

        // Wire up events
        _grid.SelectionChanged += HandleSelectionChanged;
        btnCreate.Click += HandleCreate;
        btnUpdate.Click += HandleUpdate;
        btnDelete.Click += HandleDelete;
        btnClear.Click += (sender, args) => ResetForm();
        _searchInput.TextChanged += (sender, args) => RenderRows();
        _filterCombo.SelectedIndexChanged += (sender, args) => RenderRows();

        content.Controls.Add(_grid);
        content.Controls.Add(topbar);

        Controls.Add(content);
        Controls.Add(sidebar);

        RefreshDashboard();
    }

    private static void StyleButton(Button targetButton, Color color)
    {
        targetButton.FlatStyle = FlatStyle.Flat;
        targetButton.FlatAppearance.BorderSize = 0;
        targetButton.BackColor = color;
        targetButton.ForeColor = Color.White;
        targetButton.Font = new Font("Segoe UI Semibold", 10);
        targetButton.Height = 38;
        targetButton.TextAlign = ContentAlignment.MiddleLeft;
        targetButton.Padding = new Padding(12, 0, 0, 0);
        targetButton.Cursor = Cursors.Hand;
        targetButton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.2f);
        targetButton.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(color, 0.1f);
    }

    private static Panel BuildStatCard(string caption, Color accent, Point location, out Label valueLabel)
    {
        var card = new Panel { Location = location, Size = new Size(192, 74), BackColor = Color.White };
        var strip = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
        var title = new Label
        {
            Text = caption,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI Semibold", 8f),
            Location = new Point(16, 10),
            AutoSize = true
        };
        valueLabel = new Label
        {
            Text = "0",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(14, 30),
            AutoSize = true
        };
        card.Controls.AddRange(new Control[] { strip, title, valueLabel });
        return card;
    }

    private void RenderRows()
    {
        string selectedFilter = _filterCombo.SelectedItem?.ToString() ?? "All Statuses";
        List<CodingHabit> visibleHabits = _analytics.FilterHabits(_allHabits, _searchInput.Text, selectedFilter);

        _grid.Rows.Clear();
        foreach (CodingHabit habitRecord in visibleHabits)
        {
            int rowIndex = _grid.Rows.Add(
                habitRecord.Id,
                habitRecord.HabitDate,
                habitRecord.HabitName,
                habitRecord.Status
            );
            _grid.Rows[rowIndex].Tag = habitRecord;
        }

        _grid.ClearSelection();
        _grid.CurrentCell = null;
    }

    private void RefreshDashboard()
    {
        _allHabits = _repository.FetchAll(_session.UserId);
        HabitSummary summary = _analytics.CalculateSummary(_allHabits);

        _lblTotal.Text = summary.TotalLogs.ToString();
        _lblToday.Text = summary.LoggedToday.ToString();
        _lblCompleted.Text = summary.CompletedCount.ToString();
        _lblRate.Text = $"{summary.CompletionRate}%";

        RenderRows();
    }

    private void ResetForm()
    {
        _grid.ClearSelection();
        _grid.CurrentCell = null;
        _habitNameInput.Clear();
        _statusCombo.SelectedIndex = 0;
        _datePicker.Value = DateTime.Today;
        _habitNameInput.Focus();
    }

    private void HandleSelectionChanged(object? sender, EventArgs args)
    {
        if (_grid.CurrentRow?.Tag is not CodingHabit selectedHabit)
            return;

        _habitNameInput.Text = selectedHabit.HabitName;
        _statusCombo.SelectedItem = _statusCombo.Items.Contains(selectedHabit.Status)
            ? selectedHabit.Status
            : "Completed";

        if (DateTime.TryParse(selectedHabit.HabitDate, out DateTime parsedDate))
            _datePicker.Value = parsedDate;
    }

    private void HandleCreate(object? sender, EventArgs args)
    {
        if (string.IsNullOrWhiteSpace(_habitNameInput.Text))
        {
            MessageBox.Show("Enter a habit name first.", "Save Habit");
            return;
        }

        try
        {
            string selectedStatus = _statusCombo.SelectedItem?.ToString() ?? "Completed";
            string selectedDate = _datePicker.Value.ToString("yyyy-MM-dd");
            var newHabit = new CodingHabit(_session.UserId, selectedDate, _habitNameInput.Text.Trim(), selectedStatus);

            _repository.Insert(newHabit);
            ResetForm();
            RefreshDashboard();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error on Save:\n{ex.Message}", "Error");
        }
    }

    private void HandleUpdate(object? sender, EventArgs args)
    {
        if (_grid.CurrentRow?.Tag is not CodingHabit selectedHabit)
        {
            MessageBox.Show("Select a habit from the table first.", "Update");
            return;
        }

        if (string.IsNullOrWhiteSpace(_habitNameInput.Text))
        {
            MessageBox.Show("Enter the updated habit name first.", "Update");
            return;
        }

        try
        {
            string selectedStatus = _statusCombo.SelectedItem?.ToString() ?? "Completed";
            _repository.Update(selectedHabit.Id, _session.UserId, _habitNameInput.Text.Trim(), selectedStatus);
            ResetForm();
            RefreshDashboard();
            MessageBox.Show("Habit updated in database.", "Updated");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error on Update:\n{ex.Message}", "Error");
        }
    }

    private void HandleDelete(object? sender, EventArgs args)
    {
        if (_grid.CurrentRow?.Tag is not CodingHabit selectedHabit)
        {
            MessageBox.Show("Select a habit from the table first.", "Delete");
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Delete \"{selectedHabit.HabitName}\"?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            _repository.Delete(selectedHabit.Id, _session.UserId);
            ResetForm();
            RefreshDashboard();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error on Delete:\n{ex.Message}", "Error");
        }
    }
}