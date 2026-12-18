using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Linq : is Language Integrated Query
// for handle to data such that array, list, database by using consistent grammy at c# .NET
// grammy that integrated query to c#

public class Student
{
    public string Name;
    public int Age;
    public string Address;

    public override string ToString()
    {
        return $"{Name}({Age}) in {Address}";
    }
}

public class GameProject
{
    public string Name;
    public int Team;
    public string TeamName;

    public override string ToString()
    {
        return $"{Team} Team {TeamName} : {Name}";
    }
}

public class LinqExample : MonoBehaviour
{
    private List<Student> _students = new List<Student>
    {
        new Student { Name = "김철수", Age = 36, Address = "서울" },
        new Student { Name = "정우재", Age = 24, Address = "경기" },
        new Student { Name = "하지호", Age = 32, Address = "인천" },
        new Student { Name = "오나현", Age = 21, Address = "서울" },
        new Student { Name = "김민석", Age = 22, Address = "경기" },
        new Student { Name = "김상곤", Age = 30, Address = "경기" }
    };

    private List<GameProject> _gameProjects = new List<GameProject>()
    {
        new GameProject { Name = "김예찬", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "장준혁", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "심호승", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "임찬영", Team = 1, TeamName = "일망타진" },
        new GameProject { Name = "박욱영", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "김민수", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "박철규", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "홍준순", Team = 2, TeamName = "이판사판" },
        new GameProject { Name = "남경원", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "이양빈", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "정재윤", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "박현서", Team = 3, TeamName = "삼뜨라용마인" },
        new GameProject { Name = "송재현", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "송재욱", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "김문규", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "김호준", Team = 4, TeamName = "사줘참치" },
        new GameProject { Name = "정우재", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "강윤민", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "이혜원", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "김민석", Team = 5, TeamName = "카카오톡" },
        new GameProject { Name = "김상곤", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "성주열", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "오나현", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "정성훈", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "황유찬", Team = 6, TeamName = "육퀴즈" },
        new GameProject { Name = "하지호", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "안광희", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "유승훈", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "조규혁", Team = 7, TeamName = "칠성사이다" },
        new GameProject { Name = "최재원", Team = 7, TeamName = "칠성사이다" }
    };

    private void Start()
    {
        //where is filter
        IEnumerable<Student> ageOver30 = _students.Where(x => x.Age >= 30 && string.Equals(x.Address, "경기"));

        foreach (Student student in ageOver30)
        {
            Debug.Log(student.ToString());
        }

        IEnumerable<string> ageOver30Name = _students
            .Where(student => student.Age >= 30 && string.Equals(student.Address, "경기"))
            .OrderBy(student => student.Age)
            .Select(student => student.Name);
        //method chaining: return self -> concat by using dot

        foreach (string name in ageOver30Name)
        {
            Debug.Log(name);
        }

        IEnumerable<IGrouping<string, Student>> addressGroups = _students.GroupBy(student => student.Address);
        foreach (IGrouping<string, Student> group in addressGroups)
        {
            Debug.Log(group.Key);
            foreach (Student student in group)
            {
                Debug.Log(student);
            }

            Debug.Log("----------------------------");
        }

        Debug.Log(_students.Count(student => student.Age >= 30));
        Debug.Log(_students.Sum(student => student.Age));
        Debug.Log(_students.Average(student => student.Age));
        Debug.Log(_students.Max(student => student.Age));
        Debug.Log(_students.Min(student => student.Age));
    }
}