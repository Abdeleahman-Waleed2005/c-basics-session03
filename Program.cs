using System.Text;

namespace c__basics_session03_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01 - Convert title to uppercase using ToUpper()
            string title = "clean code";
            string upperTitle = title.ToUpper();

            Console.WriteLine(title);
            Console.WriteLine(upperTitle);


            // Q02 - Check if two strings reference the same object
            string str1 = "Clean Code";
            string str2 = "Clean Code";

            Console.WriteLine(object.ReferenceEquals(str1, str2));


            // Q03 - Create StringBuilder and append text
            StringBuilder sb = new StringBuilder();

            sb.Append("Book List");
            sb.Append(" - Updated");

            Console.WriteLine(sb);


            // Q04 - Replace Book List with Library
            sb.Replace("Book List", "Library");

            Console.WriteLine(sb);


            // Q05 - Build sentence using + operator
            string bookTitle = "Clean Code";
            int pages = 464;

            string sentence = "Book: " + bookTitle + ", Pages: " + pages;

            Console.WriteLine(sentence);


            // Q06 - Build sentence using String Interpolation
            string sentence2 = $"Book: {bookTitle}, Pages: {pages}";

            Console.WriteLine(sentence2);


            // Q07 - Build sentence using string.Format()
            string sentence3 = string.Format("Book: {0}, Pages: {1}", bookTitle, pages);

            Console.WriteLine(sentence3);


            // Q08 - Check book pages using if / else
            if (pages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }


            // Q09 - Use && operator to check conditions
            bool isAvailable = true;

            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }


            // Q10 - Use switch statement
            string bookName = "Refactoring";

            switch (bookName)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;

                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;

                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }


            // Q11 - Use ternary operator
            string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

            Console.WriteLine(sizeLabel);


            // Q12 - Print books using for loop
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + books[i]);
            }


            // Q13 - Print every book using while loop
            int j = 0;

            while (j < books.Length)
            {
                Console.WriteLine(books[j]);
                j++;
            }


            // Q14 - Print Checking book exactly 3 times using do-while
            int count = 0;

            do
            {
                Console.WriteLine("Checking book...");
                count++;
            }
            while (count < 3);


            // Q15 - Print every book using foreach loop
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }


            // Q16 - Stop the loop when reaching Refactoring using break
            foreach (string book in books)
            {
                if (book == "Refactoring")
                {
                    break;
                }

                Console.WriteLine(book);
            }


            // Q17 - Skip The Pragmatic Programmer using continue
            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer")
                {
                    continue;
                }

                Console.WriteLine(book);
            }


            // Q18 - Create PrintFirstBook() method
            PrintFirstBook(books);
        }


        // Q18 - Print the first book or return if array is empty
        static void PrintFirstBook(string[] books)
        {
            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }
    }
    }

