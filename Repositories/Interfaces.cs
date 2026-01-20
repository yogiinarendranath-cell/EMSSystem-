// Repositories/Interfaces.cs
namespace EMS.Repositories
{
    public interface IEmployeeRepository { }
    public interface IDepartmentRepository { }
    public interface IAttendanceRepository { }
    public interface IPayrollRepository { }
    public interface IUnitOfWork { }
}

// Repositories/Implementations.cs
namespace EMS.Repositories
{
    public class EmployeeRepository : IEmployeeRepository { }
    public class DepartmentRepository : IDepartmentRepository { }
    public class AttendanceRepository : IAttendanceRepository { }
    public class PayrollRepository : IPayrollRepository { }
    public class UnitOfWork : IUnitOfWork { }
}