using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DIExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Setup DI container
            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Register dependencies here
                    services.AddTransient<IMessageService, EmailService>(); // You can swap to SmsService anytime
                    services.AddTransient<NotificationService>();
                })
                .Build();

            // Resolve NotificationService using DI
            var notificationService = host.Services.GetRequiredService<NotificationService>();

            // Use it
            notificationService.Notify("Welcome to Dependency Injection demo!");

            // Switch to SMS implementation
            Console.WriteLine("\nSwitching to SMS service...\n");

            // Manual example of swapping implementation
            IMessageService sms = new SmsService();
            var smsNotification = new NotificationService(sms);
            smsNotification.Notify("This is an SMS message!");

            // Swapping to simulated WhatsApp implementation
            Console.WriteLine("\nSwitching to WhatsApp service...\n");
            IMessageService whatsapp = new WhatsappService();
            var whatsappNotification = new NotificationService(whatsapp);
            whatsappNotification.Notify("This is a WhatsApp message!");
        }
    }
}
