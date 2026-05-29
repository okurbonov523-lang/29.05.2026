using linq;

// var employees = new List<Employee>()
// {
//     new Employee { Id = 1, FirstName = "John", LastName = "Doe", Age = 30, Salary = 50000, Experience = 5 },
//     new Employee { Id = 2, FirstName = "Jane", LastName = "Smith", Age = 25, Salary = 60000, Experience = 3 },
//     new Employee { Id = 3, FirstName = "Bob", LastName = "Johnson", Age = 40, Salary = 70000, Experience = 10 },
//     new Employee { Id = 4, FirstName = "Alice", LastName = "Williams", Age = 35, Salary = 55000, Experience = 7 },
//     new Employee { Id = 5, FirstName = "Tom", LastName = "Brown", Age = 28, Salary = 45000, Experience = 4 }
// };

// Task-1
// var salaries = employees.Select((emp => emp.Salary));
// foreach (var salary in salaries)
// {
//     Console.WriteLine(salary);
// }

// // Task-2
// // method syntax
// var nameLongerSixSymbol = employees.Where(emp => emp.FirstName.Length >= 6);
// foreach (var item in nameLongerSixSymbol)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// // query syntax
// var nameLongerSixSymbol2 = from emp in employees
//                             where emp.FirstName.Length >= 6
//                             select emp;
// foreach (var item in nameLongerSixSymbol2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// // Task-3
// // method syntax
// var firstAge = employees.First().Age;

// var employeesOlderThanFirst = employees.Where(emp => emp.Age > firstAge)
//                                 .Select(emp => string.Concat(emp.FirstName, " ", emp.LastName));
// foreach (var item in employeesOlderThanFirst)
// {
//     System.Console.WriteLine(item);
// }

// // query syntax
// var employeesOlderThanFirst2 = from emp in employees
//                                 where emp.Age > firstAge
//                                 select string.Concat(emp.FirstName, " ", emp.LastName);
// foreach (var item in employeesOlderThanFirst2)
// {
//     System.Console.WriteLine(item);
// }

// Task-4
// method syntax
// var employeeWithExperince = employees.Where(emp => emp.Age / 2 == emp.Experience);
// foreach (var item in employeeWithExperince)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// // query syntax
// var employeeWithExperince2 = from emp in employees
//                                 where emp.Age / 2 == emp.Experience
//                                 select emp;
// foreach (var item in employeeWithExperince2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// Task-5
// method syntax
// var employeeWithMaxExperience = employees.OrderByDescending(emp => emp.Age)
//                                             .Where(emp => emp.Salary > 5000)
//                                             .Take(3);
// foreach (var item in employeeWithMaxExperience)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }
// System.Console.WriteLine();

// // query method
// var employeeWithMaxExperience2 = (from emp in employees
//                                     orderby emp.Experience descending
//                                     where emp.Salary > 5000
//                                     select emp).Take(3);
// foreach (var item in employeeWithMaxExperience2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }


// HomeWork

var students = new List<Student>
{
    new Student
    {
        Id = 1, FirstName = "John", LastName = "Doe", Age = 20, Gender = "Male", Status = "Active",
        DateOfStart = new DateTime(2024, 9, 1), DateOfFinish = new DateTime(2025, 6, 15)
    },
    new Student
    {
        Id = 2, FirstName = "Jane", LastName = "Smith", Age = 22, Gender = "Female", Status = "Active",
        DateOfStart = new DateTime(2024, 9, 1), DateOfFinish = new DateTime(2025, 6, 15)
    },
    new Student
    {
        Id = 3, FirstName = "Bob", LastName = "Johnson", Age = 19, Gender = "Male", Status = "InActive",
        DateOfStart = new DateTime(2023, 9, 1), DateOfFinish = new DateTime(2024, 6, 15)
    },
    new Student
    {
        Id = 4, FirstName = "Alice", LastName = "Williams", Age = 21, Gender = "Female", Status = "Active",
        DateOfStart = new DateTime(2024, 9, 1), DateOfFinish = new DateTime(2025, 6, 15)
    },
    new Student
    {
        Id = 5, FirstName = "Tom", LastName = "Brown", Age = 23, Gender = "Male", Status = "InActive",
        DateOfStart = new DateTime(2024, 9, 1), DateOfFinish = new DateTime(2024, 12, 20)
    }
};
// 1 method syntax
// var maleStudents = students.Where(s => s.Gender == "Male");
// foreach (var male in maleStudents)
// {
//     Console.WriteLine(male.FirstName + " " + male.LastName);
// }
//
// // 1 query sintax
// var maleStudents2 =
//     from s in students
//     where(s.Gender == "Male")
//     select s;
// foreach (var male in maleStudents2)
// {
//     Console.WriteLine(male.FirstName + " " + male.LastName);
// }
//
// // 2 method syntax
// var IsAnActiveStudents = students.Where(x => x.Status == "InActive");
// foreach (var InActive in IsAnActiveStudents)
// {
//     Console.WriteLine(InActive.FirstName + " " + InActive.LastName);
// }
//
// // 2 Query Syntax
// var IsAnInactiveStudents =
//     from s in students
//     where s.Status == "InActive"
//     select s;
// foreach (var Inactive in IsAnInactiveStudents)
// {
//     Console.WriteLine(Inactive.FirstName + " " + Inactive.LastName);
// }

