namespace ConsoleApp1.Models
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Student student = new Student("Mehemmedeli", "Babayev", 18);
            Console.WriteLine(student.Name);
            Console.WriteLine(student.Surname);
            Console.WriteLine(student.Age);

        }
    }
}