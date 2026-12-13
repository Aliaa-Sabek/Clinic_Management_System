using ClinicManagementSystem.Classes;

namespace ClinicManagementSystem.Forms
{
    internal sealed class ManageUsersForm : Form
    {
        private readonly UserAccountStore _accountStore = new();
        private readonly ListBox _users = new();
        private readonly TextBox _username = new();
        private readonly TextBox _password = new();
        private readonly ComboBox _role = new();

        public ManageUsersForm()
        {
            Text = "User accounts";
            ClientSize = new Size(640, 430);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            FormStyles.ConfigureForm(this);

            var title = new Label { Text = "User accounts", Location = new Point(28, 22), Size = new Size(420, 42) };
            FormStyles.StyleTitle(title);
            Controls.Add(title);

            var listLabel = new Label { Text = "Existing accounts", Location = new Point(32, 90), Size = new Size(230, 25) };
            FormStyles.StyleLabel(listLabel);
            _users.Location = new Point(32, 120);
            _users.Size = new Size(250, 250);
            FormStyles.StyleInput(_users);
            Controls.Add(listLabel);
            Controls.Add(_users);

            AddField("Username", _username, 115);
            AddField("Temporary password", _password, 175);
            _password.UseSystemPasswordChar = true;
            var roleLabel = new Label { Text = "Role", Location = new Point(320, 237), Size = new Size(135, 25) };
            FormStyles.StyleLabel(roleLabel);
            _role.Location = new Point(455, 232);
            _role.Size = new Size(150, 32);
            _role.DropDownStyle = ComboBoxStyle.DropDownList;
            _role.Items.AddRange(new object[] { "Receptionist", "Admin" });
            _role.SelectedIndex = 0;
            FormStyles.StyleInput(_role);
            Controls.Add(roleLabel);
            Controls.Add(_role);

            var create = new Button { Text = "Create account", Location = new Point(455, 290), Size = new Size(150, 42) };
            FormStyles.StyleButton(create, primary: true);
            create.Click += Create_Click;
            Controls.Add(create);
            LoadAccounts();
        }

        private void AddField(string caption, TextBox field, int y)
        {
            var label = new Label { Text = caption, Location = new Point(320, y + 4), Size = new Size(135, 25) };
            field.Location = new Point(455, y);
            field.Size = new Size(150, 32);
            FormStyles.StyleLabel(label);
            FormStyles.StyleInput(field);
            Controls.Add(label);
            Controls.Add(field);
        }

        private void Create_Click(object? sender, EventArgs e)
        {
            try
            {
                _accountStore.CreateAccount(_username.Text, _password.Text, _role.Text);
                _username.Clear();
                _password.Clear();
                LoadAccounts();
                MessageBox.Show("Account created. Share the password securely with its owner.", "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or FormatException)
            {
                MessageBox.Show(exception.Message, "Account error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadAccounts()
        {
            _users.Items.Clear();
            foreach (UserAccount account in _accountStore.GetAccounts())
            {
                _users.Items.Add($"{account.Username}  —  {account.Role}");
            }
        }
    }
}
