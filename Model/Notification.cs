namespace WebAPI_DI.Model
{
    public class Notification
    {
        private readonly IMessageService _messageService;

        // Constructor Injection
        public Notification(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void Alert(string message)
        {
            _messageService.SendMessage(message);
        }
    }
}
