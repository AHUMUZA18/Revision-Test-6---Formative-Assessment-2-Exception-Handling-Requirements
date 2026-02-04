using System;

namespace FormativeAssessment
{
    class Program
    {
        static string name;
        static int number;
        static string email;
        static string location;
        static string model;

        
        static void Main(string[] args)
        {
            try
            {


                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n--- iPhone Sales System ---");
                    Console.WriteLine("1. Add Customer");
                    Console.WriteLine("2. Display Phones");
                    Console.WriteLine("3. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddCustomer();
                            break;

                        case "2":
                            DisplayPhone();
                            break;

                        case "3":
                            Exit();
                            break;

                        default:
                            Console.WriteLine("Invalid option. Try again.");
                            break;
                    }
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Format Error: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Invalid Operation: " + ex.Message);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("File Not Found: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Access Denied: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }

        }

        static void AddCustomer()
        {
            Console.Write("Enter your name: ");
            name = Console.ReadLine();

            Console.Write("Enter your phone Number: ");
            number = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter your email address: ");
            email = Console.ReadLine();

            Console.Write("Enter your location: ");
            location = Console.ReadLine();
        }

        static void DisplayPhone()
        {
            Console.WriteLine("2026.  Iphone 16");
            Console.WriteLine("2025.  Iphone 15");
            Console.WriteLine("2024.  Iphone 14");
            Console.WriteLine("2023.  Iphone 13");
            Console.WriteLine("2022.  Iphone 12");
            Console.WriteLine();

            Console.Write("Please select a model you are interested in by the year: ");
            model = Console.ReadLine();  

            UpgradeDevice();
        }

        static void UpgradeDevice()
        {
            string filepath = "details.txt";

            using (StreamWriter writer = new StreamWriter(filepath, true)) 
            {
                writer.WriteLine("Customer Name: " + name);
                writer.WriteLine("Phone Number: " + number);
                writer.WriteLine("Email: " + email);
                writer.WriteLine("Location: " + location);
                writer.WriteLine("Selected Model: " + model);
                writer.WriteLine("-----------------------------------");
            }

            DisplayFile();
        }

        static void DisplayFile()
        {
            string filepath = "details.txt";

            using (StreamReader reader = new StreamReader(filepath))
            {
                string content = reader.ReadToEnd();
                Console.WriteLine("\n----SAVED CUSTOMER DETAILS---");
                Console.WriteLine(content);
            }
        }

        static void Exit()
        {
            Console.WriteLine("Exiting the program. Goodbye.");
            Environment.Exit(0); 
        }
    }
}