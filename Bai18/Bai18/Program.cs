using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public double Score;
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
        Console.Write("Nhập số lượng sinh viên : ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhập tên sinh viên thứ {i+1} : ");
            string name = Console.ReadLine();
            Console.Write("Nhập điểm : ");
            double score = double.Parse(Console.ReadLine());
            students.Add(new Student { Name = name, Score = score });
        }

        if (students.Count > 0)
        {
            double maxScore = students.Max(s => s.Score);
            var topStudents = students.Where(s => s.Score == maxScore).ToList();

            Console.WriteLine("\nSinh viên có điểm cao nhất:");
            foreach (var st in topStudents)
            {
                Console.WriteLine($"Tên : {st.Name}, Điểm : {st.Score}");
            }
        }
    }
}