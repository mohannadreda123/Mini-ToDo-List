using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_ToDo_List
{
    internal class ToDoList
    {
        List<Task> tasks;
        public ToDoList()
        {
            tasks = new List<Task> { };
        }
        public void AddTask()
        {
            Console.Write("\nEnter Task Description : ");
            string? disc = Console.ReadLine();
            Task task = new Task(disc);
            tasks.Add(task);
            Console.WriteLine("Task Added Successfully ✅\n");
        }
        public void ViewTasks()
        {
            Console.WriteLine("\n📋 Your Tasks:");
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.Write($"{i + 1}. {tasks[i].disc} - ");
                if (tasks[i].status == "Pending") Console.Write("⏳ ");
                else Console.Write("✅ ");
                Console.WriteLine($"{tasks[i].status}\n");
            }
        }
        public void MarkAsComplete()
        {
            Console.Write("\nEnter Task Number to Mark as Completed : ");
            int number = int.Parse(Console.ReadLine());
            tasks[number - 1].status = "Completed";
            Console.WriteLine("✅ Task Marked as Completed!\n");
        }
        public void RemoveTask()
        {
            Console.Write("\nEnter Task Number to Remove : ");
            int number = int.Parse(Console.ReadLine());
            tasks.Remove(tasks[number - 1]);
            Console.WriteLine("✅ Task Removed!\n");
        }
    }
}
