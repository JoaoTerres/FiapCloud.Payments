using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace FiapCloud.Payments.Infra.Messaging;

public class RabbitMqPublisher : IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqPublisher(string connectionString)
    {
        var factory = new ConnectionFactory() { Uri = new Uri(connectionString) };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(
            exchange: "fcg.exchange",
            type: "topic",
            durable: true
        );
    }

    public void Publish(string routingKey, object message)
    {
        var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message));

        _channel.BasicPublish(
            exchange: "fcg.exchange",
            routingKey: routingKey,
            basicProperties: null,
            body: body
        );
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
