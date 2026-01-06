using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Net;
using Application.vendor;
using Application.Core;
using Domain.Dtos;


namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VendorMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // =========================
        // POST : api/vendormaster
        // =========================
        [HttpPost]
        public async Task<IActionResult> CreateVendor([FromBody] VendorMasterDto dto)
        {
            var result = await _mediator.Send(new VendorMasterCreate.Command
            {
                VendorMasterDto = dto
            });

            return Ok(new
            {
                Result = result,
                StatusCode = (int)HttpStatusCode.OK,
                IsSuccess = true
            });
        }

        // =========================
        // GET : api/vendormaster/all
        // =========================
        [HttpGet("all")]
        public async Task<IActionResult> GetAllVendors()
        {
            var result = await _mediator.Send(new VendorMasterList.Query());

            return Ok(new
            {
                Result = result,
                StatusCode = (int)HttpStatusCode.OK,
                IsSuccess = true
            });
        }

       


       // =========================
// GET : api/vendormaster/pagination
// Example:
// /api/vendormaster/pagination?pageNumber=1&pageSize=10&searchTerm=test
// =========================
[HttpGet("pagination")]
public async Task<IActionResult> GetVendorsWithPagination(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? searchTerm = null)
{
    var result = await _mediator.Send(
        new VendorMasterPaginationAndSearch.Query
        {
            Params = new PagingParams
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                
            }
        });

    return Ok(new
    {
        Result = result,
        StatusCode = (int)HttpStatusCode.OK,
        IsSuccess = true
    });
}
    }

    // =========================
    // Pagination Request DTO
    // =========================
    public class VendorPaginationRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
    }
}
