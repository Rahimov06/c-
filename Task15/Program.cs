using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LinqDataAnalysis
{
  class Student
  {
    public string Name { get; set; }
    public string Group { get; set; }
    public List<int> Grades { get; set; }

    public double AverageGrade => Grades != null && Grades.Any() ? Grades.Average() : 0.0;

    public Student(string name, string group, List<int> grades)
    {
      Name = name;
      Group = group;
      Grades = grades;
    }

    public override string ToString()
    {
      return $"{Name,-22} | Гурӯҳ: {Group,-8} | Баҳои миёна: {AverageGrade:F2}";
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      Console.OutputEncoding = Encoding.UTF8;

      List<Student> students = new List<Student>
            {
                new Student("Фаррух Шарипов", "ИС-101", new List<int> { 5, 5, 4, 5 }),
                new Student("Зарина Мирзоева", "ИС-101", new List<int> { 4, 4, 3, 4 }),
                new Student("Беҳрӯз Назаров", "ИС-102", new List<int> { 5, 5, 5, 5 }),
                new Student("Нилуфар Қодирова", "ИС-102", new List<int> { 5, 4, 5, 4 }),
                new Student("Далер Аҳмадов", "ИС-103", new List<int> { 3, 3, 4, 3 }),
                new Student("Манижа Сафарова", "ИС-103", new List<int> { 4, 5, 4, 5 }),
                new Student("Сомон Раҳмонов", "ИС-101", new List<int> { 5, 4, 5, 5 })
            };

      Console.WriteLine("=== 1. Донишҷӯёни аълохон (Баҳои миёна >= 4.5) ===");
      var topStudents = students.Where(s => s.AverageGrade >= 4.5);
      foreach (var s in topStudents)
      {
        Console.WriteLine(s);
      }
      Console.WriteLine();

      Console.WriteLine("=== 2. Рейтинги умумии донишҷӯён (Сортировка) ===");
      var sortedStudents = students.OrderByDescending(s => s.AverageGrade);
      foreach (var s in sortedStudents)
      {
        Console.WriteLine(s);
      }
      Console.WriteLine();

      Console.WriteLine("=== 3. Донишҷӯи беҳтарин ===");
      var bestStudent = students.OrderByDescending(s => s.AverageGrade).FirstOrDefault();
      if (bestStudent != null)
      {
        Console.WriteLine($"Беҳтарин донишҷӯ: {bestStudent.Name} (Гурӯҳи {bestStudent.Group}) бо баҳои {bestStudent.AverageGrade:F2}");
      }
      Console.WriteLine();

      Console.WriteLine("=== 4. Омор аз рӯи гурӯҳҳо ===");
      var groupStats = students
          .GroupBy(s => s.Group)
          .Select(g => new
          {
            GroupName = g.Key,
            StudentCount = g.Count(),
            GroupAverage = g.Average(s => s.AverageGrade),
            HighestInGroup = g.Max(s => s.AverageGrade)
          })
          .OrderBy(stat => stat.GroupName);

      foreach (var stat in groupStats)
      {
        Console.WriteLine($"Гурӯҳ: {stat.GroupName,-8} | Шумора: {stat.StudentCount} нафар | Баҳои миёнаи гурӯҳ: {stat.GroupAverage:F2} | Баҳои баландтарин: {stat.HighestInGroup:F2}");
      }
    }
  }
}
