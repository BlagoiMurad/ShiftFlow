using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ShiftFlow.Data;
using ShiftFlow.Data.Entities;

namespace ShiftFlow.Tests;

/// <summary>
/// Тестова база данни: SQLite в паметта. Всеки тест получава нова, празна база
/// с един отдел и двама служители, така че тестовете не си влияят.
/// </summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;
    public ApplicationDbContext Db { get; }
    public Department Department { get; }
    public Employee Ivan { get; }
    public Employee Maria { get; }

    /// <summary>Събитията, които услугите са изпратили към опашката.</summary>
    public FakeMessagePublisher Messages { get; } = new();

    public TestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options;
        Db = new ApplicationDbContext(options);
        Db.Database.EnsureCreated();

        Department = new Department { Name = "Магазин", MinStaffPerShift = 2 };
        Db.Departments.Add(Department);
        Ivan = AddEmployee("ivan@test.bg", "Иван", "Петров");
        Maria = AddEmployee("maria@test.bg", "Мария", "Георгиева");
        Db.SaveChanges();
    }

    private Employee AddEmployee(string email, string first, string last)
    {
        var e = new Employee
        {
            UserName = email, Email = email, FirstName = first, LastName = last,
            Department = Department, IsActive = true
        };
        Db.Users.Add(e);
        return e;
    }

    /// <summary>Нова смяна за служителя: начало и продължителност в часове.</summary>
    public Shift ShiftFor(Employee employee, DateTime start, int hours) => new()
    {
        EmployeeId = employee.Id,
        DepartmentId = Department.Id,
        Start = start,
        End = start.AddHours(hours)
    };

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
