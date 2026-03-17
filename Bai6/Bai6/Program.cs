using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<string> list = new List<string> { "Apple", "Banana", "Cherry" };
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.Write("Nhập chuỗi cần kiểm tra : ");
        string searchString = Console.ReadLine();

        if (list.Contains(searchString))
            Console.WriteLine("Kết quả : Tồn tại");
        else
            Console.WriteLine("Kết quả : Không tồn tại");
    }
}