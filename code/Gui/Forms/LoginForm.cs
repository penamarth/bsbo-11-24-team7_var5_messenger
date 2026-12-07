namespace Messenger.Gui.Forms;

using System;
using System.Drawing;
using System.Windows.Forms;
using Messenger.Users;

public class LoginForm : Form
{
    private readonly MessengerContext context;
    private readonly TextBox loginBox;
    private readonly TextBox passwordBox;
    private readonly Label errorLabel;

    public LoginForm(MessengerContext context)
    {
        this.context = context;

        Text = "Мессенджер NextGen — вход";
        ClientSize = new Size(380, 210);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        Label hintLabel = new()
        {
            Left = 20,
            Top = 12,
            Width = 340,
            Height = 32,
            Text = "Демо-пользователи: anna/anna123, boris/boris123,\nvera/vera123, oleg/oleg123",
            ForeColor = Color.Gray,
        };
        Label loginLabel = new() { Left = 20, Top = 58, Width = 100, Text = "Логин:" };
        loginBox = new TextBox { Left = 130, Top = 55, Width = 220 };
        Label passwordLabel = new() { Left = 20, Top = 92, Width = 100, Text = "Пароль:" };
        passwordBox = new TextBox { Left = 130, Top = 89, Width = 220, UseSystemPasswordChar = true };

        Button loginButton = new() { Left = 130, Top = 126, Width = 220, Height = 30, Text = "Войти" };
        loginButton.Click += (_, _) => TryLogin();

        errorLabel = new Label
        {
            Left = 20,
            Top = 166,
            Width = 340,
            Height = 36,
            ForeColor = Color.Firebrick,
            Text = string.Empty,
        };

        AcceptButton = loginButton;

        Controls.Add(hintLabel);
        Controls.Add(loginLabel);
        Controls.Add(loginBox);
        Controls.Add(passwordLabel);
        Controls.Add(passwordBox);
        Controls.Add(loginButton);
        Controls.Add(errorLabel);

        Shown += (_, _) => loginBox.Focus();
    }

    private void TryLogin()
    {
        errorLabel.Text = string.Empty;
        string login = loginBox.Text.Trim();
        string password = passwordBox.Text;

        User? user = context.Users.findByLogin(login);
        if (user == null || !user.checkPassword(password))
        {
            errorLabel.Text = "Неверный логин или пароль.";
            return;
        }

        if (!user.isActive())
        {
            errorLabel.Text = "Этот пользователь заблокирован (ПРАВ2) и не может войти.";
            return;
        }

        int deliveredCount = context.Messages.deliverPendingFor(user).Count;

        passwordBox.Clear();

        MainForm main = new(context, user);
        main.FormClosed += (_, _) =>
        {
            loginBox.Clear();
            Show();
            loginBox.Focus();
        };

        Hide();
        main.Show();

        if (deliveredCount > 0)
        {
            MessageBox.Show(
                main,
                $"Пока вас не было, пришло личных сообщений: {deliveredCount}.",
                "Добро пожаловать",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
