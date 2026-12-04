using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FileManagementSystem
{
  class Student
  {
    public string FullName { get; set; }
    public string Faculty { get; set; }
    public double GPA { get; set; }

    public Student(string fullName, string faculty, double gpa)
    {
      FullName = fullName;
      Faculty = faculty;
      GPA = gpa;
    }

    public string ToFileString()
    {
      return $"{FullName};{Faculty};{GPA}";
    }

    public static Student FromFileString(string line)
    {
      string[] parts = line.Split(';');
      if (parts.Length != 3)
      {
        throw new FormatException("Сохтори сатр дар файл вайрон аст.");
      }

      string name = parts[0].Trim();
      string faculty = parts[1].Trim();

      if (!double.TryParse(parts[2].Trim(), out double gpa))
      {
        throw new FormatException($"Қимати баҳо ('{parts[2]}') нодуруст аст.");
      }

      return new Student(name, faculty, gpa);
    }

    public override string ToString()
    {
      return $"Ному насаб: {FullName,-20} | Факултет: {Faculty,-15} | GPA: {GPA:F2}";
    }
  }

  class FileManager
  {
    private readonly string _filePath;

    public FileManager(string filePath)
    {
      _filePath = filePath;
    }

    public void SaveStudents(List<Student> students)
    {
      StreamWriter writer = null;
      try
      {
        writer = new StreamWriter(_filePath, false, Encoding.UTF8);
        foreach (var student in students)
        {
          writer.WriteLine(student.ToFileString());
        }
        Console.WriteLine("[Муваффақият] Маълумот ба файл бо муваффақият сабт шуд.");
      }
      catch (UnauthorizedAccessException)
      {
        Console.WriteLine("[Хатогӣ] Шумо барои сабт кардан дар ин ҷузвдон ҳуқуқи дастрасӣ надоред.");
      }
      catch (IOException ex)
      {
        Console.WriteLine($"[Хатогии системаи файлӣ] Ҳангоми сабт хатогӣ рух дод: {ex.Message}");
      }
      finally
      {
        if (writer != null)
        {
          writer.Close();
          Console.WriteLine("[Система] Ҷараёни сабти файл (StreamWriter) баста шуд.\n");
        }
      }
    }

    public List<Student> LoadStudents()
    {
      List<Student> students = new List<Student>();
      StreamReader reader = null;

      try
      {
        if (!File.Exists(_filePath))
        {
          throw new FileNotFoundException("Файли маълумот ёфт нашуд.");
        }

        reader = new StreamReader(_filePath, Encoding.UTF8);
        string line;
        int lineNumber = 0;

        while ((line = reader.ReadLine()) != null)
        {
          lineNumber++;
          if (string.IsNullOrWhiteSpace(line)) continue;

          try
          {
            Student student = Student.FromFileString(line);
            students.Add(student);
          }
          catch (FormatException ex)
          {
            // Агар як сатр вайрон бошад, барнома қатъ намешавад, танҳо огоҳӣ медиҳад
            Console.WriteLine($"[Огоҳӣ] Сатри {lineNumber} вайрон аст ва сарфи назар шуд: {ex.Message}");
          }
        }
        Console.WriteLine($"[Муваффақият] {students.Count} донишҷӯ аз файл хонда шуд.");
      }
      catch (FileNotFoundException)
      {
        Console.WriteLine("[Маълумот] Файли захиравӣ ҳоло вуҷуд надорад. Рӯйхати нав оғоз мешавад.");
      }
      catch (IOException ex)
      {
        Console.WriteLine($"[Хатогии хондан] Файлро хондан ғайриимкон аст: {ex.Message}");
      }
      finally
      {
        if (reader != null)
        {
          reader.Close();
          Console.WriteLine("[Система] Ҷараёни хондани файл (StreamReader) баста шуд.\n");
        }
      }

      return students;
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      Console.OutputEncoding = Encoding.UTF8;
      string filePath = "students_data.txt";

      FileManager fileManager = new FileManager(filePath);

      Console.WriteLine("=== Оғози барнома: Боргузории маълумот ===");
      List<Student> students = fileManager.LoadStudents();

      if (students.Count == 0)
      {
        Console.WriteLine("Илова кардани донишҷӯёни намунавӣ...\n");
        students.Add(new Student("Рустам Саидов", "Барномасозӣ", 4.8));
        students.Add(new Student("Мадина Каримова", "Иқтисодиёт", 4.9));
      }

      students.Add(new Student("Сиёвуш Раҳимов", "Кибербехатарӣ", 4.5));

      Console.WriteLine("=== Рӯйхати донишҷӯён ===");
      foreach (var s in students)
      {
        Console.WriteLine(s);
      }
      Console.WriteLine();

      Console.WriteLine("=== Сабти маълумот пеш аз баромад ===");
      fileManager.SaveStudents(students);
    }
  }
}