// 3 Method Syntax
// var AgeReturn = students.Where(s=> DateTime.Now.Year - s.Age > 2000);
// foreach (var student in AgeReturn)
// {
//     Console.WriteLine(student.FirstName + " " + student.LastName);
// }

// 3 Query Syntax
// var agereturnsStudents = 
//     from s in students
//     where DateTime.Now.Year - s.Age > 2000
//     select s;
// foreach (var item in students)
// {
//     Console.WriteLine(item.FirstName + " " + item.LastName);
// }


// // 4
// var StudentAgeAdult = students.Where(s=> s.Age > 20 &&  s.Status == "Active");
// foreach (var item in StudentAgeAdult)
// {
//     Console.WriteLine(item.FirstName + " " + item.LastName);
// }

// 4 (2)
// var studentAgeAdult =
//     from s in students
//     where s.Age > 20 && s.Status == "Active"
//     select s;
// foreach (var item in studentAgeAdult)
// {
//     Console.WriteLine(item.FirstName + " " + item.LastName);
// }

// 5 (1)
// var currentYear = DateTime.Now.Year;
// var StartedAt16 = students.Where(s=>(s.Age-(currentYear - s.DateOfStart.Year))==16);
// foreach (var item in StartedAt16)
// {
//     Console.WriteLine(item.FirstName + " " + item.LastName);
// }

// 5 (2)
// var currentYear = DateTime.Now.Year;
// var StartedAt16 = 
//     from s in students
//         .Where(s=>(s.Age-(currentYear - s.DateOfStart.Year))==16)
//         select s;
// foreach (var item in StartedAt16)
// {
//     Console.WriteLine(item.FirstName  + " " + item.LastName);
// }

// 6 (1)
// var StudentAdult = students.Where(s => (s.Age - (DateTime.Now.Year - s.DateOfStart.Year) >= 18));
// foreach (var item in StudentAdult)
// {
//     Console.WriteLine(item.FirstName + " " + item.LastName);
// }


// 6(2)
// var StudentAdult =
//     from s in students
//         .Where(s => (s.Age - (DateTime.Now.Year - s.DateOfStart.Year)) >= 18)
//     select s;
// foreach (var item in StudentAdult)
// {
//     Console.WriteLine(item.FirstName + " " + item.LastName);
// }

// var employees = new List<Employee>()
// {
//     new Employee { Id = 1, FirstName = "John", LastName = "Doe", Age = 30, Salary = 50000, Experience = 5 },
//     new Employee { Id = 2, FirstName = "Jane", LastName = "Smith", Age = 25, Salary = 60000, Experience = 3 },
//     new Employee { Id = 3, FirstName = "Bob", LastName = "Johnson", Age = 40, Salary = 70000, Experience = 10 },
//     new Employee { Id = 4, FirstName = "Alice", LastName = "Williams", Age = 35, Salary = 55000, Experience = 7 },
//     new Employee { Id = 5, FirstName = "Tom", LastName = "Brown", Age = 28, Salary = 45000, Experience = 4 }
// };

// // Task-1
// // method syntax
// var salaries = employees.Select(emp => emp.Salary);
// foreach (var item in salaries)
// {
//     System.Console.WriteLine(item);
// }

// // query syntax
// var salaries2 = from emp in employees
//                 select emp.Salary;
// foreach (var item in salaries2)
// {
//     System.Console.WriteLine(item);
// }

// // Task-2
// // method syntax
// var nameLongerSixSymbol = employees.Where(emp => emp.FirstName.Length >= 6);
// foreach (var item in nameLongerSixSymbol)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// // query syntax
// var nameLongerSixSymbol2 = from emp in employees
//                             where emp.FirstName.Length >= 6
//                             select emp;
// foreach (var item in nameLongerSixSymbol2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// // Task-3
// // method syntax
// var firstAge = employees.First().Age;

