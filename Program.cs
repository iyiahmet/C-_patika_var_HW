using System.Data.Common;
using System.Reflection.Emit;

namespace degiskenler;

class Program
{
    static void Main(string[] args)
    { 
        int integer = 32;
        string str = "32";
        int sonuc = integer + Convert.ToInt32(str);
        Console.WriteLine(sonuc);
        
        string str_sonuc  = str + Convert.ToString(integer);
        Console.WriteLine(str_sonuc);

        Console.WriteLine(DateTime.Now.ToString("dd:MM:YY"));
        Console.WriteLine(DateTime.Now.ToString("hh:mm:ss"));
        
    }
}
