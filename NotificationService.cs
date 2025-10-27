namespace DIExample
{
    public class NotificationService
    {
        private readonly IMessageService _messageService;

        // Constructor Injection
        public NotificationService(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void Notify(string message)
        {
            _messageService.SendMessage(message);
        }
    }
}
