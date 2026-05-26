using System;
using System.IO; 

namespace FastFoodSystem
{
    public class FileManager
    {

        public static void SaveReport(string fileName, string content)
        {
            try
            {
               
                File.WriteAllText(fileName, content);
                Console.WriteLine($"[SUCCESS] Report successfully saved to: {fileName}");
            }
            catch (Exception ex)
            {
              
                Console.WriteLine($"[ERROR] Could not save file: {ex.Message}");
            }
        }
    }
}