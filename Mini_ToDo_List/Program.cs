namespace Mini_ToDo_List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ToDoList list = new ToDoList();
            Console.WriteLine("📌 TO-DO LIST APP\n");
            Console.WriteLine("1. Add Task\n2. View Tasks\n3. Mark as Completed");
            Console.WriteLine("4. Remove Task\n0. Exit\n");
            while (true)
            {
                Console.Write("Choose an Option : ");
                int option = int.Parse(Console.ReadLine());
                if (option == 1) list.AddTask();
                else if (option == 2) list.ViewTasks();
                else if (option == 3) list.MarkAsComplete();
                else if (option == 4) list.RemoveTask();
                else break;
            }
        }
    }
}
