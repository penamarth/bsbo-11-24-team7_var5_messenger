namespace Messenger.Gui.Forms;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Messenger.Channels;
using Messenger.Groups;
using Messenger.Gui.Dialogs;
using Messenger.Messages;
using Messenger.Users;

public class MainForm : Form
{
    private readonly MessengerContext context;
    private readonly User currentUser;

    // ---- Личные чаты ----
    private readonly ListBox othersList = new() { Dock = DockStyle.Fill };
    private readonly ListBox messagesList = new() { Dock = DockStyle.Fill };
    private readonly TextBox messageInput = new() { Dock = DockStyle.Fill };
    private readonly Button sendButton = new() { Text = "Отправить", Dock = DockStyle.Fill };
    private readonly Button cancelButton = new() { Text = "Отменить", Dock = DockStyle.Fill, Enabled = false };
    private List<User> otherUsers = new();
    private List<PersonalMessage> currentConversation = new();
    private User? selectedOther;

    // ---- Группы ----
    private readonly ListBox groupsList = new() { Dock = DockStyle.Fill };
    private readonly Label groupTitleLabel = new() { Dock = DockStyle.Top, Height = 26, Font = new Font(Control.DefaultFont, FontStyle.Bold) };
    private readonly ListBox groupMessagesList = new() { Dock = DockStyle.Fill };
    private readonly TextBox groupMessageInput = new() { Dock = DockStyle.Fill };
    private readonly Button groupSendButton = new() { Text = "Отправить", Dock = DockStyle.Fill };
    private readonly Button addMemberButton = new() { Text = "Добавить участника", AutoSize = true };
    private readonly Button removeMemberButton = new() { Text = "Удалить участника", AutoSize = true };
    private readonly Button leaveGroupButton = new() { Text = "Выйти из группы", AutoSize = true };
    private readonly Button createGroupButton = new() { Text = "Создать группу", Dock = DockStyle.Bottom, Height = 30 };
    private List<Group> myGroups = new();
    private Group? selectedGroup;

    // ---- Каналы ----
    private readonly ListBox channelsList = new() { Dock = DockStyle.Fill };
    private readonly Label channelTitleLabel = new() { Dock = DockStyle.Top, Height = 26, Font = new Font(Control.DefaultFont, FontStyle.Bold) };
    private readonly ListBox channelFeedList = new() { Dock = DockStyle.Fill };
    private readonly TextBox channelPostInput = new() { Dock = DockStyle.Fill };
    private readonly Button publishButton = new() { Text = "Опубликовать", Dock = DockStyle.Fill };
    private readonly Button subscribeButton = new() { Text = "Подписаться", AutoSize = true };
    private readonly Button unsubscribeButton = new() { Text = "Отписаться", AutoSize = true };
    private readonly Button createChannelButton = new() { Text = "Создать канал", Dock = DockStyle.Bottom, Height = 30 };
    private readonly TableLayoutPanel channelInputBar = new() { Dock = DockStyle.Bottom, Height = 36, ColumnCount = 2 };
    private List<Channel> allChannels = new();
    private Channel? selectedChannel;

    public MainForm(MessengerContext context, User currentUser)
    {
        this.context = context;
        this.currentUser = currentUser;

        Text = "Мессенджер NextGen";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(700, 450);

        Controls.Add(BuildBody());
        Controls.Add(BuildTopBar());

        WireEvents();

        RefreshPersonalUsers();
        RefreshGroupsList();
        RefreshChannelsList();
    }

    // ===================== Верхняя панель =====================

    private Control BuildTopBar()
    {
        Panel bar = new() { Dock = DockStyle.Top, Height = 40 };
        Label userLabel = new()
        {
            Text = $"Вы вошли как: {currentUser.login}",
            Left = 10,
            Top = 10,
            AutoSize = true,
            Font = new Font(Control.DefaultFont, FontStyle.Bold),
        };
        Button logoutButton = new() { Text = "Выйти из аккаунта", Width = 160, Height = 26, Top = 7 };
        logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        logoutButton.Left = ClientSize.Width - logoutButton.Width - 10;
        logoutButton.Click += (_, _) => Close();

        bar.Controls.Add(userLabel);
        bar.Controls.Add(logoutButton);
        return bar;
    }

