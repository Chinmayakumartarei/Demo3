using constructor_check;
using System;
namespace chinu
{
    public class Program 
    {
        public interface Nokia
        {
            void Call();
            void Sms();
           
        }
        public interface NewNokia
        {
            void Bluetooth();
            void Wifi(string ssid, string password);
        }
        public class Nokia3200 : Nokia
        {
            public void Call()
            {
                Console.WriteLine("now nokia3200 is called");
            }
            public void Sms()
            {
                Console.WriteLine("now nokia3200 is messaged");
            }
        }
        
        public class Nokia3201 : Nokia3200,NewNokia
        {
            public void Wifi(string ssid, string password)
            {
                Console.WriteLine($"{ssid} {password}");
            }
            public void Bluetooth()
            {
                Console.WriteLine("nokia3201 is have bluetooth feature..");
            }
        }

        public class Nokia3100:Nokia,NewNokia
        {
            public void Call()
            {
                Console.WriteLine("now nokia3100 is called");
            }
            public void Sms()
            {
                Console.WriteLine("now nokia3100 is mesages");
            }
            public void Wifi(string ssid, string password)
            {
                Console.WriteLine($"ssid = {ssid}:password = {password}");
            }
            public void Bluetooth()
            {
                Console.WriteLine("now Nokia3100 have blooth connection ");
            }
           
        }
        public class demo
        {
            public static void Main(string[] args)
            {
               NormalClass n = new NormalClass(5);
                Console.WriteLine(n.add(12, 34));
                Console.WriteLine(n.Diff(10, 10));
                
            }
        }
    }
}