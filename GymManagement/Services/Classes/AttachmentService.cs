using GymManagement.Services.Interfaces;
using System.Net.Mime;
namespace GymManagement.Services.Classes;

public class AttachmentService : IAttachmentService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".png", ".jpeg"];
    private readonly ILogger<AttachmentService> _logger;
    private readonly IWebHostEnvironment _environment;

    public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }
    public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
    {
        
        // 1] Validate uploaded file [exits , readable , not empty , not greater than 5MB]
        if (fileStream is null || !fileStream.CanRead) return null!;
        if (fileStream.Length == 0) return null!;
        if (fileStream.Length > MaxFileSize)
        {
            _logger.LogWarning($"Reject upload -> file too large : {fileStream.Length} bytes");
            return null!;
        }

        // 2] validate Extension
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
        {
            _logger.LogWarning($"Reject upload -> file extension not allowed: {extension}");
            return null!;
        }

        // 3] prepare the upload folder
        // get the folder path and create it if it does not exist
        var uploadFolder = Path.Combine(_environment.ContentRootPath, folderName);
        Directory.CreateDirectory(uploadFolder);

        // 4] generate unique file name
        var storedFileName = $"{Guid.NewGuid()}{extension}";


        // 5] generate full path [folderPath + FileName]
        var filePath = Path.Combine(uploadFolder, storedFileName);

        // 6] open stream and save uploaded folder in server
        try
        {
            await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            /*
            FileMode :
            CreateNew -- > Create a new file , throw an ex if it already exists
            Create -- > Create a new file or overwrite on existing file
            Open -- > Open an existing file , throw an ex if it doesn't exist
            OpenOrCreate -- > Open an existing file , create if it doesn't exist
            Truncate -- > Open an existing file and clear its content [Length = 0]
            Append -- > Open an existing file and write at the end , create if it doesn't exits

            File Access:
            Read > Allow reading from the file only
            Write -- > Allow writing to the file only
            ReadWrite -- > Allow both read and write to the file

            FileShare :
            None -- > Prevents other process from reading or writing while the file is open
            Read -- > Allow other processes to read the file
            Write -- > Allow other processes to write to the file
            */

            //fileStream -- > source stream [read data from]
            //fs -- > destination stream [write data in]
            await fileStream.CopyToAsync(fs, ct);

            //6] Return the generated file name to store in the database
            return storedFileName;
        }
        catch (Exception e)
        {
            _logger.LogError($"Failed to upload the file {fileName}");
            return null!;
        }
    }
    public bool Delete(string fileName, string folderName)
    {
        if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;
        try
        {
            var folderPath = Path.Combine(_environment.ContentRootPath, folderName);
            var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));

            if (!Path.Exists(fullPath)) return false;

            File.Delete(fullPath);
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Failed to delete the file : {fileName}");
            return false;
        }
    }
    public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
    {
        if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
       
        var folderPath = Path.Combine(_environment.ContentRootPath, folderName);
        var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));
        
        if (!Path.Exists(fullPath)) return null;

        var extension = Path.GetExtension(fullPath).ToLowerInvariant();

        var contentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpej",
            ".png" => "image/png",
            _=>"application/octet-stream" //unknown binary file
        };

        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return (stream, contentType);
    }


   
}
