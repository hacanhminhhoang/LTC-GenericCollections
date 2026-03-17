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
            new Student { Id = 3, Name = "Đình Nguyên" },
            new Student { Id = 4, Name = "Thái Nguyên"}
        };
        Console.WriteLine("Hà Cảnh Minh Hoàng - 2415053122219");
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Nhập ID sinh viên muốn xóa: ");
        int delID = int.Parse(Console.ReadLine());
        int delCount = students.RemoveAll(s => s.Id == delID);
        if (delCount > 0)
        {
            Console.WriteLine("Đã xóa thành công. Danh sách còn lại: ");
            foreach (var st in students)
            {
                Console.WriteLine($"ID: {st.Id}, Tên: {st.Name}");
            }
        }
        else
        {
            Console.WriteLine("Không tìm thấy ID");

        }
    }
}