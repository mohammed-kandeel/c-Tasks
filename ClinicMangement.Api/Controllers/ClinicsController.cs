using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
namespace ClinicManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
 /*
 1] Tell .NET --> Controller is used for web APIs
 2] automatically validates incoming dtos using validation attributes
 3] return 400 bad request [model is invalid]
 4] require attribute routing [Route] , [HttpGet] ,...
 5] allow clients to send files using multipart/form-data
 */


 /*
 //Define the url for all apis inside this controller
 // baseurl/api/WeatherForecast
 //Usually add api/ before controller name
 */
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class ClinicsController : ControllerBase
{
    private readonly IClinicServices _clinicServices;
    public ClinicsController(IClinicServices clinicServices)
    {
        _clinicServices = clinicServices;
    }
    #region Reponse doc
    //[ProducesResponseType] is a attribute to document the expected response types

    #endregion

    // Get : BaseUrl/api/Clinics
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        => Ok(await _clinicServices.GetAllAsync(ct));

    // Get : BaseUrl/api/Clinics/{{id}}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    //[HttpGet(Name = "Test")] // internal label used to generate links from codel
    public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
    {
        var clinic = await _clinicServices.GetByIdAsync(id, ct);
        return clinic is null ? NotFound() : Ok(clinic);
    }

    //post :  BaseUrl/api/Clinics
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    //[ProducesResponseType<ClinicDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
    {

        var clinic = await _clinicServices.CreateAsync(dto, ct);
        // 201 created
        return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        /*
         ActionName -- > action that can retrieve the created resource
         RouteValues -- > values required to execute the action
         Value -- > the created resource return in the response body
         Status Code --> 201 Created
         */
    }

    // put : BaseUrl/api/Clinics/{{id}}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
        => await _clinicServices.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();


    // PACTH : BaseUrl/api/Clinics/{id}/status
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct)
        => await _clinicServices.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();

    // DELETE : BaseUrl/api/clinics/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await _clinicServices.DeleteAsync(id, ct) ? NoContent() : NotFound();
}


#region Return type of api
/*
--  IActionResult : 
--> repredsent an http response
--> allow the action to return different result types
--> return View() , Ok() , NotFound() 
--> Commonly used in MVC 
--> can also be used in web API

--  ActionResult<T>
--> allows the endpoint to return an object of type T directly
--> or an http response Ok() , BadRequest()
--> Helps swagger to understand the expected response
--> Commonly used in web apis
--> Task<ActionResult<ClinicDto>>

*/
#endregion