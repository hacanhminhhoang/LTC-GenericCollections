using System;
using System.Collections.Generic; //Thư viện CG

namespace Bai1
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<int> list = new List<int>();
            Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Nhập 5 số bất kỳ!");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Nhập số thứ {i + 1}: ");
                list.Add(int.Parse(Console.ReadLine()));
            }
            Console.WriteLine("Danh sách các số vừa nhập: " +string.Join(", ",list));
        }
    }
}