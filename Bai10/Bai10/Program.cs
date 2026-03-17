using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<int> list = new List<int>();
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Nhập số lượng phần tử: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Nhập phần tử thứ {i + 1}: ");
            list.Add(int.Parse(Console.ReadLine()));
        }
        if (list.Count > 0)
            Console.WriteLine("Số nhỏ nhất trong dãy số phần tử là: " + list.Min());
        else
            Console.WriteLine("Danh sách trống!");
    }
}