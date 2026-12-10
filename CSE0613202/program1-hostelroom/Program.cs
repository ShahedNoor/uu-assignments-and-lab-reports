using System;

class HostelRoom
{
    public int roomNumber;
    public string roomType;
    public double nightlyRate;

    private int accessCode;

    public int AccessCode
    {
        get { return accessCode; }
        set { accessCode = value; }
    }

    public HostelRoom(int roomNumber, string roomType, double nightlyRate)
    {
        this.roomNumber = roomNumber;
        this.roomType = roomType;
        this.nightlyRate = nightlyRate;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Room number: {roomNumber}, type: {roomType}, nightly rate: {nightlyRate} Tk, access code: {AccessCode}");
    }
}

class Program
{
    public static void Main()
    {
        HostelRoom room1 = new HostelRoom(101, "Single", 1200.50);
        HostelRoom room2 = new HostelRoom(205, "Double", 2000.00);

        room1.AccessCode = 4821;
        room2.AccessCode = 7395;

        room1.DisplayInfo();
        room2.DisplayInfo();

        Console.WriteLine($"Access code of room {room1.roomNumber} is {room1.AccessCode}");
        Console.WriteLine($"Access code of room {room2.roomNumber} is {room2.AccessCode}");
    }
}
