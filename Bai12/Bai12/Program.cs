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
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Hoàng" },
            new Student { Id = 2, Name = "Hiệp" },
            new Student { Id = 3, Name = "Đình Nguyên"},
            new Student { Id = 4, Name = "Thái Nguyên"},
        };
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.Write("Nhập tên sinh viên cần tìm: ");
        string searchName = Console.ReadLine();

        var found = students.Where(s => s.Name.ToLower() == searchName.ToLower()).ToList();

        if (found.Count > 0)
        {
            foreach (var st in found)
                Console.WriteLine($"Tìm thấy: \nID: {st.Id}, Tên: {st.Name}");
        }
        else
        {
            Console.WriteLine("Không tìm thấy tên sinh viên!");
        }
    }
}