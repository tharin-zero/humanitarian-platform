using System.Security.Claims;
using Application.DTOs;
using Application.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Api.Controllers;
[ApiController,Authorize,Route("api")]
public class DonationsController:ControllerBase
{
 private readonly DonationService _service;
 public DonationsController(DonationService service)=>_service=service;
 private bool Actor(out Guid id){id=Guid.Empty;var c=User.FindFirstValue(ClaimTypes.NameIdentifier)??User.FindFirstValue("sub");return Guid.TryParse(c,out id);}
 [HttpPost("donors/me/profile")]
 public async Task<IActionResult> CreateDonor(CreateDonorDto dto){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.CreateDonorAsync(dto,id));}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpGet("donors")]
 public async Task<IActionResult> Donors(){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.GetDonorsAsync(id));}catch(UnauthorizedAccessException){return Forbid();}}
 [HttpPost("donation-campaigns"),Authorize(Roles="Admin,Coordinator")]
 public async Task<IActionResult> CreateCampaign(CreateDonationCampaignDto dto){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.CreateCampaignAsync(dto,id));}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpGet("donation-campaigns")]
 public async Task<IActionResult> Campaigns()=>Ok(await _service.GetCampaignsAsync());
 [HttpPatch("donation-campaigns/{id:guid}/status"),Authorize(Roles="Admin,Coordinator")]
 public async Task<IActionResult> CampaignStatus(Guid id,UpdateDonationCampaignStatusDto dto){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.SetCampaignStatusAsync(id,dto.Status,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpPost("donations")]
 public async Task<IActionResult> RecordDonation(CreateDonationDto dto){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.RecordDonationAsync(dto,id));}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpGet("donations")]
 public async Task<IActionResult> Donations([FromQuery]Guid? donorId,[FromQuery]Guid? campaignId,[FromQuery]DonationStatus? status){if(!Actor(out var id))return Unauthorized();try{return Ok(await _service.GetDonationsAsync(donorId,campaignId,status,id));}catch(UnauthorizedAccessException){return Forbid();}}
 [HttpPatch("donations/{id:guid}/status"),Authorize(Roles="Admin,Coordinator")]
 public async Task<IActionResult> DonationStatus(Guid id,SetDonationStatusDto dto){if(!Actor(out var actor))return Unauthorized();try{var x=await _service.SetDonationStatusAsync(id,dto.Status,actor);return x==null?NotFound():Ok(x);}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
 [HttpPost("donations/{id:guid}/allocations"),Authorize(Roles="Admin,Coordinator")]
 public async Task<IActionResult> Allocate(Guid id,AllocateDonationDto dto){if(!Actor(out var actor))return Unauthorized();try{return Ok(await _service.AllocateAsync(id,dto,actor));}catch(UnauthorizedAccessException){return Forbid();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}catch(InvalidOperationException e){return Conflict(new{message=e.Message});}}
}
