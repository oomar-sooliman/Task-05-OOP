namespace C__OOP_Assignment05
{
    #region therotical

    #region Q1
    //An interface in C# is a contract that defines methods/properties a class must implement without writing the actual code.

    //Why use it?
    //Because we depend on abstraction instead of a specific class.

    //Benefits:
    //- Loose coupling
    //- Supports polymorphism
    //- Easier testing / mocking

    #endregion

    #region Q2

    //a) The problem is both interfaces have the same method name Greet(), and currently one public method handles both, so both interfaces use the same implementation.

    //b) Fix by using explicit interface implementation :

    //class Translator : IEnglishSpeaker, IArabicSpeaker
    //{
    //    void IEnglishSpeaker.Greet()
    //    {
    //        Console.WriteLine("Hello");
    //    }

    //    void IArabicSpeaker.Greet()
    //    {
    //        Console.WriteLine("Ahlan");
    //    }
    //}

    //c) You cannot call translator.Greet() directly,
    //because explicit methods are only accessible through interface reference.

    //IEnglishSpeaker e = new Translator();
    //    e.Greet();

    //IArabicSpeaker a = new Translator();
    //    a.Greet();
    #endregion

    #region Q3
      //Shallow copy: copies the object, but reference-type fields still point to the same objects.

      //Deep copy: copies the object and also creates new copies of referenced objects.
   
    // - Use shallow copy when shared references are acceptable and faster copying is enough.
    // - Use deep copy when you need a completely independent object.
        
    //Risk of shallow copy: if the object has reference-type fields,
    //changing one copy affects the other because both share the same referenced data.

    #endregion

    #region Q4
     //Output:
       //Dev - Testing
       //QA - Testing

    //Why?
       //- Title is a separate value for each object after copy.
       //- Dept is a reference type, so shallow copy makes both objects share the same Department object.
       //- Changing e2.Dept.Name changes it for both objects.
    #endregion

    #endregion




#region practical

using System;

    #region Interfaces
public interface IPrintable
    {
        void Print();
    }

    public interface IBookable
    {
        bool Book();
        bool Cancel();
    }
    #endregion

    #region Base Ticket
    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int counter = 0;

        public int TicketId { get; }
        public string MovieName { get; set; }

        protected decimal price;
        public decimal Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public bool IsBooked { get; protected set; }

        protected Ticket(string movieName, decimal price)
        {
            counter++;
            TicketId = counter;
            MovieName = movieName;
            Price = price;
            IsBooked = false;
        }

        public bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        public virtual void Print()
        {
            Console.Write($"[Ticket #{TicketId}] {MovieName} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public abstract object Clone();
    }
    #endregion

    #region Standard Ticket
    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seat)
            : base(movieName, price)
        {
            SeatNumber = seat;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new StandardTicket(MovieName, Price, SeatNumber);
        }
    }
    #endregion

    #region VIP Ticket
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50;

        public VIPTicket(string movieName, decimal price, bool lounge)
            : base(movieName, price)
        {
            LoungeAccess = lounge;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(MovieName, Price, LoungeAccess);
        }
    }
    #endregion

    #region IMAX Ticket
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, is3D ? price + 30 : price)
        {
            Is3D = is3D;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new IMAXTicket(MovieName, Price, Is3D);
        }
    }
    #endregion

    #region Projector
    public class Projector
    {
        public void Start()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }

        public void Stop()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }
    }
    #endregion

    #region Cinema
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];
        private Projector projector = new Projector();

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    break;
                }
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets ---");
            foreach (var t in tickets)
            {
                if (t != null)
                    t.Print();
            }
        }

        public void OpenCinema()
        {
            projector.Start();
        }

        public void CloseCinema()
        {
            projector.Stop();
        }
    }
    #endregion

    #region Booking Helper
    public static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            Console.WriteLine("\n--- BookingHelper.PrintAll ---");
            foreach (var item in items)
            {
                item.Print();
            }
        }
    }
    #endregion

    #region Program
    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema();
            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 100, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            // Clone test
            Console.WriteLine("\n--- Clone Test ---");

            VIPTicket clone = (VIPTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.Print();

            Console.Write("Clone    : ");
            clone.Print();

            // Cancel one ticket
            Console.WriteLine("\n--- After Cancellation ---");
            t1.Cancel();
            t1.Print();

            // Utility print
            BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });

            cinema.CloseCinema();
        }
    }
    #endregion

 #endregion
}
