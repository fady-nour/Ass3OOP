namespace Ass3OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee []emp =new Employee[3];
            emp[0] = new Employee(1, "Ali", 'M', 12000.5, securitylevel.DBA, new HiringDate(12, 5, 2020));
            emp[1] = new Employee(2, "Nora", 'F', 8000.75, securitylevel.Guest, new HiringDate(3, 3, 2023));
            emp[2] = new Employee(3, "Omar", 'M', 15000.25, securitylevel.SecurityOfficer, new HiringDate(25, 12, 2018));

        
            Book ebook = new EBook("AI Revolution", "Elon Musk", "123-456-789", 5.8);
            Book printed = new PrintedBook("History of Time", "Stephen Hawking", "987-654-321", 350);

            Console.WriteLine("\n--- Library Books Info ---");
            ebook.DisplayInfo();
            printed.DisplayInfo();


        }




    }
}
