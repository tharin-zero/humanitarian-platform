using Api.Security;
using System.Security.Claims;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/requests/{requestId:guid}/evidence")]
[Authorize]
public class RequestEvidenceController : ControllerBase
{
    private const long MaxFileSize = 10 * 1024 * 1024;
    private static readonly Dictionary<string, string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = "application/pdf", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".png"] = "image/png"
    };
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _environment;
    public RequestEvidenceController(AppDbContext db, IWebHostEnvironment environment) { _db = db; _environment = environment; }

    [HttpPost]
    [RequestSizeLimit(MaxFileSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize)]
    public async Task<IActionResult> Upload(Guid requestId, IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest(new { message = "Select a non-empty file." });
        if (file.Length > MaxFileSize) return BadRequest(new { message = "Maximum file size is 10 MB." });
        var extension = Path.GetExtension(file.FileName);
        if (!AllowedTypes.TryGetValue(extension, out var contentType)) return BadRequest(new { message = "Only PDF, JPG and PNG files are allowed." });
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var request = await _db.AssistanceRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == requestId, ct);
        if (request is null) return NotFound();
        var isPrivileged = User.IsInRole(nameof(UserRole.Admin)) || User.IsInRole(nameof(UserRole.Coordinator));
        if (!isPrivileged && request.RequestedByUserId != userId.Value) return Forbid();
        if (!await HasValidSignature(file, extension, ct)) return BadRequest(new { message = "The file content does not match its extension." });

        var folder = Path.Combine(_environment.ContentRootPath, "App_Data", "Evidence");
        Directory.CreateDirectory(folder);
        var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, storedName);
        try
        {
            await using (var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                await file.CopyToAsync(output, ct);
            var record = new RequestEvidenceFile { Id = Guid.NewGuid(), AssistanceRequestId = requestId, UploadedByUserId = userId.Value, OriginalFileName = Path.GetFileName(file.FileName), StoredFileName = storedName, ContentType = contentType, SizeBytes = file.Length };
            _db.RequestEvidenceFiles.Add(record);
            await _db.SaveChangesAsync(ct);
            return CreatedAtAction(nameof(List), new { requestId }, new { record.Id, record.OriginalFileName, record.ContentType, record.SizeBytes, record.UploadedAt });
        }
        catch
        {
            if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid requestId, CancellationToken ct)
    {
        var request = await _db.AssistanceRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == requestId, ct);
        if (request is null) return NotFound();
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        if (!User.IsInRole(nameof(UserRole.Admin)) && !User.IsInRole(nameof(UserRole.Coordinator)) && request.RequestedByUserId != userId.Value) return Forbid();
        var files = await _db.RequestEvidenceFiles.AsNoTracking().Where(x => x.AssistanceRequestId == requestId)
            .OrderByDescending(x => x.UploadedAt).Select(x => new { x.Id, x.OriginalFileName, x.ContentType, x.SizeBytes, x.UploadedAt }).ToListAsync(ct);
        return Ok(files);
    }

    [HttpGet("{fileId:guid}/download")]
    public async Task<IActionResult> Download(Guid requestId, Guid fileId, CancellationToken ct)
    {
        var record = await _db.RequestEvidenceFiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == fileId && x.AssistanceRequestId == requestId, ct);
        if (record is null) return NotFound();
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var requestOwnerId = await _db.AssistanceRequests.Where(x => x.Id == requestId).Select(x => (Guid?)x.RequestedByUserId).FirstOrDefaultAsync(ct);
        if (requestOwnerId is null) return NotFound();
        if (!User.IsInRole(nameof(UserRole.Admin)) && !User.IsInRole(nameof(UserRole.Coordinator)) && requestOwnerId != userId) return Forbid();
        var path = Path.Combine(_environment.ContentRootPath, "App_Data", "Evidence", record.StoredFileName);
        if (!System.IO.File.Exists(path)) return NotFound();
        return PhysicalFile(path, record.ContentType, record.OriginalFileName);
    }

    private Guid? GetUserId() => User.TryGetUserId(out var id) ? id : null;

    private static async Task<bool> HasValidSignature(IFormFile file, string extension, CancellationToken ct)
    {
        var header = new byte[8];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length), ct);
        if (extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase)) return read >= 5 && header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46 && header[4] == 0x2D;
        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase)) return read == 8 && header.SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        return read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
    }
}
