using System;
using System.Collections.Generic;
class Student
{
    public int Id;
    public string Name;
}

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<Student> students = new List<Student>();

        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Nhập số lượng sinh viên: ");
        int n = int.Parse(Console.ReadLine());

        for(int i = 0; i < n; i++)
        {
            Console.WriteLine("Nhập ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập tên: ");
            string name = Console.ReadLine();
            students.Add(new Student { Id = id, Name = name });
        }
        Console.WriteLine("Thông tin sinh viên: ");
        foreach(var st in students)
        {
            Console.WriteLine($"ID: {st.Id}, Tên: {st.Name}");
        }
    }
}