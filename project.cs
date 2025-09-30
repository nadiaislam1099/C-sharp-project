using System;

interface Menu{
    void Show_menu();
}
public class Choice : Menu{
    public void Show_menu(){
        Console.WriteLine("\nLibrary Menu");
        Console.WriteLine("1. Show Books");
        Console.WriteLine("2. About Library");
        Console.WriteLine("3. Search Book");
        Console.WriteLine("4. Exit");
        Console.Write("Select an option (1-4): ");
    }
}
// See books
interface IDepartment
{
    void DisplayBooks();
}


abstract class Department : IDepartment
{
    public string[] books = new string[10];
    public abstract void InitializeBooks();

    public void DisplayBooks()
    {
        Console.WriteLine($"\nBooks in {this.GetType().Name.Replace("Department", "")} Department:");
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine($"- {books[i]}");
        }
    }
}

class CSEDepartment : Department
{
    public override void InitializeBooks()
    {
        books = new string[] {
            "C# Basics", "Algorithms", "Data Structures", "AI", "ML",
            "Web Dev", "Software Engg", "OS", "DBMS", "Computer Networks"
        };
    }
}

class BanglaDepartment : Department
{
    public override void InitializeBooks()
    {
        books = new string[] {
            "Rabindranath", "Nazrul", "Bangla Grammar", "Modern Poetry", "Old Stories",
            "Essays", "Novels", "Short Stories", "Bangla History", "Prose"
        };
    }
}

class PhysicsDepartment : Department
{
    public override void InitializeBooks()
    {
        books = new string[] {
            "Quantum Physics", "Classical Physics", "Electromagnetism", "Thermodynamics", "Optics",
            "Modern Physics", "Nuclear Physics", "Astrophysics", "Waves", "Mechanics"
        };
    }
}

class BBADepartment : Department
{
    public override void InitializeBooks()
    {
        books = new string[] {
            "Marketing", "HRM", "Finance", "Economics", "Accounting",
            "Strategy", "Management", "Business Law", "Entrepreneurship", "Leadership"
        };
    }
}

class FDTDepartment : Department
{
    public override void InitializeBooks()
    {
        books = new string[] {
            "Textile Science", "Fashion Illustration", "Pattern Making", "Color Theory", "Fabric Study",
            "Trend Analysis", "Fashion Marketing", "Garment Construction", "Design Thinking", "Portfolio Making"
        };
    }
}

class EEEDepartment : Department
{
    public override void InitializeBooks()
    {
        books = new string[] {
            "Circuit Theory", "Electronics", "Signal Systems", "Control Systems", "Digital Logic",
            "Microcontroller", "Power Systems", "Machines", "Electromagnetics", "Renewable Energy"
        };
    }
}

class Library
{
    private string[] departmentNames = { "CSE", "Bangla", "Physics", "BBA", "FDT", "EEE" };
    private Department[] departments = new Department[6];

    public Library()
    {
        departments[0] = new CSEDepartment();
        departments[1] = new BanglaDepartment();
        departments[2] = new PhysicsDepartment();
        departments[3] = new BBADepartment();
        departments[4] = new FDTDepartment();
        departments[5] = new EEEDepartment();

        for (int i = 0; i < departments.Length; i++)
        {
            departments[i].InitializeBooks();
        }
    }

    public void ShowDepartments()
    {
        Console.WriteLine("Available Departments:");
        for (int i = 0; i < departmentNames.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {departmentNames[i]}");
        }
    }

