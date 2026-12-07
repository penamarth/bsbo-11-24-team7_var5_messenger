namespace Messenger.Observers;

using Messenger.Messages;

/// <summary>
/// Паттерн «Наблюдатель»: любой получатель уведомлений о новых сообщениях
/// реализует этот интерфейс. В проекте его реализует только User, но
/// интерфейс выделен отдельно, чтобы субъекты (Group/Channel/MessageRepository)
/// не зависели от конкретного класса User.
/// </summary>
public interface Observer
{
    void notify(Message message);
}
