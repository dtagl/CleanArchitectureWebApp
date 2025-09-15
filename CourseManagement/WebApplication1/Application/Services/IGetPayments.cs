using Dapper;
using System.Data;

namespace Application.Services;

public interface IGetPayments
{
    Task<List<GetPayment>> GetPaymentsTask();
}

public class GetPayment
{
    public string StudentName { get; set; }
    public string GroupName { get; set; }
    public string Title { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }    
}

public class GetPayments : IGetPayments
{
    private readonly IDbConnection _connection;

    public GetPayments(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<List<GetPayment>> GetPaymentsTask()
    {
        var sql = """
                      SELECT 
                          s.FullName AS StudentName,
                          g.GroupName,
                          c.Title,
                          p.Amount,
                          p.PaidAt
                      FROM Students s
                      JOIN StudentGroups sg ON s.Id = sg.StudentId
                      JOIN Groups g ON g.Id = sg.GroupId
                      JOIN Courses c ON g.CourseId = c.Id
                      JOIN Payments p ON p.StudentGroupId = sg.Id;
                  """;

        var result = await _connection.QueryAsync<GetPayment>(sql);
        return result.ToList();
    }
}