# Системные операции прецедента «Личный чат»

## `MessageRepository.SendPersonalMessage(sender: User, receiver: User, text: String): PersonalMessage`

Проверяет через `sender.IsActive()` и `receiver.IsActive()`, что оба пользователя не аннулированы. Если получатель не найден в `UserRepository`, операция отклоняется с ошибкой «получатель не найден». Создаёт `new PersonalMessage(sender, receiver, text)` со статусом `Sent`, сохраняет его через `Add(message)`. Если получатель сейчас онлайн (определяется на уровне сессии, вне этого прецедента), сразу вызывает `message.MarkDelivered()`.

## `PersonalMessage.MarkDelivered(): void`

Переводит статус сообщения из `Sent` в `Delivered`. Вызывается либо сразу при отправке (получатель уже на связи), либо позже, когда получатель подключается к системе и забирает отложенные сообщения.

## `MessageRepository.CancelMessage(messageId: MessageId, requester: User): void`

Находит сообщение через `FindById(messageId)`. Проверяет `message.IsSentBy(requester)` — отменить может только отправитель. Проверяет, что статус сообщения ещё `Sent` (не `Delivered`) — иначе отклоняет запрос с сообщением «сообщение уже доставлено». Переводит сообщение в статус `Cancelled`.
