using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("Enter file name (with .txt): ");
        string filePath = Console.ReadLine();

        string copyPath = "copy_" + filePath;

        try
        {
            // Create file
            Console.WriteLine("\nCreating file...");
            File.Create(filePath).Close();

            // Write
            Console.Write("Enter text to write: ");
            string data = Console.ReadLine();
            File.WriteAllText(filePath, data);

            // Append
            Console.Write("Enter text to append: ");
            string appendData = Console.ReadLine();
            File.AppendAllText(filePath, "\n" + appendData);

            // Read
            Console.WriteLine("\nReading file...");
            string content = File.ReadAllText(filePath);
            Console.WriteLine(content);

            // Copy
            File.Copy(filePath, copyPath, true);
            Console.WriteLine("\nFile copied as: " + copyPath);

            // Delete option
            Console.Write("\nDo you want to delete the original file? (yes/no): ");
            string choice = Console.ReadLine();

            if (choice.ToLower() == "yes")
            {
                File.Delete(filePath);
                Console.WriteLine("Original file deleted.");
            }
            else
            {
                Console.WriteLine("File not deleted.");
            }

            Console.WriteLine("\nProcess completed!");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}