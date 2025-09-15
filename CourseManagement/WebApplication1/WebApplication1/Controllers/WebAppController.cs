using Microsoft.AspNetCore.Mvc;
using Application.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WebAppController : ControllerBase
{
    private readonly IGetStudents _getStudents;
    private readonly IGetPayments _getPayments;

    public WebAppController(IGetStudents getStudents, IGetPayments getPayments)
    {
        _getStudents = getStudents;
        _getPayments = getPayments;
    }

    [HttpGet("students")]
    public async Task<List<GetStudent>> GetStudents()
    {
        var students = await _getStudents.GetStudentsTask();
        return students;
    }

    [HttpGet("payments")]
    public async Task<List<GetPayment>> GetPayments()
    {
        var payments = await _getPayments.GetPaymentsTask();
        return payments;
    }
}