    public void ShowBooks(string departmentName)
    {
        if (departmentName.ToLower() == "CSE" || departmentName.ToUpper() == "CSE")
        {
            departments[0].DisplayBooks();
        }
        else if (departmentName.ToUpper() == "Bangla" || departmentName.ToLower() == "Bangla")
        {
            departments[1].DisplayBooks();
        }
        else if (departmentName.ToUpper() == "Physics" || departmentName.ToLower() == "Physics")
        {
            departments[2].DisplayBooks();
        }
        else if (departmentName.ToUpper() == "BBA" || departmentName.ToLower() == "BBA")
        {
            departments[3].DisplayBooks();
        }
        else if (departmentName.ToUpper() == "FDT" || departmentName.ToLower() == "FDT")
        {
            departments[4].DisplayBooks();
        }
        else if (departmentName.ToUpper() == "EEE" || departmentName.ToLower() == "EEE")
        {
            departments[5].DisplayBooks();
        }
        else
        {
            Console.WriteLine("\nSorry, this department is currently unavailable. Please check back soon.");
        }
    }

    public bool SearchBook(string bookName)
{
    foreach (var dept in departments)
    {
        foreach (var book in dept.books)
        {
            if (book.Equals(bookName, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"\n '{bookName}' is available in {dept.GetType().Name.Replace("Department", "")} Department.");
                return true;
            }
        }
    }
    Console.WriteLine($"\n Sorry, '{bookName}' is not available in the library.");
    return false;
}

    
}

//About library
public class Abt_libray{
    public void AboutLibrary(){
        Console.WriteLine("This is a libray of UU. and There is some rules in this library.\n 1. Starts in 9.00am. \n 2. Closes at 10.00.\n 3. You dont have the permission to use a mobile phone in te library.\n 4. Keep silence.");
    }
}
// Search book nmae from list 
public class Searchbook{
    //public void ShowDepartments();
}
class LMS
{
    static void Main(string[] args)
    {
        string username, password;

        Console.WriteLine("Library Management System Login");
        Console.Write("Enter Username: ");
        username = Console.ReadLine();

        Console.Write("Enter Password: ");
        password = Console.ReadLine();

        if (username == "syntax" && password == "uu61b")
        {
            Console.WriteLine("\nLogin Successful! Welcome to the Library Management System.");
            Choice ch = new Choice();
            Library library = new Library();
            Abt_libray abtLlbr = new Abt_libray();

            bool exit = false;
            while (!exit)
            {
                ch.Show_menu();  

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("This is the list of the departments that we have now!");
                        library.ShowDepartments();
                        Console.Write("Enter the department name (or 0 to return to main menu): ");
                        string input = Console.ReadLine().Trim();

                        if (input == "0")
                        {
                            Console.WriteLine("Returning to main menu...");
                            break;
                        }

                        library.ShowBooks(input);
                        break;

                    case 2:
                        abtLlbr.AboutLibrary();
                        break;

                    case 3:
                    Console.Write("Enter the book name to search: ");
                    string bookname = Console.ReadLine();
                    library.SearchBook(bookname);
                    break;

                    case 4:
                        Console.WriteLine("Exiting the application. Goodbye!");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid selection. Please choose a number between 1 and 6");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress Enter to return to the menu...");
                    Console.ReadLine();
                }
            }
        }
        else
        {
            Console.WriteLine("\nInvalid Username or Password!\n");
        }
    }
}

// Username - syntax    password - uu61b  

// Books in this library 
//CSE: C# Basics, Algorithms, Data Structures, AI, ML, Web Dev, Software Engg, OS, DBMS, Computer Networks


//Bangla: Rabindranath, Nazrul, Bangla Grammar, Modern Poetry, Old Stories, Essays, Novels, Short Stories, Bangla History, Prose


//Physics: Quantum Physics, Classical Physics, Electromagnetism, Thermodynamics, Optics, Modern Physics, Nuclear Physics, Astrophysics, Waves, Mechanics


//BBA: Marketing, HRM, Finance, Economics, Accounting, Strategy, Management, Business Law, Entrepreneurship, Leadership


//FDT: Textile Science, Fashion Illustration, Pattern Making, Color Theory, Fabric Study, Trend Analysis, Fashion Marketing, Garment Construction, Design Thinking, Portfolio Making


//EEE: Circuit Theory, Electronics, Signal Systems, Control Systems, Digital Logic, Microcontroller, Power Systems, Machines, Electromagnetics, Renewable Energy
