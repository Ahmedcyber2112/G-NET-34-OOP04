
using System;

namespace MovieBookingSystem
{
    class Program
    {
        // Static Method
        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("Processing Ticket...");
            t.PrintTicket();
        }

        static void Main(string[] args)
        {
            // Create Objects
            StandardTicket standard = new StandardTicket(1, "Avengers", 100, "A12");
            VIPTicket vip = new VIPTicket(2, "Batman", 200, true, 50);
            IMAXTicket imax = new IMAXTicket(3, "Avatar 2", 150, true);

            // Test Overloading
            standard.SetPrice(120);
            vip.SetPrice(200, 1.2m);   // 200 * 1.2

            // Polymorphism Array
            Ticket[] tickets = new Ticket[3];
            tickets[0] = standard;
            tickets[1] = vip;
            tickets[2] = imax;

            // Loop through tickets
            Console.WriteLine("=== All Tickets ===");
            foreach (var ticket in tickets)
            {
                ticket.PrintTicket();   // Dynamic Binding
            }

            // Test ProcessTicket
            Console.WriteLine("\n=== Testing ProcessTicket ===");
            ProcessTicket(vip);

            Console.ReadLine();
        }
    }
}