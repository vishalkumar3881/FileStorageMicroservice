using Microsoft.AspNetCore.Mvc;
using FileService.Infrastructure.Data;
using FileService.Application.Interfaces;
using FileService.Domain.Entities;
using FileService.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;


namespace FileService.API.Controllers;


[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly FileDbContext _context;
    private readonly IFileStorage _storage;

    public FilesController(FileDbContext context, IFileStorage storage)
    {
        _context = context;
        _storage = storage;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Invalid file.");

        var extension = Path.GetExtension(file.FileName).ToLower();
        var uniqueFileName = Guid.NewGuid() + extension;

        using var stream = file.OpenReadStream();
        await _storage.UploadAsync(stream, uniqueFileName, file.ContentType);

        var metadata = new FileMetaData
        {
            Id = Guid.NewGuid(),
            FileName = uniqueFileName,
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            StorageType = "Local",
            UploadedBy = "System",
            UploadedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Files.Add(metadata);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.SuccessResponse(new
        {
            metadata.Id,
            metadata.OriginalFileName,
            metadata.FileSize,
            metadata.UploadedAt
        }));

    }

    [HttpGet("download/{id}")]
    public async Task<IActionResult> Download(Guid id)
    {
        var file = await _context.Files.FindAsync(id);

        if (file == null || file.IsDeleted)
            return NotFound("File not found.");

        var stream = await _storage.DownloadAsync(file.FileName);

        return File(stream, file.ContentType, file.OriginalFileName);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var file = await _context.Files.FindAsync(id);

        if (file == null || file.IsDeleted)
            return NotFound("File not found.");

        file.IsDeleted = true;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<string>.SuccessResponse(null, "File marked as deleted."));

    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login()
    {
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("ThisIsSuperSecretKeyForJwt1234567890!");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return Ok(new { token = tokenString });
    }


}
