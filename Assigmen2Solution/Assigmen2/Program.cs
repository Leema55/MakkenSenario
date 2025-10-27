using System.Threading.Channels;
using System.Xml.Serialization;

namespace Assigmen2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Data store 

            //string[] UserName = { "LEEMA", "MOHAMMED", "SALIM" };
            //string[] Password = { "8877", "9700", "8894" };
            //decimal[] balance = { 683183, 77280, 701781 };

            //Console.WriteLine("  WELCOME TO LEEMA BANK");
            //Console.WriteLine("----------------------");
            //Console.WriteLine("LOGIN PAGE");

            //Console.Write("USER NAME: ");
            //string userValue = Console.ReadLine();

            //Console.Write("PASSWORD: ");
            //string userPass = Console.ReadLine();

            //int index = -1;
            //for (int i = 0; i < UserName.Length; i++)
            //{
            //    if (UserName[i] == userValue && Password[i] == userPass)
            //    {
            //        index = i;
            //        break;
            //    }
            //}

            //if (index != -1)
            //{
            //    Console.WriteLine($"\nWELCOME {UserName[index]}!");
            //    Console.WriteLine($"YOUR BALANCE IS: {balance[index]} ");

            //    int choice;
            //    do
            //    {
            //        Console.WriteLine("MENU");
            //        Console.WriteLine("1 Check Balance");
            //        Console.WriteLine("2 Deposit");
            //        Console.WriteLine("3 Withdraw");
            //        Console.WriteLine("4 Transfer");
            //        Console.WriteLine("5 Exit");
            //        Console.Write("Enter your choice: ");
            //        choice = int.Parse(Console.ReadLine());

            //        switch (choice)
            //        {
            //            case 1:
            //                Console.WriteLine($"Your balance is: {balance[index]} ");
            //                break;

            //            case 2:
            //                Console.Write("Enter amount to deposit: ");
            //                decimal depositAmount = decimal.Parse(Console.ReadLine());
            //                balance[index] += depositAmount;
            //                Console.WriteLine($"Deposit successful your balance: {balance[index]} ");
            //                break;

            //            case 3:
            //                Console.Write("Enter amount to withdraw: ");
            //                decimal withdrawAmount = decimal.Parse(Console.ReadLine());
            //                if (withdrawAmount <= balance[index])
            //                {
            //                    balance[index] -= withdrawAmount;
            //                    Console.WriteLine($" Withdraw successful your balance: {balance[index]} ");
            //                }
            //                else
            //                {
            //                    Console.WriteLine(" Not enough balance");
            //                }
            //                break;

            //            case 4:
            //                Console.Write("Enter recipient username: ");
            //                string recipientUser = Console.ReadLine();
            //                int recipientIndex = Array.IndexOf(UserName, recipientUser);
            //                if (recipientIndex != -1)
            //                {
            //                    Console.Write("Enter amount to transfer: ");
            //                    decimal transferAmount = decimal.Parse(Console.ReadLine());
            //                    if (transferAmount <= balance[index])
            //                    {
            //                        balance[index] -= transferAmount;
            //                        balance[recipientIndex] += transferAmount;
            //                        Console.WriteLine($"Transfer successful your balance is: {balance[index]} ");
            //                    }
            //                    else
            //                    {
            //                        Console.WriteLine("Insufficient balance.");
            //                    }
            //                }
            //                else
            //                {
            //                    Console.WriteLine(" Recipient not found.");
            //                }
            //                break;

            //            case 5:
            //                Console.WriteLine("Exiting the program...");
            //                break;

            //            default:
            //                Console.WriteLine("Invalid choice. Please try again.");
            //                break;
            //        }

            //    } while (choice != 5);
            //}
            //else
            //{
            //    Console.WriteLine("INVALID USERNAME OR PASSWORD");
            //}









            //2)------------------------------------------------------
            //
            //string[] questions = {
            //    "1. What is the capital of oman?" ,
            //    "2. What color is the sky ?",
            //    "3. How many days are in a week ?",
            //    "4. What is 2 + 2 ?",
            //    "5. Which fruit is yello?"
            //    };


            //string[,] answers = {
            //    { "a) Muscat", "b) Salalh", "c) Sur", "d) Batnah"},
            //    { "a) Blue", "b) Green", "c) Red", "d) Yellow"},
            //    { "a) 5", "b) 6", "c) 7", "d) 8"},
            //    { "a) 3", "b) 4", "c) 5", "d) 6"},
            //    { "a) Apple", "b) Banana", "c) Grape", "d) Orange"}
            //};


            //char[] correctAnswers = { 'a', 'a', 'c', 'b', 'b' };



            //int score = 0;     //عشان نحسب النقاطر
            //for (int i = 0; i < questions.Length; i++)
            //{
            //    Console.WriteLine(questions[i]);
            //    for (int j = 0; j < answers.GetLength(1); j++)
            //    {
            //        Console.WriteLine(answers[i, j]);
            //    }
            //    Console.Write("Enter your answer (a, b, c, d): ");
            //    char userAnswer = Console.ReadLine().ToLower()[0];
            //    if (userAnswer == correctAnswers[i])
            //    {
            //        Console.WriteLine("Correct!");
            //        score++;
            //    }
            //    else
            //    {
            //        Console.WriteLine($"Wrong! The correct answer is {correctAnswers[i]}.");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine($"Your total score is {score} out of {questions.Length}.");


            //switch (score)
            //{
            //    case 5:
            //        Console.WriteLine("Excellent ");
            //        break;

            //    case 4:
            //        Console.WriteLine("good");
            //        break;

            //    case 3:
            //        Console.WriteLine("try again");
            //        break;

            //    default:
            //        Console.WriteLine(" \n thanks for playing");
            //        break;
            //}










            //3)------------------------------------------------------


            //string[] products = {
            //"ipstick" , "Foundation" , "Mascara" ,
            //" Eyeliner" , "Blush" };

            //int[] qua = { 15, 10, 19, 10, 20 };
            //int choice;

            //do
            //{
            //    Console.WriteLine("\nMENU");
            //    Console.WriteLine("Choose an option:");
            //    Console.WriteLine("1- View all products");
            //    Console.WriteLine("2- Add stock");
            //    Console.WriteLine("3- Sell product");
            //    Console.WriteLine("4- Check product quantity");
            //    Console.WriteLine("5- Exit");

            //    choice = int.Parse(Console.ReadLine());

            //    switch (choice)
            //    {
            //        case 1:
            //            Console.WriteLine("Products List:");
            //            for (int i = 0; i < products.Length; i++)
            //            {
            //                Console.WriteLine($"{i + 1}. {products[i]} - Quantity: {qua[i]}");
            //            }
            //            break;

            //        case 2:
            //            Console.WriteLine("Enter product number to add stock:");
            //            int prodNumAdd = int.Parse(Console.ReadLine()) - 1;
            //            if (prodNumAdd >= 0 && prodNumAdd < products.Length)
            //            {
            //                Console.WriteLine("Enter quantity to add:");
            //                int qtyToAdd = int.Parse(Console.ReadLine());
            //                qua[prodNumAdd] += qtyToAdd;
            //                Console.WriteLine("Stock updated.");
            //            }
            //            else
            //            {
            //                Console.WriteLine("Invalid product number.");
            //            }
            //            break;

            //        case 3:
            //            Console.WriteLine("Enter product number to sell:");
            //            int prodNumSell = int.Parse(Console.ReadLine()) - 1;
            //            if (prodNumSell >= 0 && prodNumSell < products.Length)
            //            {
            //                Console.WriteLine("Enter quantity to sell:");
            //                int qtyToSell = int.Parse(Console.ReadLine());
            //                if (qtyToSell <= qua[prodNumSell])
            //                {
            //                    qua[prodNumSell] -= qtyToSell;
            //                    Console.WriteLine("Product sold.");
            //                }
            //                else
            //                {
            //                    Console.WriteLine("Insufficient stock.");
            //                }
            //            }
            //            else
            //            {
            //                Console.WriteLine("Invalid product number.");
            //            }
            //            break;

            //        case 4:
            //            Console.WriteLine("Enter product number to check quantity:");
            //            int prodNumCheck = int.Parse(Console.ReadLine()) - 1;
            //            if (prodNumCheck >= 0 && prodNumCheck < products.Length)
            //            {
            //                Console.WriteLine($"Quantity of {products[prodNumCheck]}: {qua[prodNumCheck]}");
            //            }
            //            else
            //            {
            //                Console.WriteLine("Invalid product number.");
            //            }
            //            break;

            //        case 5:
            //            Console.WriteLine("Exiting the program.");
            //            break;

            //        default:
            //            Console.WriteLine("Invalid choice. Please try again.");
            //            break;
            //    }

            //} while (choice != 5);



            //4-------------------------------------------------------------------

            //string[] students = new string[5];
            //int[] grades = new int[5];
            //int studentCount = 0;



            //// إدخال بيانات 5 طلاب
            //while (studentCount < 5)
            //{
            //    Console.Write($"Enter name of student {studentCount + 1}: ");
            //    students[studentCount] = Console.ReadLine();

            //    int grade;
            //    do
            //    {
            //        Console.Write("Enter grade (0 to 100): ");
            //        grade = int.Parse(Console.ReadLine());
            //        if (grade < 0 || grade > 100)
            //            Console.WriteLine("The grade must be between 0 and 100. Please try again.");
            //    } while (grade < 0 || grade > 100);

            //    grades[studentCount] = grade;
            //    studentCount++;
            //    Console.WriteLine("Student added.\n");
            //}

            //int choice;
            //do
            //{
            //    // عرض القائمة
            //    Console.WriteLine("\n===== Student Grade Management System =====");
            //    Console.WriteLine("1 - Update Grade");
            //    Console.WriteLine("2 - View All Students and Grades");
            //    Console.WriteLine("3 - Show Average, Highest, and Lowest Grades");
            //    Console.WriteLine("4 - Exit");
            //    Console.Write("Enter your choice: ");
            //    choice = int.Parse(Console.ReadLine());

            //    switch (choice)
            //    {
            //        case 1:
            //            // تحديث درجة طالب
            //            Console.Write("Enter student name to update grade: ");
            //            string searchName = Console.ReadLine();
            //            int index = -1;

            //            for (int i = 0; i < studentCount; i++)
            //            {
            //                if (students[i] == searchName)
            //                {
            //                    index = i;
            //                    break;
            //                }
            //            }

            //            if (index != -1)
            //            {
            //                int newGrade;
            //                do
            //                {
            //                    Console.Write("Enter new grade (0 to 100): ");
            //                    newGrade = int.Parse(Console.ReadLine());
            //                    if (newGrade < 0 || newGrade > 100)
            //                        Console.WriteLine("The grade must be between 0 and 100. Please try again.");
            //                } while (newGrade < 0 || newGrade > 100);

            //                grades[index] = newGrade;
            //                Console.WriteLine("Grade updated successfully.");
            //            }
            //            else
            //            {
            //                Console.WriteLine("Student not found.");
            //            }
            //            break;

            //        case 2:
            //            // عرض كل الطلاب ودرجاتهم
            //            Console.WriteLine("\nList of Students and Grades:");
            //            for (int i = 0; i < studentCount; i++)
            //            {
            //                Console.WriteLine(students[i] + " - " + grades[i]);
            //            }
            //            break;

            //        case 3:
            //            // عرض المتوسط، أعلى وأقل درجة
            //            int sum = 0;
            //            int highest = grades[0];
            //            int lowest = grades[0];

            //            for (int i = 0; i < studentCount; i++)
            //            {
            //                sum += grades[i];
            //                if (grades[i] > highest) highest = grades[i];
            //                if (grades[i] < lowest) lowest = grades[i];
            //            }

            //            double average = (double)sum / studentCount;

            //            Console.WriteLine("\nStatistics:");
            //            Console.WriteLine("Average Grade: " + average);
            //            Console.WriteLine("Highest Grade: " + highest);
            //            Console.WriteLine("Lowest Grade: " + lowest);
            //            break;

            //        case 4:
            //            Console.WriteLine("Exiting program. Goodbye!");
            //            break;

            //        default:
            //            Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
            //            break;
            //    }

            //} while (choice != 4);




            ////5----------------------------------------------------

            //string[] slots = new string[5]; // 10 مواقف
            //int choice;

            //do
            //{
            //    Console.WriteLine("Parking Lot System");
            //    Console.WriteLine("1 Park a Car");
            //    Console.WriteLine("2 Remove a Car");
            //    Console.WriteLine("3 View All Slots");
            //    Console.WriteLine("4 Search for a Car");
            //    Console.WriteLine("5 Exit");
            //    Console.Write("Enter your choice: ");
            //    choice = int.Parse(Console.ReadLine());

            //    if (choice == 1) // إضافة سيارة
            //    {
            //        int emptyIndex = -1;
            //        for (int i = 0; i < slots.Length; i++)
            //        {
            //            if (slots[i] == null)
            //            {
            //                emptyIndex = i;
            //                break;
            //            }
            //        }

            //        if (emptyIndex == -1)
            //        {
            //            Console.WriteLine("Parking lot is full!");
            //        }
            //        else
            //        {
            //            Console.Write("Enter car license number: ");
            //            string carNumber = Console.ReadLine();

            //            bool exists = false;
            //            for (int i = 0; i < slots.Length; i++)
            //            {
            //                if (slots[i] == carNumber)
            //                {
            //                    exists = true;
            //                    break;
            //                }
            //            }

            //            if (exists)
            //                Console.WriteLine("Car already parked!");
            //            else
            //            {
            //                slots[emptyIndex] = carNumber;
            //                Console.WriteLine("Car parked at slot " + (emptyIndex + 1));
            //            }
            //        }
            //    }
            //    else if (choice == 2) // إزالة سيارة
            //    {
            //        Console.Write("Enter car license number to remove: ");
            //        string carNumber = Console.ReadLine();
            //        bool found = false;

            //        for (int i = 0; i < slots.Length; i++)
            //        {
            //            if (slots[i] == carNumber)
            //            {
            //                slots[i] = null;
            //                Console.WriteLine("Car removed from slot " + (i + 1));
            //                found = true;
            //                break;
            //            }
            //        }

            //        if (!found)
            //            Console.WriteLine("Car not found!");
            //    }
            //    else if (choice == 3) // عرض جميع المواقف
            //    {
            //        for (int i = 0; i < slots.Length; i++)
            //        {
            //            if (slots[i] == null)
            //                Console.WriteLine("Slot " + (i + 1) + ": Empty");
            //            else
            //                Console.WriteLine("Slot " + (i + 1) + ": " + slots[i]);
            //        }
            //    }
            //    else if (choice == 4) // البحث عن سيارة
            //    {
            //        Console.Write("Enter car license number to search: ");
            //        string carNumber = Console.ReadLine();
            //        bool found = false;

            //        for (int i = 0; i < slots.Length; i++)
            //        {
            //            if (slots[i] == carNumber)
            //            {
            //                Console.WriteLine("Car found at slot " + (i + 1));
            //                found = true;
            //                break;
            //            }
            //        }

            //        if (!found)
            //            Console.WriteLine("Car not found!");
            //    }
            //    else if (choice == 5)
            //    {
            //        Console.WriteLine("Exiting...");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid choice, try again!");
            //    }

            //} while (choice != 5);


            //6----------------------------------------------------

            //string[] tasks = new string[5];     // فقط 5 مهام
            //bool[] isCompleted = new bool[5];   // حالة كل مهمة (منجزة أو لا)
            //int taskCount = 0;                  // عدد المهام الحالية
            //int choice;

            //do
            //{
            //    Console.WriteLine(" List Application ");
            //    Console.WriteLine("1 Add Task");
            //    Console.WriteLine("2 Delete Task");
            //    Console.WriteLine("3 Mark Task as Completed");
            //    Console.WriteLine("4 View Tasks");
            //    Console.WriteLine("5 Clear Completed Tasks");
            //    Console.WriteLine("6 Exit");
            //    Console.Write("Enter your choice: ");
            //    choice = int.Parse(Console.ReadLine());

            //    if (choice == 1) // إضافة مهمة
            //    {
            //        if (taskCount < tasks.Length)
            //        {
            //            Console.Write("Enter task description: ");
            //            string task = Console.ReadLine();
            //            tasks[taskCount] = task;
            //            isCompleted[taskCount] = false; // المهمة جديدة = Pending
            //            taskCount++;
            //            Console.WriteLine("Task added successfully!");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Task list is full!");
            //        }
            //    }
            //    else if (choice == 2) // حذف مهمة
            //    {
            //        Console.Write("Enter task number to delete: ");
            //        int num = int.Parse(Console.ReadLine());

            //        if (num > 0 && num <= taskCount)
            //        {
            //            for (int i = num - 1; i < taskCount - 1; i++)
            //            {
            //                tasks[i] = tasks[i + 1];
            //                isCompleted[i] = isCompleted[i + 1];
            //            }
            //            taskCount--;
            //            Console.WriteLine("Task deleted successfully!");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid task number!");
            //        }
            //    }
            //    else if (choice == 3) // وضع المهمة كمكتملة
            //    {
            //        Console.Write("Enter task number to mark as completed: ");
            //        int num = int.Parse(Console.ReadLine());

            //        if (num > 0 && num <= taskCount)
            //        {
            //            isCompleted[num - 1] = true;
            //            Console.WriteLine("Task marked as completed!");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid task number!");
            //        }
            //    }
            //    else if (choice == 4) // عرض جميع المهام
            //    {
            //        if (taskCount == 0)
            //        {
            //            Console.WriteLine("No tasks found!");
            //        }
            //        else
            //        {
            //            Console.WriteLine("\nYour Tasks:");
            //            for (int i = 0; i < taskCount; i++)
            //            {
            //                string status = isCompleted[i] ? "Done" : "Pending";
            //                Console.WriteLine((i + 1) + ". " + tasks[i] + " [" + status + "]");
            //            }
            //        }
            //    }
            //    else if (choice == 5) // حذف المهام المكتملة
            //    {
            //        int i = 0;
            //        while (i < taskCount)
            //        {
            //            if (isCompleted[i])
            //            {
            //                for (int j = i; j < taskCount - 1; j++)
            //                {
            //                    tasks[j] = tasks[j + 1];
            //                    isCompleted[j] = isCompleted[j + 1];
            //                }
            //                taskCount--;
            //            }
            //            else
            //            {
            //                i++;
            //            }
            //        }
            //        Console.WriteLine("Completed tasks cleared!");
            //    }
            //    else if (choice == 6)
            //    {
            //        Console.WriteLine("Exiting program...");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid choice, try again!");
            //    }

            //} while (choice != 6);







            //7-------------------------------------------------------------


            //string[] books = { "C#", "math ", " database", "web", "english" };
            //bool[] isBorrowed = new bool[5]; 
            //int choice;

            //do
            //{
            //    Console.WriteLine("Library Book Borrowing System ");
            //    Console.WriteLine("1 View Books");
            //    Console.WriteLine("2 Borrow Book");
            //    Console.WriteLine("3 Return Book");
            //    Console.WriteLine("4 Check Availability");
            //    Console.WriteLine("5 Exit");
            //    Console.Write("Enter your choice: ");
            //    choice = int.Parse(Console.ReadLine());

            //    if (choice == 1) //    نشوف كل الكتب
            //    {
            //        Console.WriteLine("\nBooks List:");
            //        for (int i = 0; i < books.Length; i++)
            //        {
            //            string status = isBorrowed[i] ? "Borrowed" : "Available";
            //            Console.WriteLine((i + 1) + ". " + books[i] + " [" + status + "]");
            //        }
            //    }
            //    else if (choice == 2) // نستعير كتاب
            //    {
            //        Console.Write("Enter book number to borrow: ");
            //        int num = int.Parse(Console.ReadLine());

            //        if (num > 0 && num <= books.Length)
            //        {
            //            if (isBorrowed[num - 1])
            //            {
            //                Console.WriteLine("Sorry, this book is already borrowed!");
            //            }
            //            else
            //            {
            //                isBorrowed[num - 1] = true;
            //                Console.WriteLine("You borrowed \"" + books[num - 1] + "\" successfully!");
            //            }
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid book number!");
            //        }
            //    }
            //    else if (choice == 3) // اذا بنرجع كتاب
            //    {
            //        Console.Write("Enter book number to return: ");
            //        int num = int.Parse(Console.ReadLine());

            //        if (num > 0 && num <= books.Length)
            //        {
            //            if (isBorrowed[num - 1])
            //            {
            //                isBorrowed[num - 1] = false;
            //                Console.WriteLine("You returned \"" + books[num - 1] + "\" successfully!");
            //            }
            //            else
            //            {
            //                Console.WriteLine("This book was not borrowed!");
            //            }
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid book number!");
            //        }
            //    }
            //    else if (choice == 4) // نشوف الكتاب متوفر او لا
            //    {
            //        Console.Write("Enter book number to check availability: ");
            //        int num = int.Parse(Console.ReadLine());

            //        if (num > 0 && num <= books.Length)
            //        {
            //            if (isBorrowed[num - 1])
            //                Console.WriteLine("The book \"" + books[num - 1] + "\" is currently borrowed.");
            //            else
            //                Console.WriteLine("The book \"" + books[num - 1] + "\" is available.");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid book number!");
            //        }
            //    }
            //    else if (choice == 5)
            //    {
            //        Console.WriteLine("Exiting program...");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid choice, try again!");
            //    }

            //} while (choice != 5);

            //------------------------------------------------------------------------------------------
            //8-----------------------------------------------------------------------------------------------
            
                char[,] seats = new char[5, 5];
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        seats[i, j] = 'A';
                    }
                }

                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n--- Movie Theatre Seat Booking System ---");
                    Console.WriteLine("1 → View Seats");
                    Console.WriteLine("2 → Book Seat");
                    Console.WriteLine("3 → Cancel Booking");
                    Console.WriteLine("4 → Show Available Seat Count");
                    Console.WriteLine("5 → Exit");
                    Console.Write("Enter your choice: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            ViewSeats(seats);
                            break;
                        case "2":
                            BookSeat(seats);
                            break;
                        case "3":
                            CancelBooking(seats);
                            break;
                        case "4":
                            ShowAvailableSeats(seats);
                            break;
                        case "5":
                            running = false;
                            Console.WriteLine("Exiting the system. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please enter 1-5.");
                            break;
                    }
                }
            }

            static void ViewSeats(char[,] seats)
            {
                Console.WriteLine("\nSeats Layout (A = Available, X = Booked):");
                Console.WriteLine("   1 2 3 4 5");
                for (int i = 0; i < seats.GetLength(0); i++)
                {
                    Console.Write((i + 1) + "  ");
                    for (int j = 0; j < seats.GetLength(1); j++)
                    {
                        Console.Write(seats[i, j] + " ");
                    }
                    Console.WriteLine();
                }
            }

            static void BookSeat(char[,] seats)
            {
                Console.Write("Enter row number (1-5): ");
                int row = GetValidNumber() - 1;

                Console.Write("Enter column number (1-5): ");
                int col = GetValidNumber() - 1;

                if (seats[row, col] == 'A')
                {
                    seats[row, col] = 'X';
                    Console.WriteLine("Seat booked successfully!");
                }
                else
                {
                    Console.WriteLine("Seat already booked! Please choose another seat.");
                }
            }

            static void CancelBooking(char[,] seats)
            {
                Console.Write("Enter row number (1-5) to cancel: ");
                int row = GetValidNumber() - 1;

                Console.Write("Enter column number (1-5) to cancel: ");
                int col = GetValidNumber() - 1;

                if (seats[row, col] == 'X')
                {
                    seats[row, col] = 'A';
                    Console.WriteLine("Booking cancelled successfully!");
                }
                else
                {
                    Console.WriteLine("Seat is not booked yet.");
                }
            }

            static void ShowAvailableSeats(char[,] seats)
            {
                int count = 0;
                for (int i = 0; i < seats.GetLength(0); i++)
                {
                    for (int j = 0; j < seats.GetLength(1); j++)
                    {
                        if (seats[i, j] == 'A')
                            count++;
                    }
                }
                Console.WriteLine($"Available seats: {count}");
            }

            static int GetValidNumber()
            {
                while (true)
                {
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out int number) && number >= 1 && number <= 5)
                    {
                        return number;
                    }
                    Console.Write("Invalid input. Enter a number between 1 and 5: ");
                }
            }












        }
    }