// var employeesOlderThanFirst = employees.Where(emp => emp.Age > firstAge)
//                                 .Select(emp => string.Concat(emp.FirstName, " ", emp.LastName));
// foreach (var item in employeesOlderThanFirst)
// {
//     System.Console.WriteLine(item);
// }

// // query syntax
// var employeesOlderThanFirst2 = from emp in employees
//                                 where emp.Age > firstAge
//                                 select string.Concat(emp.FirstName, " ", emp.LastName);
// foreach (var item in employeesOlderThanFirst2)
// {
//     System.Console.WriteLine(item);
// }

// Task-4
// method syntax
// var employeeWithExperince = employees.Where(emp => emp.Age / 2 == emp.Experience);
// foreach (var item in employeeWithExperince)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// // query syntax
// var employeeWithExperince2 = from emp in employees
//                                 where emp.Age / 2 == emp.Experience
//                                 select emp;
// foreach (var item in employeeWithExperince2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// Task-5
// method syntax
// var employeeWithMaxExperience = employees.OrderByDescending(emp => emp.Age)
//                                             .Where(emp => emp.Salary > 5000)
//                                             .Take(3);
// foreach (var item in employeeWithMaxExperience)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }
// System.Console.WriteLine();

// // query method
// var employeeWithMaxExperience2 = (from emp in employees
//                                     orderby emp.Experience descending
//                                     where emp.Salary > 5000
//                                     select emp).Take(3);
// foreach (var item in employeeWithMaxExperience2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Experience} {item.Salary}");
// }

// Hometask

using System.Security.Cryptography;

List<Student> students = new List<Student>
{
    new Student
    {
        Id = 1,
        FirstName = "Usmon",
        LastName = "Gaziev",
        Age = 18,
        Gender = "Male",
        Status = "Active",
        DateOfStart = new DateTime(2025, 1, 10),
        DateOfFinish = new DateTime(2025, 6, 10)
    },

    new Student
    {
        Id = 2,
        FirstName = "Ali",
        LastName = "Karimov",
        Age = 20,
        Gender = "Male",
        Status = "Active",
        DateOfStart = new DateTime(2025, 2, 1),
        DateOfFinish = new DateTime(2025, 7, 1)
    },

    new Student
    {
        Id = 3,
        FirstName = "Madina",
        LastName = "Rahimova",
        Age = 19,
        Gender = "Female",
        Status = "Inactive",
        DateOfStart = new DateTime(2024, 9, 15),
        DateOfFinish = new DateTime(2025, 3, 15)
    },

    new Student
    {
        Id = 4,
        FirstName = "Zafar",
        LastName = "Saidov",
        Age = 22,
        Gender = "Male",
        Status = "Active",
        DateOfStart = new DateTime(2025, 1, 5),
        DateOfFinish = new DateTime(2025, 8, 5)
    },

    new Student
    {
        Id = 5,
        FirstName = "Nilufar",
        LastName = "Ashurova",
        Age = 17,
        Gender = "Female",
        Status = "Active",
        DateOfStart = new DateTime(2025, 3, 12),
        DateOfFinish = new DateTime(2025, 9, 12)
    },

    new Student
    {
        Id = 6,
        FirstName = "Rustam",
        LastName = "Hakimov",
        Age = 21,
        Gender = "Male",
        Status = "Inactive",
        DateOfStart = new DateTime(2024, 10, 20),
        DateOfFinish = new DateTime(2025, 4, 20)
    },

    new Student
    {
        Id = 7,
        FirstName = "Shabnam",
        LastName = "Yusufova",
        Age = 18,
        Gender = "Female",
        Status = "Active",
        DateOfStart = new DateTime(2025, 1, 25),
        DateOfFinish = new DateTime(2025, 7, 25)
    },

    new Student
    {
        Id = 8,
        FirstName = "Firdavs",
        LastName = "Nazarov",
        Age = 23,
        Gender = "Male",
        Status = "Graduated",
        DateOfStart = new DateTime(2024, 1, 10),
        DateOfFinish = new DateTime(2025, 1, 10)
    },

    new Student
    {
        Id = 9,
        FirstName = "Malika",
        LastName = "Qodirova",
        Age = 20,
        Gender = "Female",
        Status = "Active",
        DateOfStart = new DateTime(2025, 4, 1),
        DateOfFinish = new DateTime(2025, 10, 1)
    },

    new Student
    {
        Id = 10,
        FirstName = "Jasur",
        LastName = "Toshmatov",
        Age = 19,
        Gender = "Male",
        Status = "Inactive",
        DateOfStart = new DateTime(2024, 11, 11),
        DateOfFinish = new DateTime(2025, 5, 11)
    }
};

