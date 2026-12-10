using System;

class Stock
{
    public int pens;
    public int notebooks;
    public int folders;

    public Stock(int pens, int notebooks, int folders)
    {
        this.pens = pens;
        this.notebooks = notebooks;
        this.folders = folders;
    }

    public static Stock operator +(Stock s1, Stock s2)
    {
        return new Stock(s1.pens + s2.pens, s1.notebooks + s2.notebooks, s1.folders + s2.folders);
    }

    public static Stock operator -(Stock s1, Stock s2)
    {
        return new Stock(s1.pens - s2.pens, s1.notebooks - s2.notebooks, s1.folders - s2.folders);
    }

    public static Stock operator *(Stock s1, Stock s2)
    {
        return new Stock(s1.pens * s2.pens, s1.notebooks * s2.notebooks, s1.folders * s2.folders);
    }

    public static Stock operator /(Stock s1, Stock s2)
    {
        return new Stock(s1.pens / s2.pens, s1.notebooks / s2.notebooks, s1.folders / s2.folders);
    }

    public void Display()
    {
        Console.WriteLine($" Stock: (Pens: {pens}, Notebooks: {notebooks}, Folders: {folders})");
    }
}

class Program
{
    public static void Main()
    {
        Stock stock1 = new Stock(18, 11, 7);
        Stock stock2 = new Stock(3, 4, 2);

        Stock addResult = stock1 + stock2;
        Stock subResult = stock1 - stock2;
        Stock mulResult = stock1 * stock2;
        Stock divResult = stock1 / stock2;

        Console.Write("Stock 1:  ");
        stock1.Display();
        Console.Write("Stock 2:  ");
        stock2.Display();
        Console.Write("Addition: ");
        addResult.Display();
        Console.Write("Subtract: ");
        subResult.Display();
        Console.Write("Multiply: ");
        mulResult.Display();
        Console.Write("Divide:   ");
        divResult.Display();
    }
}
