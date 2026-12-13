using ClinicManagementSystem.Classes;

namespace ClinicManagementSystem.Forms
{
    internal sealed class LoginForm : Form
    {
        private readonly UserAccountStore _accountStore = new();
        private readonly TextBox _username = new();
        private readonly TextBox _password = new();
        private readonly TextBox _confirmPassword = new();
        private readonly Label _title = new();
        private readonly Label _confirmLabel = new();
        private readonly Button _submit = new();

        public LoginForm()
        {
            Text = "Clinic Management System - Sign in";
            ClientSize = new Size(440, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            FormStyles.ConfigureForm(this);

            _title.Text = _accountStore.HasAccounts ? "Welcome back" : "Set up your clinic account";
            _title.Location = new Point(32, 24);
            _title.Size = new Size(370, 45);
            FormStyles.StyleTitle(_title);
            Controls.Add(_title);

            AddField("Username", _username, 90);
            AddField("Password", _password, 155);
            _password.UseSystemPasswordChar = true;
            _confirmLabel.Text = "Confirm password";
            _confirmLabel.Location = new Point(36, 222);
            _confirmLabel.Size = new Size(150, 25);
            FormStyles.StyleLabel(_confirmLabel);
            _confirmPassword.Location = new Point(190, 218);
            _confirmPassword.Size = new Size(215, 32);
            _confirmPassword.UseSystemPasswordChar = true;
            FormStyles.StyleInput(_confirmPassword);
            Controls.Add(_confirmLabel);
            Controls.Add(_confirmPassword);

            _submit.Text = _accountStore.HasAccounts ? "Sign in" : "Create admin account";
            _submit.Location = new Point(190, 292);
            _submit.Size = new Size(215, 42);
            FormStyles.StyleButton(_submit, primary: true);
            _submit.Click += Submit_Click;
            Controls.Add(_submit);
            AcceptButton = _submit;
            _confirmLabel.Visible = !_accountStore.HasAccounts;
            _confirmPassword.Visible = !_accountStore.HasAccounts;
        }

        private void AddField(string caption, TextBox textBox, int top)
        {
            var label = new Label { Text = caption, Location = new Point(36, top + 4), Size = new Size(150, 25) };
            textBox.Location = new Point(190, top);
            textBox.Size = new Size(215, 32);
            FormStyles.StyleLabel(label);
            FormStyles.StyleInput(textBox);
            Controls.Add(label);
            Controls.Add(textBox);
        }

        private void Submit_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_accountStore.HasAccounts)
                {
                    UserAccount? account = _accountStore.Authenticate(_username.Text, _password.Text);
                    if (account is null)
                    {
                        MessageBox.Show("The username or password is incorrect.", "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    AuthenticationSession.CurrentUser = account;
                }
                else
                {
                    if (_password.Text != _confirmPassword.Text)
                    {
                        MessageBox.Show("The passwords do not match.", "Account setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _accountStore.CreateAccount(_username.Text, _password.Text, "Admin");
                    AuthenticationSession.CurrentUser = new UserAccount(_username.Text.Trim(), "Admin");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or FormatException)
            {
                MessageBox.Show(exception.Message, "Account error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal static class AuthenticationSession
    {
        public static UserAccount? CurrentUser { get; set; }
    }
}
