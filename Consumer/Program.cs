using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
namespace Consumer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Welcome To Ticketing Service!");

            var Factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                VirtualHost = "/",

            };

            var connection = Factory.CreateConnection();

            using var channel = connection.CreateModel();


            channel.QueueDeclare(queue: "Booking",
                                 durable: true,
                                 exclusive: false);

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"New Ticket Processing Is Initiated For {message}");
            };

            channel.BasicConsume(queue: "Booking",
                                 autoAck: true,
                                 consumer: consumer);

            Console.ReadKey();
        }
    }
}
