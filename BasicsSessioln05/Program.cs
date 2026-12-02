namespace BasicsSessioln05
{
    internal class Program
    {
        static void Main(string[] args)
     
            {
                Book book = new Book();

                #region Question 1 - private Field Access
                // Console.WriteLine(book.password);
                // What happens: Compile-time error (CS0122: 'Book.password' is inaccessible due to its protection level).
                // Why: 'private' members are accessible only within the body of the class or struct in which they are declared.
                #endregion

                #region Question 2 - internal Field Access
                Console.WriteLine(book.copiesInStock);
                // Does it compile: Yes (assuming Main is in the same assembly/project).
                // Why: 'internal' members are accessible anywhere within the same assembly.
                #endregion

                #region Question 3 - public Field Access
                book.Title = "Clean Code";
                Console.WriteLine(book.Title);
                #endregion

                #region Question 4 - Enum Property on Book
                book.Genre = Genre.Science;
                Console.WriteLine(book.Genre);
                #endregion

                #region Question 5 - Casting Enum Values to int
                Console.WriteLine((int)Genre.Fiction);    // 0
                Console.WriteLine((int)Genre.NonFiction); // 1
                Console.WriteLine((int)Genre.Science);    // 2
                #endregion

                #region Question 6 - Casting int to Enum
                int genreNumber = 1;
                Genre castedGenre = (Genre)genreNumber;
                Console.WriteLine(castedGenre); // NonFiction
                #endregion

                #region Question 7 - Enum to string using ToString()
                Genre genre = Genre.Fiction;
                string genreAsString = genre.ToString();
                Console.WriteLine(genreAsString); // Fiction
                #endregion

                #region Question 8 - string to Enum using Enum.Parse()
                string genreTextValid = "Science";
                Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreTextValid);
                Console.WriteLine(parsedGenre); // Science
                #endregion

                #region Question 9 - string to Enum using Enum.TryParse()
                string genreTextInvalid = "Mystery";
                if (Enum.TryParse(genreTextInvalid, out Genre resultGenre))
                {
                    Console.WriteLine(resultGenre);
                }
                else
                {
                    Console.WriteLine("Unknown genre");
                }
                #endregion
            }
        }
    }

