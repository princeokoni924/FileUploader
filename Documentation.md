

# File Uploader Service (ASP.NET Core)

A production-ready File Uploader API built with ASP.NET Core, featuring:

Cloudinary file upload (single & bulk)

Hangfire background jobs for long-running uploads

DRY-compliant file processing architecture

DTO-based request/response structure

File update & delete operations

Clean architecture & repository/service layers

Supports async media processing and background tasks

 # Features
 ## Single File Upload

Uploads a single file to Cloudinary

Returns fileUrl, publicId

Built-in validation for size and file type

## Bulk File Upload

Handles multiple files at once

Uses Hangfire to process heavy uploads in the background

Returns immediate response:

### { "message": "File is being processed in the background." }

## Update File

# Allows file replacement

## Deletes previous file from Cloudinary

Ensures consistency between API and Cloudinary resources

## Delete File

Deletes file using Cloudinary's publicId

Safe operations with Cloudinary error handling

## Background Processing (Hangfire)

Heavy uploads handled asynchronously

Uses background DTO (UploadFileBackgroundDto) to serialize file into bytes

Avoids IFormFile serialization errors

## DTO-Driven Architecture

Clean request/response models

Prevents exposing internal entities to clients

Ensures controlled data-flow

# Project Structure
FileUploaderService
│
├── FileUploader.Core
│   ├── Contract
│   │   ├── IFileService.cs
│   │   ├── ITaskService.cs
│   │   └── IJwtService.cs
│   ├── Dtos
│   │   ├── SingleFile
│   │   ├── BulkFilesDto
│   │   └── UploadFileBackgroundDto.cs
│   ├── Entities
│   ├── Exceptions
│   ├── ManuelMapping
│   └── InternalJob
│
├── FileUploader.Infrastructure
│   ├── Services
│   │   ├── FileService.cs
│   │   └── BackgroundTask
│   │        ├── TaskService.cs
│   ├── Persistence
│
└── FileUploader.Api
    ├── Controllers
    │   └── FileController.cs
    ├── Program.cs
    ├── appsettings.json
  # Technology Stack
Component	Technology
Backend	ASP.NET Core (.NET 8)
Background Jobs	Hangfire
Media Storage	Cloudinary
Authentication	JWT
Validation	FluentValidation
Storage	Entity Framework Core
Architecture	Clean Architecture + SOLID + DRY
 


Hangfire requires a connection:

"ConnectionStrings": {
  "DefaultConnection": "your-sql-connection"
}



 API Endpoints
Upload Single File
POST /api/files/upload


Body: form-data (IFormFile)

Upload Multiple Files
POST /api/files/bulk-upload

Update File
PUT /api/files/update/{publicId}

Delete File
DELETE /api/files/{publicId}

# How Background Upload Works

Client uploads files

API converts each file → UploadFileBackgroundDto

Hangfire enqueues job

Worker executes:

Uploads to Cloudinary

Saves file record

Client fetches status anytime

 Testing
Single File Update
var fileBytes = File.ReadAllBytes("test.png");
var formFile = new FormFile(new MemoryStream(fileBytes), 0, fileBytes.Length, "file", "test.png");

await _fileService.UpdateFileAsync(publicId, formFile);

 License

This project is licensed under MIT License — free for personal & commercial use.

🙋 Contributing

Pull requests are welcome!
For major changes, create an issue first to discuss your proposal.

⭐ Support the Project

If this project helped you, please star ⭐ the repository!