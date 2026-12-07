namespace Messenger.Gui.Dialogs;

using System.Collections.Generic;
using System.Windows.Forms;

/// <summary>
/// Пара простых модальных диалогов, которых нет «из коробки» в WinForms:
/// ввод одной строки и выбор одного варианта из списка. Используются для
/// создания групп/каналов и для выбора участника при добавлении/удалении.
/// </summary>
internal static class Prompts
{
    public static string? PromptText(IWin32Window owner, string title, string label)
    {
        using Form form = new()
        {
            Text = title,
            Width = 380,
            Height = 170,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
        };

        Label lbl = new() { Left = 15, Top = 15, Width = 335, Text = label };
        TextBox box = new() { Left = 15, Top = 45, Width = 335 };
        Button ok = new() { Text = "ОК", Left = 185, Top = 85, Width = 80, DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Отмена", Left = 270, Top = 85, Width = 80, DialogResult = DialogResult.Cancel };

        form.Controls.Add(lbl);
        form.Controls.Add(box);
        form.Controls.Add(ok);
        form.Controls.Add(cancel);
        form.AcceptButton = ok;
        form.CancelButton = cancel;

        return form.ShowDialog(owner) == DialogResult.OK && !string.IsNullOrWhiteSpace(box.Text)
            ? box.Text.Trim()
            : null;
    }

    /// <summary>Возвращает индекс выбранного варианта, либо -1 при отмене/пустом списке.</summary>
    public static int PickOne(IWin32Window owner, string title, string label, List<string> options)
    {
        if (options.Count == 0) return -1;

        using Form form = new()
        {
            Text = title,
            Width = 380,
            Height = 330,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
        };

        Label lbl = new() { Left = 15, Top = 15, Width = 335, Text = label };
        ListBox list = new() { Left = 15, Top = 45, Width = 335, Height = 190 };
        list.Items.AddRange(options.ToArray());
        list.SelectedIndex = 0;
        Button ok = new() { Text = "ОК", Left = 185, Top = 245, Width = 80, DialogResult = DialogResult.OK };
        Button cancel = new() { Text = "Отмена", Left = 270, Top = 245, Width = 80, DialogResult = DialogResult.Cancel };

        form.Controls.Add(lbl);
        form.Controls.Add(list);
        form.Controls.Add(ok);
        form.Controls.Add(cancel);
        form.AcceptButton = ok;
        form.CancelButton = cancel;

        return form.ShowDialog(owner) == DialogResult.OK ? list.SelectedIndex : -1;
    }
}
