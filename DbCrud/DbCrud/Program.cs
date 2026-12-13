using DbCrud;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Runtime.InteropServices;
using Npgsql.EntityFrameworkCore.PostgreSQL;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

string connectionString = config.GetConnectionString("EduStats")!;

using var connection = new NpgsqlConnection(connectionString);
Console.WriteLine($"[{connectionString}]");
connection.Open();
Console.WriteLine("Подключение успешно!");

var repository = new AdoStudentRepository(connectionString);

// repository.Create("Дима Скрынник", "dima@test.ru", 1, 2025);

foreach (var student in repository.GetAll())
{
    Console.WriteLine($"{student.FullName} <{student.Email}>, год: {student.EnrollmentYear}, активен: {student.IsActive}");
}

repository.UpdateIsActive("gleb@vyatsu.ru", false);

repository.Delete("dima@test.ru");

foreach (var student in repository.GetAll())
{
    Console.WriteLine($"{student.FullName} <{student.Email}>, год: {student.EnrollmentYear}, активен: {student.IsActive}");
}

// === Часть Entity Framework ===
Console.WriteLine("\n--- Entity Framework ---");

var efBuilder = new DbContextOptionsBuilder<EduStatsDbContext>();
efBuilder.UseNpgsql(connectionString);

using var context = new EduStatsDbContext(efBuilder.Options);

Console.WriteLine($"Студентов всего: {context.Students.Count()}");

var activeStudents = context.Students
    .Where(student => student.IsActive)
    .ToList();

foreach (var student in activeStudents)
{
    Console.WriteLine(student.FullName);
}

// === EF: операции записи ===

// CREATE через EF: создаём объект и говорим контексту «добавь».
// Чистим "хвосты" прошлого запуска, чтобы Add не упал на дубликате
var leftover = context.Students.SingleOrDefault(s => s.Email == "eva@ef.ru");
if (leftover is not null)
{
    context.Students.Remove(leftover);
    context.SaveChanges();
}

var newStudent = new Student
{
    FullName = "Ева ЕФова",
    Email = "eva@ef.ru",
    GroupId = 2,
    EnrollmentYear = 2026,
    IsActive = true
};
context.Students.Add(newStudent);
context.SaveChanges(); // вот ТЕПЕРЬ ушло в базу
Console.WriteLine($"Добавили, id уже из базы: {newStudent.Id}");

var gleb = context.Students.Single(s => s.Email == "gleb@vyatsu.ru");
gleb.IsActive = true;
context.SaveChanges();

var eva = context.Students.Single(s => s.Email == "eva@ef.ru");
context.Students.Remove(eva);
context.SaveChanges();

// Проверка: сколько студентов осталось
Console.WriteLine($"Студентов в итоге: {context.Students.Count()}");