    // ===================== Вкладки =====================

    private Control BuildBody()
    {
        TabControl tabs = new() { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildPersonalTab());
        tabs.TabPages.Add(BuildGroupsTab());
        tabs.TabPages.Add(BuildChannelsTab());
        return tabs;
    }

    // ----- Личные чаты -----

    private TabPage BuildPersonalTab()
    {
        TabPage tab = new("Личные чаты");
        SplitContainer split = new() { Dock = DockStyle.Fill, SplitterDistance = 220 };
        split.Panel1.Controls.Add(othersList);

        Panel detail = new() { Dock = DockStyle.Fill };
        TableLayoutPanel inputBar = new() { Dock = DockStyle.Bottom, Height = 36, ColumnCount = 3 };
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        inputBar.Controls.Add(messageInput, 0, 0);
        inputBar.Controls.Add(sendButton, 1, 0);
        inputBar.Controls.Add(cancelButton, 2, 0);

        // Важен порядок: в WinForms элемент с Dock.Fill должен быть добавлен
        // раньше элементов с Dock.Top/Bottom/Left/Right, иначе он займёт всю
        // площадь раньше них (стыковка идёт в обратном порядке добавления).
        detail.Controls.Add(messagesList);
        detail.Controls.Add(inputBar);

        split.Panel2.Controls.Add(detail);
        tab.Controls.Add(split);
        return tab;
    }

    // ----- Группы -----

    private TabPage BuildGroupsTab()
    {
        TabPage tab = new("Группы");
        SplitContainer split = new() { Dock = DockStyle.Fill, SplitterDistance = 220 };
        split.Panel1.Controls.Add(groupsList);
        split.Panel1.Controls.Add(createGroupButton);

        Panel detail = new() { Dock = DockStyle.Fill };

        TableLayoutPanel inputBar = new() { Dock = DockStyle.Bottom, Height = 36, ColumnCount = 2 };
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        inputBar.Controls.Add(groupMessageInput, 0, 0);
        inputBar.Controls.Add(groupSendButton, 1, 0);

        FlowLayoutPanel actions = new() { Dock = DockStyle.Top, Height = 32, FlowDirection = FlowDirection.LeftToRight };
        actions.Controls.Add(addMemberButton);
        actions.Controls.Add(removeMemberButton);
        actions.Controls.Add(leaveGroupButton);

        // Порядок важен (см. комментарий в BuildPersonalTab): Fill — первым,
        // затем остальные, причём последним — самый «внешний» (заголовок).
        detail.Controls.Add(groupMessagesList);
        detail.Controls.Add(inputBar);
        detail.Controls.Add(actions);
        detail.Controls.Add(groupTitleLabel);

        split.Panel2.Controls.Add(detail);
        tab.Controls.Add(split);
        return tab;
    }

    // ----- Каналы -----

    private TabPage BuildChannelsTab()
    {
        TabPage tab = new("Каналы");
        SplitContainer split = new() { Dock = DockStyle.Fill, SplitterDistance = 220 };
        split.Panel1.Controls.Add(channelsList);
        split.Panel1.Controls.Add(createChannelButton);

        Panel detail = new() { Dock = DockStyle.Fill };

        channelInputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        channelInputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        channelInputBar.Controls.Add(channelPostInput, 0, 0);
        channelInputBar.Controls.Add(publishButton, 1, 0);

        FlowLayoutPanel actions = new() { Dock = DockStyle.Top, Height = 32, FlowDirection = FlowDirection.LeftToRight };
        actions.Controls.Add(subscribeButton);
        actions.Controls.Add(unsubscribeButton);

        // Порядок важен (см. комментарий в BuildPersonalTab).
        detail.Controls.Add(channelFeedList);
        detail.Controls.Add(channelInputBar);
        detail.Controls.Add(actions);
        detail.Controls.Add(channelTitleLabel);

        split.Panel2.Controls.Add(detail);
        tab.Controls.Add(split);
        return tab;
    }

