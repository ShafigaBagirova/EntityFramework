// See https://aka.ms/new-console-template for more information
using EntityFramework.Data.Entities;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("ORM-EF");

AppDbContext _context = new ();

//Teacher teacher1 = new ()
//{
//    FirstName = "Shafiga",
//    LastName = "Bagirova",
//    HireDate = new DateTime(2020, 3, 1),
//};
//_context.Teachers.Add(teacher1);
//_context.SaveChanges();
//Console.WriteLine(_context.Entry(teacher1).State);

//Teacher teacher=_context.Teachers.Find(1);
//teacher.LastName="Aliyeva";
//Console.WriteLine(_context.Entry(teacher).State);
//_context.SaveChanges();
//Console.WriteLine(_context.Entry(teacher).State);

#region Add
Teacher teacher2 = new ()
{
    FirstName = "Kamran",
    LastName = "Huseynov",
    HireDate = new DateTime(2021, 5, 10),
};
//_context.Teachers.Add(teacher2);
//_context.SaveChanges();
Teacher teacher3 = new ()
{
    FirstName = "Aysel",
    LastName = "Mammadova",
    HireDate = new DateTime(2019, 8, 15),
};
//_context.Teachers.AddRange(teacher2, teacher3);
//_context.SaveChanges();
Teacher teacher4 = new ()
{
    FirstName = "Elvin",
    LastName = "Ismayilov",
    HireDate = new DateTime(2022, 1, 20),
};
//_context.Entry(teacher4).State=EntityState.Added;
//_context.SaveChanges();
//Teacher teacher5 = new ()
//{
//    FirstName = "Nigar",
//    LastName = "Quliyeva",
//    HireDate = new DateTime(2018, 11, 5),
//};
//_context.Add(teacher5);
//_context.SaveChanges();
#endregion

#region Update
//Teacher teacherToUpdate = _context.Teachers.Find(2);
//teacherToUpdate.LastName = "Huseynova";
//_context.Teachers.Update(teacherToUpdate);
//_context.SaveChanges();
//var modifiedTeacher = new Teacher
//{
//    Id = 2,
//    FirstName = "Aynur",
//    LastName = "Huseynova",
//    HireDate = new DateTime(2019, 8, 15),
//};
//_context.Entry(modifiedTeacher).State = EntityState.Modified;
//_context.Update(modifiedTeacher);
//_context.SaveChanges();
//_context.Teachers.Where(t => t.Id > 2).ExecuteUpdate(t => t.SetProperty(
//    teacher => teacher.LastName, teacher=> "Aliyeva"));
#endregion

#region Delete
//Teacher teacherToDelete = _context.Teachers.Find(3);
//_context.Teachers.Remove(teacherToDelete);
//_context.SaveChanges();
var modifiedTeacher = new Teacher
{
    Id = 2,
    FirstName = "Aynur",
    LastName = "Huseynova",
    HireDate = new DateTime(2019, 8, 15),
};
//_context.Entry(modifiedTeacher).State = EntityState.Deleted;
//_context.SaveChanges();
//_context.Remove(modifiedTeacher);
_context.Teachers.Where(t => t.Id > 0).ExecuteDelete();



#endregion
