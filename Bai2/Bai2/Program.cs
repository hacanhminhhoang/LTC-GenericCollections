using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        List<int> list = new List<int>();
        Console.WriteLine("Nhập số lượng phần tử: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Nhập phần tử thứ {i + 1}:", i);
            list.Add(int.Parse(Console.ReadLine()));
        }
        Console.WriteLine("Tổng các số phần tử là: "+list.Sum());
    }
}