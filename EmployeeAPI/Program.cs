
using EmployeeAPI.Models;
using EmployeeAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register EmployeeService
builder.Services.AddSingleton<EmployeeService>();

var app = builder.Build();

// Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// GET - All employees
app.MapGet("/api/employees", (EmployeeService service) =>
{
    return Results.Ok(service.GetAll());
});

// GET - Employee by ID
app.MapGet("/api/employees/{id:int}", (int id, EmployeeService service) =>
{
    var employee = service.GetById(id);

    if (employee == null)
        return Results.NotFound("Employee not found");

    return Results.Ok(employee);
});

// POST - Add employee
app.MapPost("/api/employees", (Employee employee, EmployeeService service) =>
{
    bool result = service.Add(employee);

    if (!result)
        return Results.Conflict("Employee ID already exists");

    return Results.Created(
        $"/api/employees/{employee.EmployeeId}",
        employee
    );
});

// PUT - Update employee
app.MapPut("/api/employees/{id:int}", (int id, Employee updatedEmployee, EmployeeService service) =>
{
    bool result = service.Update(id, updatedEmployee);

    if (!result)
        return Results.NotFound("Employee not found");

    return Results.Ok("Employee updated successfully");
});

// DELETE - Delete employee
app.MapDelete("/api/employees/{id:int}", (int id, EmployeeService service) =>
{
    bool result = service.Delete(id);

    if (!result)
        return Results.NotFound("Employee not found");

    return Results.Ok("Employee deleted successfully");
});

app.Run();
