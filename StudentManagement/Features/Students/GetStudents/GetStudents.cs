using Marten;
using StudentManagement.Features.Students.CreateStudent;
using Wolverine.Http; // Reference the model

namespace StudentManagement.Features.Students.GetStudents;

public static class GetStudentsEndpoint
{
    [WolverineGet("/api/students")]
    public static async Task<IReadOnlyList<Student>> Get(IQuerySession session)
    {
        // Direct query to Postgres via Marten
        return await session.Query<Student>().ToListAsync();
    }
}