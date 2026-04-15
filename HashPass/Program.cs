public class Program
{
    public static void Main(string[] args)
    {

        string hashPass = BCrypt.Net.BCrypt.HashPassword("hashed_password");
        Console.WriteLine(hashPass);
    }
}