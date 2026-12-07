using Messenger.Application;

namespace Messenger;

class Program
{
    static void Main(string[] args)
    {
        MessengerApp app = new();
        app.run();
    }
}
