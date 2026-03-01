
using System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBookingSystem
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }

        public VIPTicket(int id, string movie, decimal price, bool lounge, decimal fee)
            : base(id, movie, price)
        {
            LoungeAccess = lounge;
            ServiceFee = fee;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge Access: {LoungeAccess}");
            Console.WriteLine($"Service Fee: {ServiceFee:C}");
            Console.WriteLine($"Total Price: {(Price + ServiceFee):C}");
        }
    }
}
