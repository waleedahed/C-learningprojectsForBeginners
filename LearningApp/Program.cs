using System;
using System.Collections.Generic;
//class Program//
//{//
     /* string again = "Y";

         while (again == "y" || again == "Y")
         {
             Console.WriteLine("simple calculator ");
             Console.WriteLine("Enter first number: ");
             double num1 = Convert.ToDouble(Console.ReadLine());
             Console.WriteLine("Enter second number: ");
             double num2 = Convert.ToDouble(Console.ReadLine());
             Console.WriteLine("Enter an operator (+, -, *, /): ");
             string operation = Console.ReadLine();
             double result = 0;
             if (operation == "+")
                 result = num1 + num2;
             else if (operation == "-")
                 result = num1 - num2;
             else if (operation == "*")
                 result = num1 * num2;
             else if (operation == "/")
             {
                 if (num2 != 0)
                     result = num1 / num2;
                 else
                 {
                     Console.WriteLine("Error: Division by zero is not allowed.");
                     continue;

                 }
             }
             else
             {
                 Console.WriteLine("Error: Invalid operator.");
                 continue;

             }
             Console.WriteLine($"Result: {result}");

             Console.WriteLine("Do you want to calculate again? (y/n): ");
             again = Console.ReadLine();
             Console.WriteLine(" thanks for yousing the calculator ");

         }*/
        /*----------------------------------------------------------------*/
        /*
        Console.WriteLine("wellcome to the gussing game_------- ");
         Console.WriteLine("----------------------------------------");

        Random random = new Random();
        int Secretnumber = random.Next(1, 10);
        int numberOfTries = 0;
        int guess = 0;
          while (guess != Secretnumber)
          {
               Console.WriteLine("Enter your guess (between 1 and 10): ");
               guess = Convert.ToInt32(Console.ReadLine());
               numberOfTries++;

               if (guess < Secretnumber)
                 Console.WriteLine("Too low! Try again.");
               else if (guess > Secretnumber)
                 Console.WriteLine("Too high! Try again.");
               else
                 Console.WriteLine($"Congratulations! You've guessed the number {Secretnumber} in {numberOfTries} tries.");
         }



        }*/

        //**********************************************//
        /*
        Console.WriteLine("wellcome to the favourite fruite app ");
        string[] fruits = { "apple", "banana", "cherry", "date", "fig", "grape" };
        Console.WriteLine("Available fruits: " + string.Join(", ", fruits));
        for (int i = 0; i < fruits.Length; i++)
        {
            Console.WriteLine ($"{i+1}. {fruits[i]}");


        }
        Console.WriteLine("Enter the number of your favourite fruit: ");
        int choice = Convert.ToInt32(Console.ReadLine());
        if (choice >= 1 && choice <= fruits.Length)
        {
            Console.WriteLine($"Your favourite fruit is: {fruits[choice - 1]}");
        }
        else
        {
            Console.WriteLine("Invalid choice. Please select a number from the list.");
        }*/
        //**********************************************//
        /*  Console.WriteLine("wellcome to your to -do   app ");
          List<string> tasks = new List<string>();// Create a list to store tasks
          bool running = true;
          while (running)
          {
              Console.WriteLine("/nChoose aan option ");
              Console.WriteLine("1. Add a task");
              Console.WriteLine("2. View tasks");
              Console.WriteLine("3. Remove a task");
              Console.WriteLine("4. Exit");
              Console.Write("Enter your choice (1-4): ");
              string choice = Console.ReadLine();
              if (choice =="1")
              {
                  Console.Write("Enter the task to add: ");
                  string task = Console.ReadLine();
                  tasks.Add(task);
                  Console.WriteLine("Task added.");
              }
              else if (choice == "2")
              {
                  Console.WriteLine("Your tasks:");
                  for (int i = 0; i < tasks.Count; i++)
                  {
                      Console.WriteLine($"{i + 1}. {tasks[i]}");
                  }
              }
              else if (choice == "3")
              {
                  Console.Write("Enter the number of the task to remove: ");
                  int taskNumber = Convert.ToInt32(Console.ReadLine());
                  if (taskNumber >= 1 && taskNumber <= tasks.Count)
                  {
                      tasks.RemoveAt(taskNumber - 1);
                      Console.WriteLine("Task removed.");
                  }
                  else
                  {
                      Console.WriteLine("Invalid task number.");
                  }
              }
              else if (choice == "4")
              {
                  running = false;
                  Console.WriteLine("Exiting the app. Goodbye!");
              }
              else
              {
                  Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
              }

          }*/

        

class Program
    {
        // 🧺 Create the task list (shared by all functions)
        static List<string> tasks = new List<string>();

        static void Main()
        {
            Console.WriteLine("📝 Welcome to your To-Do List App!");
            bool running = true;

            while (running)
            {
                ShowMenu();
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    AddTask();
                else if (choice == "2")
                    ViewTasks();
                else if (choice == "3")
                    RemoveTask();
                else if (choice == "4")
                {
                    Console.WriteLine("👋 Goodbye! Have a productive day!");
                    running = false;
                }
                else
                    Console.WriteLine("❌ Invalid choice! Please try again.");
            }
        }

        // 📜 Function 1: Show menu options
        static void ShowMenu()
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Add a new task");
            Console.WriteLine("2. View all tasks");
            Console.WriteLine("3. Remove a task");
            Console.WriteLine("4. Exit");
        }

        // 🧩 Function 2: Add a new task
        static void AddTask()
        {
            Console.Write("Enter your new task: ");
            string newTask = Console.ReadLine();
            tasks.Add(newTask);
            Console.WriteLine("✅ Task added!");
        }

        // 📋 Function 3: View all tasks
        static void ViewTasks()
        {
            Console.WriteLine("\n📋 Your To-Do List:");
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
            }
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {tasks[i]}");
                }
            }
        }

        // ❌ Function 4: Remove a task
        static void RemoveTask()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks to remove.");
                return;
            }

            Console.WriteLine("\nEnter the number of the task to remove:");
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i]}");
            }

            int removeIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            if (removeIndex >= 0 && removeIndex < tasks.Count)
            {
                Console.WriteLine($"❌ Removed: {tasks[removeIndex]}");
                tasks.RemoveAt(removeIndex);
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }
        }
    }


