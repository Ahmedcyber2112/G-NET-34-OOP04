
using System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBookingSystem
{
    public class IMAXTicket : Ticket
    {
        public bool Has3DGlasses { get; set; }

        public IMAXTicket(int id, string movie, decimal price, bool glasses)
            : base(id, movie, price)
        {
            Has3DGlasses = glasses;
        }

        public override void PrintTicket()
        {
            Console.WriteLine("----- IMAX Ticket Info -----");
            Console.WriteLine($"Ticket ID: {TicketId}");
            Console.WriteLine($"Movie Name: {MovieName}");
            Console.WriteLine($"Price: {Price:C}");
            Console.WriteLine($"3D Glasses Included: {Has3DGlasses}");
            Console.WriteLine("-------------------------------");
        }
    }
}
