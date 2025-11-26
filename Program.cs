internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Bir sayı giriniz:");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Girmiş olduğunuz sayı: " + sayi1);
        }
    
        catch (Exception ex)
        {
            Console.WriteLine("Beklenmeyen bir hata oluştu: " + ex.Message);
        }
        Console.WriteLine("Bir sayı giriniz:");
        int sayi = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Girmiş olduğunuz sayı: " + sayi);

    }
}