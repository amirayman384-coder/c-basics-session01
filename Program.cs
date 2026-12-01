namespace C__Basics_01
{
    internal class Book
    {
        public string Title;
        public int Pages;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01. Create a Book class with a Title (string) and Pages (int).
            //      Create a Book object and store it in a variable of type object. Print it.
            object obj = new Book();
            Console.WriteLine(obj);
        }
    }
}