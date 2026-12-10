using System;
using System.Drawing;
using System.Windows.Forms;

public class LoginForm : Form
{
    private readonly AuthService _authService;
    private bool _registerMode;

    private readonly Label _titleLabel;
    private readonly Label _subtitleLabel;
    private readonly Label _fullNameLabel;
    private readonly TextBox _fullNameBox;
    private readonly Label _usernameLabel;
    private readonly TextBox _usernameBox;
    private readonly Label _passwordLabel;
    private readonly TextBox _passwordBox;
    private readonly CheckBox _showPasswordBox;
    private readonly Label _messageLabel;
    private readonly Button _submitButton;
    private readonly LinkLabel _switchModeLink;

    public AuthenticatedSession? CurrentSession { get; private set; }

    public LoginForm(AuthService authService)
    {
        _authService = authService;

        Text = "HabitTracker — Sign In";
        Size = new Size(820, 490);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var leftPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 320,
            BackColor = Color.FromArgb(15, 23, 42)
        };

        var brandTag = new Label
        {
            Text = "CODING HABIT TRACKER",
            Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(129, 140, 248),
            Location = new Point(28, 45),
            AutoSize = true
        };

        var brandHeadline = new Label
        {
            Text = "Stay consistent.\nTrack every session.",
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(26, 78),
            Size = new Size(265, 85)
        };

        var brandCopy = new Label
        {
            Text = "Sign in to manage your personal coding habits, study minutes, and status logs.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(28, 172),
            Size = new Size(260, 65)
        };

        leftPanel.Controls.AddRange(new Control[] { brandTag, brandHeadline, brandCopy });

        var formPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        _titleLabel = new Label
        {
            Text = "Sign In",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(45, 34),
            AutoSize = true
        };

        _subtitleLabel = new Label
        {
            Text = "Enter your account credentials to continue.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(47, 70),
            AutoSize = true
        };

        _fullNameLabel = new Label
        {
            Text = "FULL NAME",
            Font = new Font("Segoe UI Semibold", 8f),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(47, 106),
            AutoSize = true,
            Visible = false
        };

        _fullNameBox = new TextBox
        {
            Location = new Point(47, 126),
            Width = 380,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Your full name",
            Visible = false
        };

        _usernameLabel = new Label
        {
            Text = "USERNAME",
            Font = new Font("Segoe UI Semibold", 8f),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(47, 110),
            AutoSize = true
        };

        _usernameBox = new TextBox
        {
            Location = new Point(47, 130),
            Width = 380,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Enter username"
        };

        _passwordLabel = new Label
        {
            Text = "PASSWORD",
            Font = new Font("Segoe UI Semibold", 8f),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(47, 174),
            AutoSize = true
        };

        _passwordBox = new TextBox
        {
            Location = new Point(47, 194),
            Width = 380,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            UseSystemPasswordChar = true,
            PlaceholderText = "Enter password"
        };

        _showPasswordBox = new CheckBox
        {
            Text = "Show password",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(47, 228),
            AutoSize = true
        };
        _showPasswordBox.CheckedChanged += (sender, args) =>
        {
            _passwordBox.UseSystemPasswordChar = !_showPasswordBox.Checked;
        };

        _messageLabel = new Label
        {
            Text = string.Empty,
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(220, 38, 38),
            Location = new Point(47, 255),
            Size = new Size(380, 32)
        };

        _submitButton = new Button
        {
            Text = "Sign In",
            Location = new Point(47, 295),
            Size = new Size(380, 40),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(79, 70, 229),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 10),
            Cursor = Cursors.Hand
        };
        _submitButton.FlatAppearance.BorderSize = 0;
        _submitButton.Click += SubmitAuthentication;

        _switchModeLink = new LinkLabel
        {
            Text = "New user? Create an account",
            Font = new Font("Segoe UI", 9.5f),
            LinkColor = Color.FromArgb(79, 70, 229),
            Location = new Point(47, 348),
            AutoSize = true
        };
        _switchModeLink.LinkClicked += (sender, args) => ToggleMode();

        AcceptButton = _submitButton;

        formPanel.Controls.AddRange(new Control[]
        {
            _titleLabel, _subtitleLabel,
            _fullNameLabel, _fullNameBox,
            _usernameLabel, _usernameBox,
            _passwordLabel, _passwordBox,
            _showPasswordBox, _messageLabel,
            _submitButton, _switchModeLink
        });

        Controls.Add(formPanel);
        Controls.Add(leftPanel);
    }

    private void ToggleMode()
    {
        _registerMode = !_registerMode;
        _messageLabel.Text = string.Empty;

        int offset = _registerMode ? 56 : 0;
        _fullNameLabel.Visible = _registerMode;
        _fullNameBox.Visible = _registerMode;

        Text = _registerMode ? "HabitTracker — Create Account" : "HabitTracker — Sign In";
        _titleLabel.Text = _registerMode ? "Create Account" : "Sign In";
        _subtitleLabel.Text = _registerMode
            ? "Register a new account to save your habits."
            : "Enter your account credentials to continue.";

        _usernameLabel.Location = new Point(47, 110 + offset);
        _usernameBox.Location = new Point(47, 130 + offset);
        _passwordLabel.Location = new Point(47, 174 + offset);
        _passwordBox.Location = new Point(47, 194 + offset);
        _showPasswordBox.Location = new Point(47, 228 + offset);
        _messageLabel.Location = new Point(47, 255 + offset);
        _submitButton.Location = new Point(47, 295 + offset);
        _submitButton.Text = _registerMode ? "Create Account" : "Sign In";
        _switchModeLink.Location = new Point(47, 348 + offset);
        _switchModeLink.Text = _registerMode
            ? "Already have an account? Sign in"
            : "New user? Create an account";
    }

    private void SubmitAuthentication(object? sender, EventArgs args)
    {
        _messageLabel.Text = string.Empty;

        try
        {
            if (_registerMode)
            {
                CurrentSession = _authService.Register(
                    _fullNameBox.Text,
                    _usernameBox.Text,
                    _passwordBox.Text
                );
            }
            else
            {
                AuthenticatedSession? session = _authService.Login(_usernameBox.Text, _passwordBox.Text);
                if (session == null)
                {
                    _messageLabel.Text = "Invalid username or password.";
                    return;
                }

                CurrentSession = session;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _messageLabel.Text = ex.Message;
        }
    }
}