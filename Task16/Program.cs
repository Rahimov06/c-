using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UniversityManagementSystem
{
  public enum AcademicDegree
  {
    Bachelor,
    Master,
    PhD,
    Professor
  }

  public interface IEntity
  {
    int Id { get; set; }
  }

  public interface IDataStorage<T>
  {
    Task SaveAsync(T data);
    Task<T> LoadAsync();
  }

  public abstract class Person : IEntity
  {
    public int Id { get; set; }

    private string _fullName;
    public string FullName
    {
      get => _fullName;
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Ному насаб наметавонад холӣ бошад.");
        _fullName = value.Trim();
      }
    }

    public int Age { get; set; }

    protected Person() { } // Барои JSON сериализатсия

    protected Person(int id, string fullName, int age)
    {
      Id = id;
      FullName = fullName;
      Age = age;
    }

    public abstract string GetRoleInfo();

    public override string ToString()
    {
      return $"[ID: {Id}] {FullName} ({Age} сола) — {GetRoleInfo()}";
    }
  }

  public class Student : Person
  {
    public string Group { get; set; }

    public Dictionary<string, List<int>> SubjectGrades { get; set; } = new Dictionary<string, List<int>>();

    public Student() { }

    public Student(int id, string fullName, int age, string group)
        : base(id, fullName, age)
    {
      Group = group;
    }

    public void AddGrade(string subject, int grade)
    {
      if (grade < 1 || grade > 5)
        throw new ArgumentOutOfRangeException(nameof(grade), "Баҳо бояд аз 1 то 5 бошад.");

      if (!SubjectGrades.ContainsKey(subject))
      {
        SubjectGrades[subject] = new List<int>();
      }
      SubjectGrades[subject].Add(grade);
    }

    public double CalculateGPA()
    {
      var allGrades = SubjectGrades.Values.SelectMany(g => g).ToList();
      return allGrades.Any() ? allGrades.Average() : 0.0;
    }

    public override string GetRoleInfo()
    {
      return $"Донишҷӯ | Гурӯҳ: {Group} | GPA: {CalculateGPA():F2}";
    }
  }

  public class Teacher : Person
  {
    public AcademicDegree Degree { get; set; }
    public List<string> AssignedSubjects { get; set; } = new List<string>();

    public Teacher() { }

    public Teacher(int id, string fullName, int age, AcademicDegree degree)
        : base(id, fullName, age)
    {
      Degree = degree;
    }

    public override string GetRoleInfo()
    {
      string subjects = AssignedSubjects.Any() ? string.Join(", ", AssignedSubjects) : "Таъин нашудааст";
      return $"Омӯзгор ({Degree}) | Фанҳо: {subjects}";
    }
  }

  public class Subject : IEntity
  {
    public int Id { get; set; }
    public string Title { get; set; }
    public int Credits { get; set; }

    public Subject() { }

    public Subject(int id, string title, int credits)
    {
      Id = id;
      Title = title;
      Credits = credits;
    }

    public override string ToString()
    {
      return $"[ID: {Id}] Фан: {Title} ({Credits} кредит)";
    }
  }

  public class UniversityDatabase
  {
    public List<Student> Students { get; set; } = new List<Student>();
    public List<Teacher> Teachers { get; set; } = new List<Teacher>();
    public List<Subject> Subjects { get; set; } = new List<Subject>();
  }

  public class JsonFileStorage : IDataStorage<UniversityDatabase>
  {
    private readonly string _filePath;

    public JsonFileStorage(string filePath)
    {
      _filePath = filePath;
    }

    public async Task SaveAsync(UniversityDatabase data)
    {
      try
      {
        var options = new JsonSerializerOptions
        {
          WriteIndented = true,
          Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        string json = JsonSerializer.Serialize(data, options);
        await File.WriteAllTextAsync(_filePath, json, Encoding.UTF8);
        Console.WriteLine("[Система] Маълумот ба файл бо муваффақият сабт шуд.");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"[Хатогии сабт] Маълумот сабт нашуд: {ex.Message}");
      }
    }

    public async Task<UniversityDatabase> LoadAsync()
    {
      try
      {
        if (!File.Exists(_filePath))
        {
          Console.WriteLine("[Система] Файли базаи маълумот ёфт нашуд. Базаи нав сохта шуд.");
          return new UniversityDatabase();
        }

        string json = await File.ReadAllTextAsync(_filePath, Encoding.UTF8);
        var data = JsonSerializer.Deserialize<UniversityDatabase>(json);
        Console.WriteLine("[Система] Маълумот аз файл бо муваффақият боргузорӣ шуд.");
        return data ?? new UniversityDatabase();
      }
      catch (JsonException)
      {
        Console.WriteLine("[Хатогӣ] Сохтори файли JSON вайрон аст. Базаи холӣ оғоз мешавад.");
        return new UniversityDatabase();
      }
      catch (Exception ex)
      {
        Console.WriteLine($"[Хатогии хондан] {ex.Message}");
        return new UniversityDatabase();
      }
    }
  }

  public class UniversityManager
  {
    private UniversityDatabase _db;
    private readonly IDataStorage<UniversityDatabase> _storage;

    public UniversityManager(IDataStorage<UniversityDatabase> storage)
    {
      _storage = storage;
      _db = new UniversityDatabase();
    }

    public async Task InitializeAsync()
    {
      _db = await _storage.LoadAsync();
    }

    public async Task SaveChangesAsync()
    {
      await _storage.SaveAsync(_db);
    }

    public void AddStudent(string name, int age, string group)
    {
      int newId = _db.Students.Any() ? _db.Students.Max(s => s.Id) + 1 : 1;
      _db.Students.Add(new Student(newId, name, age, group));
      Console.WriteLine($"Донишҷӯ '{name}' бо ID {newId} илова шуд.");
    }

    public void EditStudent(int id, string newName, string newGroup)
    {
      var student = _db.Students.FirstOrDefault(s => s.Id == id);
      if (student == null) throw new KeyNotFoundException("Донишҷӯ бо чунин ID ёфт нашуд.");

      student.FullName = newName;
      student.Group = newGroup;
      Console.WriteLine("Маълумоти донишҷӯ таҳрир карда шуд.");
    }

    public void DeleteStudent(int id)
    {
      var student = _db.Students.FirstOrDefault(s => s.Id == id);
      if (student == null) throw new KeyNotFoundException("Донишҷӯ бо чунин ID ёфт нашуд.");

      _db.Students.Remove(student);
      Console.WriteLine($"Донишҷӯ '{student.FullName}' нест карда шуд.");
    }

    public void AddTeacher(string name, int age, AcademicDegree degree)
    {
      int newId = _db.Teachers.Any() ? _db.Teachers.Max(t => t.Id) + 1 : 1;
      _db.Teachers.Add(new Teacher(newId, name, age, degree));
      Console.WriteLine($"Омӯзгор '{name}' илова шуд.");
    }

    public void AddSubject(string title, int credits)
    {
      if (_db.Subjects.Any(s => s.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
        throw new InvalidOperationException("Ин фан аллакай вуҷуд дорад.");

      int newId = _db.Subjects.Any() ? _db.Subjects.Max(s => s.Id) + 1 : 1;
      _db.Subjects.Add(new Subject(newId, title, credits));
      Console.WriteLine($"Фанни '{title}' илова шуд.");
    }

    public void AssignGrade(int studentId, string subjectTitle, int grade)
    {
      var student = _db.Students.FirstOrDefault(s => s.Id == studentId);
      if (student == null) throw new KeyNotFoundException("Донишҷӯ ёфт нашуд.");

      var subject = _db.Subjects.FirstOrDefault(s => s.Title.Equals(subjectTitle, StringComparison.OrdinalIgnoreCase));
      if (subject == null) throw new KeyNotFoundException("Чунин фан дар рӯйхати донишгоҳ нест.");

      student.AddGrade(subject.Title, grade);
      Console.WriteLine($"Баҳои {grade} аз фанни '{subject.Title}' ба {student.FullName} гузошта шуд.");
    }

    public void DisplayAllPeople()
    {
      Console.WriteLine("\n--- ҲАМАИ АЪЗОЁНИ ДОНИШГОҲ (Полиморфизм) ---");
    }
  }
}
