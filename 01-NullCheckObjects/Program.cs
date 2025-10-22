Channel? channel = null;

channel?.Subscribers = 1000; // No exception is thrown, operation is safely ignored
channel?.Members = 50;      // No exception is thrown, operation is safely ignored

class Channel
{
    public int Subscribers { get; set; }
    public int Members { get; set; }
}
