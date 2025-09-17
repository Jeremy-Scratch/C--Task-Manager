using System.Text.Json.Serialization;
public static class Menu
{
    public static void ShowMenu(List<Task>? lTask)
    {
        Console.Clear();
        Console.WriteLine("\n");
        Console.WriteLine("{0,-20} {1,-5}", "", "WELCOME TO YOUR TASK MANAGER!\n\n\n");   
        Console.WriteLine("\nChoose an option from below...\n\n 1. Add task.\n 2. Update task.\n 3. Delete task.\n 4. Mark as / in progress.\n 5. Show task list.\n 6. Show complete tasks.\n 7. Show in progress tasks.\n 8. Show incomplete tasks\n 9. Exit...\n");
        int ope = TaskOption.getOption();
        switch (ope)
        {
            case 1: TaskOption.Save(lTask); break;
            case 2: TaskOption.Update(lTask); break;
            case 3: TaskOption.Delete(lTask); break;
            case 4: TaskOption.MarkDown(lTask); break;
            case 5: TaskOption.ListShow(lTask); break;
            case 6: TaskOption.ListMark(lTask,statusTask.complete); break;
            case 7: TaskOption.ListMark(lTask,statusTask.In_progress); break;
            case 8: TaskOption.ListMark(lTask,statusTask.Incomplete); break;
            case 9: System.Environment.Exit(0); break;

            default:
                Console.Clear();
                Console.WriteLine("INVALID OPTION!");
                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey(); 
                Menu.ShowMenu(lTask);
            break;
        }
    }
}