using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Web.Api.Controllers;

[ApiController]
public class ApiBaseController : ControllerBase
{
    private IMediator _mediator = null!;
    protected IMediator mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>()!;
    
    private IConfiguration _configuration = null!;
    protected IConfiguration configuration => _configuration ??= HttpContext.RequestServices.GetService<IConfiguration>()!;
}