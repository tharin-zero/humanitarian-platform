using Api.Security;
using System.Security.Claims;
using Application.DTOs;
using Application.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Api.Controllers;
[ApiController,Authorize,Route("api/volunteers")]
public class VolunteersController:ControllerBase
{
 private readonly VolunteerService _service; public VolunteersController(VolunteerService service)=>_service=service;
 [HttpPost("me/profile")] public async Task<IActionResult> CreateProfile(CreateVolunteerProfileDto dto){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.CreateProfileAsync(dto,id));}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpGet("me/profile")] public async Task<IActionResult> MyProfile(){if(!Actor(out var id))return Unauthorized();try{var x=await _service.GetMyProfileAsync(id);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}}
 [HttpPut("me/profile")] public async Task<IActionResult> UpdateProfile(UpdateVolunteerProfileDto dto){if(!Actor(out var id))return Unauthorized();try{var x=await _service.UpdateMyProfileAsync(dto,id);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpGet] public async Task<IActionResult> List([FromQuery]VolunteerStatus? status){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.GetVolunteersAsync(status,id));}catch(UnauthorizedAccessException){return Forbid();}}
 [HttpPatch("{id:guid}/status"),Authorize(Roles="Admin")] public async Task<IActionResult> SetStatus(Guid id,SetVolunteerStatusDto dto){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.SetStatusAsync(id,dto.Status,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpPost("me/availability")] public async Task<IActionResult> AddAvailability(SetVolunteerAvailabilityDto dto){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.AddAvailabilityAsync(dto,id));}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpDelete("me/availability/{id:guid}")] public async Task<IActionResult> DeleteAvailability(Guid id){if(!Actor(out var actor))return Unauthorized();try{return await _service.DeleteAvailabilityAsync(id,actor)?NoContent():NotFound();}catch(UnauthorizedAccessException){return Forbid();}}
 [HttpGet("assignments")] public async Task<IActionResult> Assignments([FromQuery]Guid? volunteerId,[FromQuery]VolunteerAssignmentStatus? status){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.GetAssignmentsAsync(volunteerId,status,id));}catch(UnauthorizedAccessException){return Forbid();}}
 [HttpPost("{volunteerId:guid}/assignments"),Authorize(Roles="Admin,Coordinator")] public async Task<IActionResult> Assign(Guid volunteerId,CreateVolunteerAssignmentDto dto){if(!Actor(out var actor))return Unauthorized();try{return Ok(await _service.CreateAssignmentAsync(volunteerId,dto,actor));}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpPost("assignments/{id:guid}/accept")] public async Task<IActionResult> Accept(Guid id){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.RespondAsync(id,true,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpPost("assignments/{id:guid}/reject")] public async Task<IActionResult> Reject(Guid id){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.RespondAsync(id,false,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpPost("assignments/{id:guid}/start")] public async Task<IActionResult> Start(Guid id){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.StartAsync(id,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpPost("assignments/{id:guid}/complete")] public async Task<IActionResult> Complete(Guid id,CompleteVolunteerAssignmentDto dto){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.CompleteAsync(id,dto,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpPost("assignments/{id:guid}/verify"),Authorize(Roles="Admin,Coordinator")] public async Task<IActionResult> Verify(Guid id){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.VerifyAsync(id,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 private bool Actor(out Guid id) => User.TryGetUserId(out id);
}
