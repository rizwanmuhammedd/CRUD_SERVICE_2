public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public EmployeeService()
    {
        // Dummy data
        _employees.Add(new Employee { Id = 1, Name = "John" });
        _employees.Add(new Employee { Id = 2, Name = "Ameen" });
    }

    public List<Employee> GetAll()
    {
        return _employees;
    }

    public Employee? GetById(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee Add(Employee emp)
    {
        _employees.Add(emp);
        return emp;
    }

    public Employee? Update(int id, Employee emp)
    {
        var existing = _employees.FirstOrDefault(e => e.Id == id);
        if (existing == null)
            return null;

        existing.Name = emp.Name;
        return existing;
    }

    public bool Delete(int id)
    {
        var emp = _employees.FirstOrDefault(e => e.Id == id);
        if (emp == null)
            return false;

        _employees.Remove(emp);
        return true;
    }
}
