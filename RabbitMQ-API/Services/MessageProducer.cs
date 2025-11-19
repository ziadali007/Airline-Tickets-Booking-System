using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace RabbitMQ.Services
{
    public class MessageProducer : IMessageProducer
    {
        public void SendMessage<T>(T message)
        {
            var Factory=new ConnectionFactory() {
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

            var jsonString= JsonSerializer.Serialize(message);
            var body= Encoding.UTF8.GetBytes(jsonString);

            channel.BasicPublish(exchange: "",
                                 routingKey: "Booking",
                                 body: body);
 
        }
    }
}
