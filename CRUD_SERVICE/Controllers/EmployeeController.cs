using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var emp = _service.GetById(id);
        if (emp == null) return NotFound();
        return Ok(emp);
    }

    [HttpPost]
    public IActionResult Add(Employee employee)
    {
        var result = _service.Add(employee);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Employee employee)
    {
        var updated = _service.Update(id, employee);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var result = _service.Delete(id);
        if (!result) return NotFound();
        return Ok("Deleted Successfully");
    }
}