// // 1
// // method syntax
// var maleStudents = students.Where(std => std.Gender == "Male");
// foreach (var item in maleStudents)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }
// System.Console.WriteLine();

// var maleStudents2 = from std in students
//                     where std.Gender == "Male"
//                     select std;
// foreach (var item in maleStudents2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 2
// // method syntax
// var inActiveStudents = students.Where(std => std.Status == "Inactive");
// foreach (var item in inActiveStudents)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }
// System.Console.WriteLine();

// // query syntax
// var inActiveStudents2 = from std in students
//                         where std.Status == "Inactive"
//                         select std;
// foreach (var item in inActiveStudents2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 3
// // method syntax
// var studentOverAge = students.Where(std => DateTime.Now.Year - std.Age > 2000);
// foreach (var item in studentOverAge)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }
// System.Console.WriteLine();

// // query syntax
// var studentOverAge2 = from std in students
//                         where DateTime.Now.Year - std.Age > 2000
//                         select std;
// foreach (var item in studentOverAge2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 4
// // method syntax
// var activeStudentsOverTwenty = students.Where(std => std.Age > 20 && std.Status == "Active");
// foreach (var item in activeStudentsOverTwenty)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }
// System.Console.WriteLine();

// // query syntax
// var activeStudentsOverTwenty2 = from std in students
//                                 where std.Age > 20 &&
//                                 std.Status == "Active"
//                                 select std;
// foreach (var item in activeStudentsOverTwenty2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 5
// // method syntax
// var studentStartedAt16 = students.Where(std => std.DateOfStart.Year - (DateTime.Now.Year - std.Age) == 16);
// foreach (var item in studentStartedAt16)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }
// System.Console.WriteLine();

// // query syntax
// var studentStartedAt162 = from std in students
//                             where std.DateOfStart.Year - (DateTime.Now.Year - std.Age) == 16
//                             select std;
// foreach (var item in studentStartedAt162)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 6
// // method syntax
// var studentStartedAt18 = students.Where(std => std.DateOfStart.Year - (DateTime.Now.Year - std.Age) >= 18);
// foreach (var item in studentStartedAt18)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }
// System.Console.WriteLine();

// // query syntax
// var studentStartedAt182 = from std in students
//                             where std.DateOfStart.Year - (DateTime.Now.Year - std.Age) >= 18
//                             select std;
// foreach (var item in studentStartedAt182)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 7
// // method syntax
// var studentsWithNameAOrI = students.Where(static std => std.FirstName.StartsWith('A') || std.FirstName.StartsWith('I'));
// foreach (var item in studentsWithNameAOrI)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // query syntax
// var studentsWithNameAOrI2 = from std in students
//                             where std.FirstName.StartsWith('A') || std.LastName.StartsWith('I')
//                             select std;
// foreach (var item in studentsWithNameAOrI2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 8
// // method syntax
// var OneLetterInFirstnameAndLastName = students.Where(std => std.FirstName[0] == std.LastName[0]);
// foreach (var item in OneLetterInFirstnameAndLastName)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // query method
// var OneLetterInFirstnameAndLastName2 = from std in students
//                                         where std.FirstName[0] == std.LastName[0]
//                                         select std;
// foreach (var item in OneLetterInFirstnameAndLastName2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // 9
// // method syntax
// var studentsWillBecomeAdultDuringStudy = students.Where(std => (std.DateOfFinish.Year - std.DateOfStart.Year) + std.Age == 18);
// foreach (var item in studentsWillBecomeAdultDuringStudy)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// // query syntax
// var studentsWillBecomeAdultDuringStudy2 = from std in students
//                                             where (std.DateOfFinish.Year - std.DateOfStart.Year) + std.Age == 18
//                                             select std;
// foreach (var item in studentsWillBecomeAdultDuringStudy2)
// {
//     System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
// }

// 10
// method syntax
var studentNotFemale = students.Where(std => std.Gender != "Female" &&
                                        std.Status == "Active" &&
                                        std.DateOfFinish.Year - std.DateOfStart.Year > 2 &&
                                        std.Age < 16);
foreach (var item in studentNotFemale)
{
    System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
}

// query syntax
var studentNotFemale2 = from std in students
                        where std.Gender != "Female" &&
                                std.Status == "Active" &&
                                std.DateOfFinish.Year - std.DateOfStart.Year > 2 &&
                                std.Age < 16
                                select std;
foreach (var item in studentNotFemale2)
{
    System.Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Age} {item.Status}");
}