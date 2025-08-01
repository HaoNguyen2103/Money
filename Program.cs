class Program 
{
    static void Main(string[] args)
    {
        Console.WriteLine("Nhap gia tri tien USD: ");
        double usd = Convert.ToDouble(Console.ReadLine());
        double vnd = usd * 23000;
        Console.WriteLine("Gia tri quy doi sang VND: " + vnd);
    }
}