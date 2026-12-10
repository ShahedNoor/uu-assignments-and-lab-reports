using System;

class Ticket
{
    public string visitorName;
    public int ticketId;

    public Ticket(string visitorName, int ticketId)
    {
        this.visitorName = visitorName;
        this.ticketId = ticketId;
    }

    public virtual void Display()
    {
        Console.WriteLine($"Ticket -> visitor: {visitorName}, ticket ID: {ticketId}");
    }
}

class DayPass : Ticket
{
    public DayPass(string visitorName, int ticketId) : base(visitorName, ticketId)
    {
    }

    public override void Display()
    {
        Console.WriteLine($"Day Pass -> visitor: {visitorName}, ticket ID: {ticketId}, valid for one day");
    }
}

class AnnualPass : Ticket
{
    public AnnualPass(string visitorName, int ticketId) : base(visitorName, ticketId)
    {
    }

    public override void Display()
    {
        Console.WriteLine($"Annual Pass -> visitor: {visitorName}, ticket ID: {ticketId}, valid for one year");
    }
}

class Program
{
    public static void Main()
    {
        Ticket ticket1 = new DayPass("Ayesha", 501);
        Ticket ticket2 = new AnnualPass("Tanvir", 902);

        ticket1.Display();
        ticket2.Display();
    }
}
