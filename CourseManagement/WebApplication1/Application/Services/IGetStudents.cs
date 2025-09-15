using System.Data;
using Dapper;

namespace Application.Services;

public interface IGetStudents
{
    Task<List<GetStudent>> GetStudentsTask();
}

public class GetStudent
{
    public string FullName { get; set; }
    public string GroupName { get; set; }
    public string Title { get; set; }
}

public class GetStudents : IGetStudents
{
    private readonly IDbConnection _connection;

    public GetStudents(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<List<GetStudent>> GetStudentsTask()
    {
        var sql = """
                      SELECT 
                          s.FullName AS FullName,
                          g.GroupName AS GroupName,
                          c.Title AS Title
                      FROM Students s
                      JOIN StudentGroups sg ON s.Id = sg.StudentId
                      JOIN Groups g ON g.Id = sg.GroupId
                      JOIN Courses c ON g.CourseId = c.Id;
                  """;

        var result = await _connection.QueryAsync<GetStudent>(sql);
        return result.ToList();
    }
}