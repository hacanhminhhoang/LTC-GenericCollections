using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "hello", "xin chào"},
            { "apple", "quả táo"},
            { "book", "quyển sách" }
        };
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Nhập từ tiếng Anh cần tra: ");
        string word = Console.ReadLine();
        if (dict.ContainsKey(word))
        {
            Console.WriteLine($"Nghĩa: {dict[word]}");
        }
        else
        {
            Console.WriteLine("Không có trong từ điển");
        }
    }
}