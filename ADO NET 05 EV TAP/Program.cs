Console.WriteLine();
using AcademyContext db = new();

Student student = new()
{
    FirstName = "ibadullah",
    LastName = "huseynzade",
};

db.Students.Add(student);
db.SaveChanges();