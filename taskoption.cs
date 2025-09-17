using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;
public static class TaskOption
{
    public static int getIndexInput(List<Task>? lTask)
    {
        int indexInput;
        //TryParse to handle the input of unwanted elements
        while (!int.TryParse(Console.ReadLine(), out indexInput) || !lTask!.Any(tar => tar.ID == indexInput))
        {
            Console.WriteLine("Invalid input!");
        }
        return lTask!.FindIndex(tar => tar.ID == indexInput);
    }
    public static int getOption()
    {
        int op;
        while (!int.TryParse(Console.ReadLine(), out op))
        {
            Console.WriteLine("Invalid input!");
        }
        return op;
    }
    public static void Save(List<Task>? lTask)
    {
        //We ask the user for INPUT to add to the new task.
        Console.WriteLine("Enter the task description...");
        //we create the new object and at the same time we register the INPUT
        var descriptionGet = Console.ReadLine();
        var newId = lTask!.Count + 1;
        Task newTask = new Task
        {
            State = statusTask.In_progress,
            Description = descriptionGet,
            ID = newId,
        };
        //We added the new rate to the list of objects.
        lTask?.Add(newTask);
        //We serialized the list of objects to jsonstring and saved it in the text.json
        var enumOptions = new JsonSerializerOptions
        {
            WriteIndented = true, // Organize the Json File
            Converters = { new JsonStringEnumConverter() }
        };
        string jsonSave = JsonSerializer.Serialize(lTask, enumOptions);
        File.WriteAllText("json.Json", jsonSave);
        //We show that the changes were made successfully.
        Console.WriteLine("\nTask added successfully...\nPress any key to return to the Menu...");
        Console.ReadKey();        
        Menu.ShowMenu(lTask);

    }
    public static void Update(List<Task>? lTask)
    {
        // ask the user INPUT of the index to modify
        Console.WriteLine("Which task do you want to modify? Enter the 'ID'....");
        int indexIp = getIndexInput(lTask);
        // REQUEST NEW INPUT FOR ITS MODIFICATION
        Console.WriteLine("Enter new description ...");
        var descriptionGet = Console.ReadLine();
        // WE USE lisT[index] = item TO ADD THE CHANGES TO THE SAME INDEX THAT WE USED BEFORE
        lTask![indexIp].Description = descriptionGet;
        lTask![indexIp].UpdatedAt = DateTime.Now;
        // We serialized the list of objects to json string and saved it.
        var enumOptions = new JsonSerializerOptions
        {
            WriteIndented = true, // Organize the Json File
            Converters = { new JsonStringEnumConverter() }
        };
        string jsonSave = JsonSerializer.Serialize(lTask,enumOptions);
        File.WriteAllText("json.Json", jsonSave);
        // We show that the task has been successfully modified.
        Console.WriteLine("\nTask updated successfully...\nPress any key to return to the Menu...");
        Console.ReadKey(); 
        Menu.ShowMenu(lTask);
    }
    public static void Delete(List<Task>? lTask)
    {
        // Ask the user for the INPUT of the Index to delete / we save in a variable
        Console.WriteLine("Which task do you want to delete? Enter the 'ID'...");
        //TryParse to eliminate the entry of unwanted elements
        int indexIp = getIndexInput(lTask);
        // then we use RemoveAt lTask.RemoveAt(index)
        lTask!.RemoveAt(indexIp);
        // We serialized the list of objects to jsonstring and saved it in the text.json
        var enumOptions = new JsonSerializerOptions
        {
            WriteIndented = true, // Organize the Json File
            Converters = { new JsonStringEnumConverter() }
        };
        string jsonSave = JsonSerializer.Serialize(lTask, enumOptions);
        File.WriteAllText("json.Json", jsonSave);
        // We show that the task was successfully deleted.
        Console.WriteLine("\nTask deleted successfully...\nPress any key to return to the Menu...");
        Console.ReadKey(); 
        Menu.ShowMenu(lTask);
    }
    public static void ListShow(List<Task>? lTask)
    {
        Console.WriteLine("{0,-8} {1,-20} {2,-27} {3,-20} {4,-10}", "ID", "Description", "Created:", "State", "Updated");
        Console.WriteLine(new string('-', 120));
        foreach (var tas in lTask!)
        {
            Console.WriteLine("{0,-8} {1,-20} {2,-26} {3,-20} {4,-10} ", $"{tas.ID}", $"{tas.Description}", $"{tas.CreatedAt}", $" {tas.State}", $" {tas.UpdatedAt}");
        }
        Console.WriteLine("\nPress any key to return to the Menu...");
        Console.ReadKey(); 
        Menu.ShowMenu(lTask);
    }
    public static void MarkDown(List<Task>? lTask)
    {
        Console.WriteLine("Enter the task 'ID' to change its status.");
        int idMark = getIndexInput(lTask);
        Console.WriteLine("Select the new state..\n 1. complete - 2. Incomplete - 3. In process");
        int opState = getOption();
        switch (opState)
        {
            case 1:
                lTask![idMark].State = statusTask.complete;
                lTask![idMark].UpdatedAt = DateTime.Now; ; break;

            case 2:
                lTask![idMark].State = statusTask.Incomplete;
                lTask![idMark].UpdatedAt = DateTime.Now; ; break;

            case 3:
                lTask![idMark].State = statusTask.In_progress;
                lTask![idMark].UpdatedAt = DateTime.Now; ; break;

            default: Console.WriteLine("INVALID OPTION!"); break;
        }
        var enumOptions = new JsonSerializerOptions
        {
            WriteIndented = true, // Organize the Json File
            Converters = { new JsonStringEnumConverter() }
        };
        string jsonSave = JsonSerializer.Serialize(lTask, enumOptions);
        File.WriteAllText("json.Json", jsonSave);
        Console.WriteLine("\nStatus updated successfully...\nPress any key to return to the Menu...");
        Console.ReadKey(); 
        Menu.ShowMenu(lTask);
    }
    public static void ListMark(List<Task>? lTask, statusTask State)
    {
        Console.WriteLine("{0,-8} {1,-20} {2,-27} {3,-20} {4,-10}", "ID", "Description", "Created:", "State", "Updated");
        Console.WriteLine(new string('-', 120));
        foreach (var tas in lTask!.Where(t => t.State == State))
        {
            Console.WriteLine("{0,-8} {1,-20} {2,-26} {3,-20} {4,-10} ", $"{tas.ID}", $"{tas.Description}", $"{tas.CreatedAt}", $" {tas.State}", $" {tas.UpdatedAt}");
        }
        Console.WriteLine("\nPress any key to return to the Menu...");
        Console.ReadKey(); 
        Menu.ShowMenu(lTask);
    }    
}