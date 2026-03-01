using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace MovieBookingSystem
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public Ticket(int ticketId, string movieName, decimal price)
        {
            TicketId = ticketId;
            MovieName = movieName;
            Price = price;
        }

        // Overridable Print
        public virtual void PrintTicket()
        {
            Console.WriteLine("----- Standard Ticket Info -----");
            Console.WriteLine($"Ticket ID: {TicketId}");
            Console.WriteLine($"Movie Name: {MovieName}");
            Console.WriteLine($"Price: {Price:C}");
        }

        // Overload 1
        public decimal SetPrice(decimal price)
        {
            Price = price;
            return Price;
        }

        // Overload 2
        public decimal SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
            return Price;
        }
    }
}
