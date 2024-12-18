using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using wcf_chat;
using System.Reflection;
using System.Net.NetworkInformation;
using System.Threading;
namespace ChatHost
{
    public class Program
    {
        private static SemaphoreSlim semaphore = new SemaphoreSlim(1);
        static void Main(string[] args)
        {
            
            ServiceHost host = null;
            try
            {
                using (host = new ServiceHost(typeof(wcf_chat.ServiceChat)))
                {
                    
                    host.Open();
                    Timer timer = new Timer(Tick, host, 480000, 480000);
                    Console.WriteLine("Host is open!!!");
                    Console.ReadKey();
                    timer.Dispose();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                if (host != null)
                {
                    if (host.State == CommunicationState.Opened)
                    {
                        host.Close();
                        Console.WriteLine("Host is closed succesfully!!!\nPress any key ...");
                        Console.ReadKey();
                    }
                    else
                    {
                        host.Abort();
                        Console.WriteLine("Host aborted due to error!!!\nPress any key ...");
                        Console.ReadKey();
                    }
                }
            }
        }

        private static void Tick(object state)
        {
            ServiceHost host = state as ServiceHost;
            IServerKeepAlive service = new ConnectionService();
            Task.Run(async () =>
            {
                
                    await semaphore.WaitAsync();
                    service.KeepConnectionAlive(host);
                    semaphore.Release();
                
                
            });
        }
    }
    public class ConnectionService : IServerKeepAlive
    {
        public void KeepConnectionAlive(ServiceHost host)
        {
            if (host.State == CommunicationState.Closing)
            {
                try
                {
                    host.Abort();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"There happened some problem with Abort, problem caput {ex.Message}");
                }
                try
                {
                    host = new ServiceHost(typeof(wcf_chat.ServiceChat));
                    host.Open();
                    Console.WriteLine("Service restarted successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"There happened some problem with Restart Host, problem caput {ex.Message}");
                }
            }
           
        }
    }
}
