namespace VVpr_4._12._25
{
    internal class Program
    {



        static void Main(string[] args)
        {

            string fileName = "C:\\Documents\\matrix.txt";

            if (File.Exists(fileName)) 
            { 
                string text = File.ReadAllText(fileName);
                Console.WriteLine(text);
                string[] lines = File.ReadAllLines(fileName);
                for (int i = 0; i < lines.Length; i++) 
                {
                    Console.WriteLine(lines[i]);
                }
                byte[] bytes = File.ReadAllBytes(fileName);
                for (int i = 0; i < bytes.Length; i++) 
                {
                    Console.WriteLine(bytes[i]);    
                }
            }

        }
    }
}
