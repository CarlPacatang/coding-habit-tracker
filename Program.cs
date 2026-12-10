using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

class Program
{
    const string ConnStr = "server=127.0.0.1;port=3306;database=coding_habit_db;uid=CarlFran;pwd=1234;";

    // Shared flat button styling for sidebar actions
    static void StyleButton(Button targetButton, Color color)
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

    // Builds a clean stat card with a colored left accent bar
    static Panel BuildStatCard(string caption, Color accent, Point location, out Label valueLabel)
    {
        var card = new Panel
        {
            Location = location,
            Size = new Size(192, 74),
            BackColor = Color.White
        };

        var strip = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accent
        };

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

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var authService = new AuthService(ConnStr);
        var repository = new HabitRepository(ConnStr);

        // Loops so clicking "Sign Out" returns cleanly to the LoginForm
        while (true)
        {
            try
            {
                using var loginForm = new LoginForm(authService);
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.CurrentSession == null)
                    break;

                bool signedOut = RunDashboard(repository, loginForm.CurrentSession.Username);
                if (!signedOut)
                    break;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to MySQL:\n{ex.Message}", "Connection Error");
                break;
            }
        }
    }

    // Returns true if the user clicked Sign Out, or false if they closed the app
    static bool RunDashboard(HabitRepository repository, string activeUsername)
    {
        bool signOutRequested = false;

        // Color palette matching LoginForm
        var sidebarBg = Color.FromArgb(15, 23, 42);
        var sidebarCardBg = Color.FromArgb(30, 41, 59);
        var indigo = Color.FromArgb(79, 70, 229);
        var green = Color.FromArgb(22, 163, 74);
        var sky = Color.FromArgb(14, 165, 233);
        var amber = Color.FromArgb(217, 119, 6);
        var red = Color.FromArgb(220, 38, 38);
        var slate = Color.FromArgb(100, 116, 139);
        var pageBg = Color.FromArgb(241, 245, 249);

        List<CodingHabit> allHabits = new();

        var form = new Form
        {
            Text = $"Coding Habit Tracker — {activeUsername}",
            Size = new Size(1140, 690),
            MinimumSize = new Size(980, 600),
            BackColor = pageBg,
            Font = new Font("Segoe UI", 10),
            StartPosition = FormStartPosition.CenterScreen
        };

        // LEFT SIDEBAR
        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 285,
            BackColor = sidebarBg
        };

        var brandLabel = new Label
        {
            Text = "CODING HABIT TRACKER",
            Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold),
            ForeColor = Color.FromArgb(129, 140, 248),
            Location = new Point(24, 22),
            AutoSize = true
        };

        // Compact user badge inside the sidebar
        var userBadge = new Panel
        {
            Location = new Point(24, 44),
            Size = new Size(236, 52),
            BackColor = sidebarCardBg
        };

        var userTitle = new Label
        {
            Text = activeUsername,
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

        var habitNameLabel = FieldCaption("HABIT NAME", 116);
        var habitNameInput = new TextBox
        {
            Location = new Point(24, 136),
            Width = 236,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "e.g., Java OOP, SQL JOINs..."
        };

        var statusLabel = FieldCaption("STATUS", 178);
        var statusCombo = new ComboBox
        {
            Location = new Point(24, 198),
            Width = 236,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        statusCombo.Items.AddRange(new object[] { "Completed", "In Progress", "Planned" });
        statusCombo.SelectedIndex = 0;

        var dateLabel = FieldCaption("DATE (FOR NEW HABITS)", 240);
        var datePicker = new DateTimePicker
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

        // Sign Out button anchored to the bottom of the sidebar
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
        btnSignOut.Click += (sender, eventArgs) =>
        {
            signOutRequested = true;
            form.Close();
        };

        sidebar.Controls.AddRange(new Control[]
        {
            brandLabel, userBadge,
            habitNameLabel, habitNameInput,
            statusLabel, statusCombo,
            dateLabel, datePicker,
            btnCreate, btnUpdate, btnDelete, btnClear,
            btnSignOut
        });

        // RIGHT MAIN CONTENT
        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(26),
            BackColor = pageBg
        };

        var topbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 200,
            BackColor = pageBg
        };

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

        // 4 summary stat cards
        var cardTotal = BuildStatCard("TOTAL LOGS", indigo, new Point(0, 66), out Label lblTotal);
        var cardToday = BuildStatCard("LOGGED TODAY", green, new Point(206, 66), out Label lblToday);
        var cardCompleted = BuildStatCard("COMPLETED", sky, new Point(412, 66), out Label lblCompleted);
        var cardRate = BuildStatCard("COMPLETION RATE", amber, new Point(618, 66), out Label lblRate);

        // Search box + status filter dropdown
        var searchInput = new TextBox
        {
            Location = new Point(0, 156),
            Width = 310,
            Font = new Font("Segoe UI", 10),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Search habit name or date..."
        };

        var filterCombo = new ComboBox
        {
            Location = new Point(324, 156),
            Width = 170,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        filterCombo.Items.AddRange(new object[] { "All Statuses", "Completed", "In Progress", "Planned" });
        filterCombo.SelectedIndex = 0;

        topbar.Controls.AddRange(new Control[]
        {
            pageTitle, pageHint,
            cardTotal, cardToday, cardCompleted, cardRate,
            searchInput, filterCombo
        });

        // Data table
        var grid = new DataGridView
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
        grid.RowTemplate.Height = 38;
        grid.ColumnHeadersDefaultCellStyle.BackColor = sidebarBg;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = sidebarBg;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

        grid.Columns.Add("id", "ID");
        grid.Columns.Add("date", "Date");
        grid.Columns.Add("name", "Habit");
        grid.Columns.Add("status", "Status");
        grid.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        grid.Columns[0].Width = 60;
        grid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        grid.Columns[1].Width = 120;
        grid.Columns[2].FillWeight = 220;
        grid.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        grid.Columns[3].Width = 130;

        // Color-codes the Status column for quick scanning
        grid.CellFormatting += (sender, cellArgs) =>
        {
            if (cellArgs.ColumnIndex == 3 && cellArgs.Value is string statusText)
            {
                cellArgs.CellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
                cellArgs.CellStyle.ForeColor = statusText == "Completed"
                    ? green
                    : statusText == "In Progress" ? indigo : amber;
            }
        };

        // Filters the in-memory habit list by search text and status dropdown
        void RenderRows()
        {
            string query = searchInput.Text.Trim().ToLowerInvariant();
            string selectedFilter = filterCombo.SelectedItem?.ToString() ?? "All Statuses";

            IEnumerable<CodingHabit> visibleHabits = allHabits.Where(item =>
            {
                bool matchesSearch = string.IsNullOrEmpty(query)
                    || item.HabitName.ToLowerInvariant().Contains(query)
                    || item.HabitDate.ToLowerInvariant().Contains(query);

                bool matchesStatus = selectedFilter == "All Statuses" || item.Status == selectedFilter;
                return matchesSearch && matchesStatus;
            });

            grid.Rows.Clear();
            foreach (CodingHabit habitRecord in visibleHabits)
            {
                int rowIndex = grid.Rows.Add(
                    habitRecord.Id,
                    habitRecord.HabitDate,
                    habitRecord.HabitName,
                    habitRecord.Status
                );
                grid.Rows[rowIndex].Tag = habitRecord;
            }

            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        // Reloads records from MySQL and updates all 4 stat cards
        void RefreshDashboard()
        {
            allHabits = repository.FetchAll();
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            int totalCount = allHabits.Count;
            int todayCount = allHabits.Count(item => item.HabitDate == today);
            int completedCount = allHabits.Count(item => item.Status == "Completed");
            int completionRate = totalCount == 0 ? 0 : (int)Math.Round(completedCount * 100.0 / totalCount);

            lblTotal.Text = totalCount.ToString();
            lblToday.Text = todayCount.ToString();
            lblCompleted.Text = completedCount.ToString();
            lblRate.Text = $"{completionRate}%";

            RenderRows();
        }

        // Resets sidebar inputs and clears table selection
        void ResetForm()
        {
            grid.ClearSelection();
            grid.CurrentCell = null;
            habitNameInput.Clear();
            statusCombo.SelectedIndex = 0;
            datePicker.Value = DateTime.Today;
            habitNameInput.Focus();
        }

        // Loads the clicked row into the sidebar fields
        grid.SelectionChanged += (sender, eventArgs) =>
        {
            if (grid.CurrentRow?.Tag is not CodingHabit selectedHabit)
                return;

            habitNameInput.Text = selectedHabit.HabitName;
            statusCombo.SelectedItem = statusCombo.Items.Contains(selectedHabit.Status)
                ? selectedHabit.Status
                : "Completed";

            if (DateTime.TryParse(selectedHabit.HabitDate, out DateTime parsedDate))
                datePicker.Value = parsedDate;
        };

        // Inserts a new habit into MySQL
        btnCreate.Click += (sender, eventArgs) =>
        {
            if (string.IsNullOrWhiteSpace(habitNameInput.Text))
            {
                MessageBox.Show("Enter a habit name first.", "Save Habit");
                return;
            }

            try
            {
                string selectedStatus = statusCombo.SelectedItem?.ToString() ?? "Completed";
                string selectedDate = datePicker.Value.ToString("yyyy-MM-dd");
                var newHabit = new CodingHabit(selectedDate, habitNameInput.Text.Trim(), selectedStatus);

                repository.Insert(newHabit);
                ResetForm();
                RefreshDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error on Save:\n{ex.Message}", "Error");
            }
        };

        // Updates the selected habit's name and status in MySQL
        btnUpdate.Click += (sender, eventArgs) =>
        {
            if (grid.CurrentRow?.Tag is not CodingHabit selectedHabit)
            {
                MessageBox.Show("Select a habit from the table first.", "Update");
                return;
            }

            if (string.IsNullOrWhiteSpace(habitNameInput.Text))
            {
                MessageBox.Show("Enter the updated habit name first.", "Update");
                return;
            }

            try
            {
                string selectedStatus = statusCombo.SelectedItem?.ToString() ?? "Completed";
                repository.Update(selectedHabit.Id, habitNameInput.Text.Trim(), selectedStatus);
                ResetForm();
                RefreshDashboard();
                MessageBox.Show("Habit updated in database.", "Updated");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error on Update:\n{ex.Message}", "Error");
            }
        };

        // Confirms before deleting the selected habit from MySQL
        btnDelete.Click += (sender, eventArgs) =>
        {
            if (grid.CurrentRow?.Tag is not CodingHabit selectedHabit)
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
                repository.Delete(selectedHabit.Id);
                ResetForm();
                RefreshDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error on Delete:\n{ex.Message}", "Error");
            }
        };

        btnClear.Click += (sender, eventArgs) => ResetForm();
        searchInput.TextChanged += (sender, eventArgs) => RenderRows();
        filterCombo.SelectedIndexChanged += (sender, eventArgs) => RenderRows();

        RefreshDashboard();

        content.Controls.Add(grid);
        content.Controls.Add(topbar);

        form.Controls.Add(content);
        form.Controls.Add(sidebar);
        Application.Run(form);

        return signOutRequested;
    }
}