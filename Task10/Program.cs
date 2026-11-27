using System;
using System.Collections.Generic;

// 1. Синфи асосӣ (Base Class)
public class Employee
{
  public string Name { get; set; }
  public decimal BaseSalary { get; set; }

  public Employee(string name, decimal baseSalary)
  {
    Name = name;
    BaseSalary = baseSalary;
  }

  // Методи virtual ба синфҳои фаръӣ иҷозат медиҳад, ки онро тағйир диҳанд (полиморфизм)
  public virtual decimal CalculateSalary()
  {
    return BaseSalary;
  }

  public virtual void ShowInfo()
  {
    Console.WriteLine($"Корманд: {Name} | Маоши ниҳоӣ: {CalculateSalary()} сомонӣ");
  }
}

// 2. Синфи фаръии Developer (Барномасоз)
public class Developer : Employee
{
  public int CompletedProjects { get; set; }
  public decimal BonusPerProject { get; set; }

  // Истифодаи : base(...) барои фиристодани маълумот ба конструктори синфи асосӣ
  public Developer(string name, decimal baseSalary, int completedProjects, decimal bonusPerProject)
      : base(name, baseSalary)
  {
    CompletedProjects = completedProjects;
    BonusPerProject = bonusPerProject;
  }

  // Аз нав навиштани метод (Override): Маоши асосӣ + мукофот барои лоиҳаҳо
  public override decimal CalculateSalary()
  {
    return BaseSalary + (CompletedProjects * BonusPerProject);
  }
}

// 3. Синфи фаръии Manager (Менеҷер)
public class Manager : Employee
{
  public decimal ManagementBonus { get; set; }

  public Manager(string name, decimal baseSalary, decimal managementBonus)
      : base(name, baseSalary)
  {
    ManagementBonus = managementBonus;
  }

  // Аз нав навиштани метод (Override): Маоши асосӣ + иловапулии роҳбарӣ
  public override decimal CalculateSalary()
  {
    return BaseSalary + ManagementBonus;
  }
}

// 4. Синфи фаръии Designer (Дизайнер)
public class Designer : Employee
{
  public int DesignsCount { get; set; }
  public decimal RatePerDesign { get; set; }

  public Designer(string name, decimal baseSalary, int designsCount, decimal ratePerDesign)
      : base(name, baseSalary)
  {
    DesignsCount = designsCount;
    RatePerDesign = ratePerDesign;
  }

  // Аз нав навиштани метод (Override): Маоши асосӣ + ҳаққи кор барои ҳар як дизайн
  public override decimal CalculateSalary()
  {
    return BaseSalary + (DesignsCount * RatePerDesign);
  }
}

// Санҷиши барнома
class Program
{
  static void Main()
  {
    // Полиморфизм: Мо метавонем ҳамаи намуди кормандонро дар як рӯйхати Employee нигоҳ дорем
    List<Employee> employees = new List<Employee>
        {
            new Developer("Сорбон", 5000m, 3, 800m), // 5000 + (3 * 800) = 7400
            new Manager("Мадина", 6000m, 1500m),      // 6000 + 1500 = 7500
            new Designer("Фирӯз", 4000m, 10, 200m) ,   // 4000 + (10 * 200) = 6000
            new Designer("Фирӯз", 4000m, 10, 200m)  ,  // 4000 + (10 * 200) = 6000
            new Designer("Фирӯз", 4000m, 10, 200m)    // 4000 + (10 * 200) = 6000
        };

    Console.WriteLine("Рӯйхати маоши кормандон:\n");

    foreach (Employee emp in employees)
    {
      // Барои ҳар як объект методи CalculateSalary()-и худаш даъват мешавад
      emp.ShowInfo();
    }
  }
}
