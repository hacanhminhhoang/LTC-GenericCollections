using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.Write("Nhập một chuỗi : ");
        string input = Console.ReadLine();
        Dictionary<char, int> charCount = new Dictionary<char, int>();
        
        foreach (char c in input)
        {
            if (c == ' ') continue;
            if (charCount.ContainsKey(c))
                charCount[c]++;
            else
                charCount[c] = 1;
        }
        Console.WriteLine("Kết quả:");
        foreach (var item in charCount)
        {
            Console.WriteLine($"{item.Key} : {item.Value}");
        }
    }
}