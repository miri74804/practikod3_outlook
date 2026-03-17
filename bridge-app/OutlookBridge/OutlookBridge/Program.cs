using System;
using System.Threading.Tasks;

namespace OutlookBridge
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Outlook Bridge App Started");
            Console.WriteLine("Listening on http://localhost:5000");
            Console.WriteLine("Keep this window open while using the web app\n");

            var server = new ApiServer();
            await server.Start();
        }
    }
}