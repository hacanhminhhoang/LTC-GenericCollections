using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<string> list = new List<string> { "Hoàng", "Hiệp", "Đình Nguyên", "Thái Nguyên"};
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Danh sách sinh viên hiện tại: " + string.Join(", ", list));
        Console.WriteLine("Nhập tên sinh viên muốn xóa: ");
        string del = Console.ReadLine();

        if (list.Remove(del))
            Console.WriteLine("Danh sách sinh viên sau khi xóa: " + string.Join(", ", list));
        else
            Console.WriteLine("Tên không tồn tại!");
    }
}