    // ===================== События =====================

    private void WireEvents()
    {
        othersList.SelectedIndexChanged += (_, _) =>
        {
            int idx = othersList.SelectedIndex;
            selectedOther = idx >= 0 && idx < otherUsers.Count ? otherUsers[idx] : null;
            RefreshPersonalChat();
        };
        messagesList.SelectedIndexChanged += (_, _) => UpdateCancelButtonState();
        sendButton.Click += (_, _) => SendPersonalMessage();
        cancelButton.Click += (_, _) => CancelSelectedMessage();

        groupsList.SelectedIndexChanged += (_, _) =>
        {
            int idx = groupsList.SelectedIndex;
            selectedGroup = idx >= 0 && idx < myGroups.Count ? myGroups[idx] : null;
            RefreshGroupView();
        };
        groupSendButton.Click += (_, _) => SendGroupMessage();
        createGroupButton.Click += (_, _) => CreateGroup();
        addMemberButton.Click += (_, _) => AddGroupMember();
        removeMemberButton.Click += (_, _) => RemoveGroupMember();
        leaveGroupButton.Click += (_, _) => LeaveGroup();

        channelsList.SelectedIndexChanged += (_, _) =>
        {
            int idx = channelsList.SelectedIndex;
            selectedChannel = idx >= 0 && idx < allChannels.Count ? allChannels[idx] : null;
            RefreshChannelView();
        };
        publishButton.Click += (_, _) => PublishChannelPost();
        createChannelButton.Click += (_, _) => CreateChannel();
        subscribeButton.Click += (_, _) => SubscribeToChannel();
        unsubscribeButton.Click += (_, _) => UnsubscribeFromChannel();
    }

    // ===================== Личные чаты: логика =====================

    private void RefreshPersonalUsers()
    {
        otherUsers = context.Users.all().Where(u => u.id != currentUser.id).ToList();
        othersList.Items.Clear();
        foreach (User u in otherUsers)
        {
            othersList.Items.Add(u.login);
        }
    }

    private void RefreshPersonalChat()
    {
        messagesList.Items.Clear();
        currentConversation = new List<PersonalMessage>();
        cancelButton.Enabled = false;

        if (selectedOther == null)
        {
            return;
        }

        List<PersonalMessage> history = context.Messages.personalHistory(currentUser, selectedOther);

        // Открыли чат — доставленные сообщения от собеседника считаем прочитанными (ПРАВ-решение 1).
        foreach (PersonalMessage m in history.Where(m => m.receiver.id == currentUser.id && m.status == MessageStatus.Delivered))
        {
            context.Messages.markRead(m.id, currentUser);
        }

        foreach (PersonalMessage m in history)
        {
            currentConversation.Add(m);
            messagesList.Items.Add(FormatPersonalMessage(m));
        }
    }

    private string FormatPersonalMessage(PersonalMessage m)
    {
        string from = m.sender.id == currentUser.id ? "Вы" : selectedOther!.login;
        if (m.status == MessageStatus.Cancelled)
        {
            return $"[{m.id}] {from}: (сообщение отменено)";
        }

        string statusText = m.status switch
        {
            MessageStatus.Sent => "отправлено",
            MessageStatus.Delivered => "доставлено",
            MessageStatus.Read => "прочитано",
            _ => "?",
        };
        return $"[{m.id}] {from}: «{m.text}» ({statusText})";
    }

    private void UpdateCancelButtonState()
    {
        int idx = messagesList.SelectedIndex;
        if (idx < 0 || idx >= currentConversation.Count)
        {
            cancelButton.Enabled = false;
            return;
        }

        PersonalMessage m = currentConversation[idx];
        cancelButton.Enabled = m.isSentBy(currentUser) && m.canBeCancelled();
    }

