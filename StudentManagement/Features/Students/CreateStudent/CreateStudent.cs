using Marten;
using Wolverine.Http;

namespace StudentManagement.Features.Students.CreateStudent;

// 1. The Domain Model (Document)
public record Student(Guid Id, string Name, string Email);

// 2. The Request (Command)
public record CreateStudentRequest(string Name, string Email);

// 3. The Endpoint (Handler)
public static class CreateStudentEndpoint
{
    [WolverinePost("/api/students")] // Automatic Routing
    public static (Student, CreationResponse) Post(CreateStudentRequest request, IDocumentSession session)
    {
        var student = new Student(Guid.NewGuid(), request.Name, request.Email);

        // No need for 'await session.SaveChangesAsync()'
        // Wolverine's [Transactional] policy handles it automatically.
        session.Store(student);

        return (student, new CreationResponse($"/api/students/{student.Id}"));
    }
}