    private void SendPersonalMessage()
    {
        if (selectedOther == null)
        {
            MessageBox.Show(this, "Сначала выберите собеседника слева.", "Личные чаты");
            return;
        }

        string text = messageInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        context.Messages.sendPersonalMessage(currentUser, selectedOther, text, context.Tick());
        messageInput.Clear();
        RefreshPersonalChat();
    }

    private void CancelSelectedMessage()
    {
        int idx = messagesList.SelectedIndex;
        if (idx < 0 || idx >= currentConversation.Count)
        {
            return;
        }

        PersonalMessage m = currentConversation[idx];
        try
        {
            context.Messages.cancelMessage(m.id, currentUser);
            RefreshPersonalChat();
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    // ===================== Группы: логика =====================

    private void RefreshGroupsList(int? preserveGroupId = null)
    {
        int? idToPreserve = preserveGroupId ?? selectedGroup?.id;
        myGroups = context.Groups.forMember(currentUser).ToList();

        groupsList.Items.Clear();
        foreach (Group g in myGroups)
        {
            string role = g.admin.id == currentUser.id ? ", вы администратор" : "";
            groupsList.Items.Add($"{g.name} ({g.getMembers().Count} участников{role})");
        }

        int newIndex = idToPreserve.HasValue ? myGroups.FindIndex(g => g.id == idToPreserve.Value) : -1;
        selectedGroup = newIndex >= 0 ? myGroups[newIndex] : null;
        groupsList.SelectedIndex = newIndex;

        RefreshGroupView();
    }

    private void RefreshGroupView()
    {
        groupMessagesList.Items.Clear();

        if (selectedGroup == null)
        {
            groupTitleLabel.Text = "Выберите группу слева";
            addMemberButton.Visible = false;
            removeMemberButton.Visible = false;
            leaveGroupButton.Visible = false;
            groupMessageInput.Enabled = false;
            groupSendButton.Enabled = false;
            return;
        }

        bool isAdmin = selectedGroup.admin.id == currentUser.id;
        groupTitleLabel.Text = $"Группа «{selectedGroup.name}»" + (isAdmin ? " (вы администратор)" : "");
        addMemberButton.Visible = isAdmin;
        removeMemberButton.Visible = isAdmin;
        leaveGroupButton.Visible = !isAdmin;
        groupMessageInput.Enabled = true;
        groupSendButton.Enabled = true;

        foreach (GroupMessage m in selectedGroup.historyFor(currentUser))
        {
            groupMessagesList.Items.Add($"{m.sender.login}: «{m.text}»");
        }
    }

    private void SendGroupMessage()
    {
        if (selectedGroup == null) return;
        string text = groupMessageInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        try
        {
            GroupMessage gm = selectedGroup.sendMessage(currentUser, text, context.Messages.nextId(), context.Tick());
            context.Messages.add(gm);
            groupMessageInput.Clear();
            RefreshGroupView();
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    private void CreateGroup()
    {
        string? name = Prompts.PromptText(this, "Новая группа", "Название группы:");
        if (name == null) return;

        Group group = context.Groups.create(name, currentUser, context.Tick());
        RefreshGroupsList(group.id);
    }

    private void AddGroupMember()
    {
        if (selectedGroup == null) return;
        List<User> candidates = context.Users.all().Where(u => !selectedGroup.isMember(u)).ToList();
        if (candidates.Count == 0)
        {
            MessageBox.Show(this, "Добавлять некого — все пользователи уже в группе.", "Группы");
            return;
        }

        int idx = Prompts.PickOne(this, "Добавить участника", "Кого добавить:", candidates.Select(u => u.login).ToList());
        if (idx < 0) return;

        try
        {
            selectedGroup.addMember(currentUser, candidates[idx], context.Tick());
            RefreshGroupsList(selectedGroup.id);
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    private void RemoveGroupMember()
    {
        if (selectedGroup == null) return;
        List<User> removable = selectedGroup.getMembers().Where(u => u.id != selectedGroup.admin.id).ToList();
        if (removable.Count == 0)
        {
            MessageBox.Show(this, "Удалять некого.", "Группы");
            return;
        }

        int idx = Prompts.PickOne(this, "Удалить участника", "Кого удалить:", removable.Select(u => u.login).ToList());
        if (idx < 0) return;

        try
        {
            selectedGroup.removeMember(currentUser, removable[idx]);
            RefreshGroupsList(selectedGroup.id);
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    private void LeaveGroup()
    {
        if (selectedGroup == null) return;
        try
        {
            selectedGroup.removeMember(currentUser, currentUser);
            MessageBox.Show(this, "Вы вышли из группы.", "Группы");
            RefreshGroupsList(null);
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    // ===================== Каналы: логика =====================

    private void RefreshChannelsList(int? preserveChannelId = null)
    {
        int? idToPreserve = preserveChannelId ?? selectedChannel?.id;
        allChannels = context.Channels.all();

        channelsList.Items.Clear();
        foreach (Channel c in allChannels)
        {
            string subscribed = c.isSubscriber(currentUser) ? ", вы подписаны" : "";
            string admin = c.isAdmin(currentUser) ? ", вы администратор" : "";
            channelsList.Items.Add($"{c.name} ({c.subscriberCount()} подписчиков{subscribed}{admin})");
        }

        int newIndex = idToPreserve.HasValue ? allChannels.FindIndex(c => c.id == idToPreserve.Value) : -1;
        selectedChannel = newIndex >= 0 ? allChannels[newIndex] : null;
        channelsList.SelectedIndex = newIndex;

        RefreshChannelView();
    }

    private void RefreshChannelView()
    {
        channelFeedList.Items.Clear();

        if (selectedChannel == null)
        {
            channelTitleLabel.Text = "Выберите канал слева";
            channelInputBar.Visible = false;
            subscribeButton.Visible = false;
            unsubscribeButton.Visible = false;
            return;
        }

        bool isAdmin = selectedChannel.isAdmin(currentUser);
        bool isSubscriber = selectedChannel.isSubscriber(currentUser);

        channelTitleLabel.Text = $"Канал «{selectedChannel.name}»" + (isAdmin ? " (вы администратор)" : "");

        // Список подписчиков нигде не раскрывается (ПРАВ-решение 3) — наружу
        // показывается только общий счётчик subscriberCount() в списке слева.
        channelInputBar.Visible = isAdmin;
        subscribeButton.Visible = !isAdmin && !isSubscriber;
        unsubscribeButton.Visible = !isAdmin && isSubscriber;

        foreach (ChannelPost post in selectedChannel.getFeed())
        {
            channelFeedList.Items.Add($"{post.sender.login}: «{post.text}»");
        }
    }

    private void PublishChannelPost()
    {
        if (selectedChannel == null) return;
        string text = channelPostInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        try
        {
            ChannelPost cp = selectedChannel.publish(currentUser, text, context.Messages.nextId(), context.Tick());
            context.Messages.add(cp);
            channelPostInput.Clear();
            RefreshChannelView();
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    private void CreateChannel()
    {
        string? name = Prompts.PromptText(this, "Новый канал", "Название канала:");
        if (name == null) return;

        Channel channel = context.Channels.create(name, currentUser);
        RefreshChannelsList(channel.id);
    }

    private void SubscribeToChannel()
    {
        if (selectedChannel == null) return;
        try
        {
            selectedChannel.subscribe(currentUser);
            RefreshChannelsList(selectedChannel.id);
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    private void UnsubscribeFromChannel()
    {
        if (selectedChannel == null) return;
        try
        {
            selectedChannel.unsubscribe(currentUser);
            RefreshChannelsList(selectedChannel.id);
        }
        catch (InvalidOperationException ex)
        {
            ShowRuleError(ex);
        }
    }

    // ===================== Общее =====================

    private void ShowRuleError(Exception ex)
    {
        MessageBox.Show(this, ex.Message, "Нельзя выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
