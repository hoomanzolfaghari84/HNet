# HNet

A project showcasing my skills in .NET and Backend Development. This is a big project and it is designed
to showcase differen skills so there might be some complexities that are not always required by every project.
But this code-base is applicable to most industry standard applications and is not just a learning experience.

## Solution Structure

HNet <br>
|---- Auth: API <br>
|---- FileStorage: API + Contracts <br>
|---- Social: API + Application + Domain + Infrastructure + Contracts <br>
|---- Front-end: BlazorApp + BlazorApp.Client <br>

The `Auth` project is my identity service which authenticats and defines base users. This is a broad definition of user including Members, Admin, Other HNet Services, any entity able to call APIs and provide inputs.

The `FileStorage` project is responsible for managing and handling unstructured data and downloading and uploading. It provides SignedUrl for download and upload.

The `Social` project is a big project (not a _micro_-service), and handles the social application as part of the HNet super app. It has Chat, Post, Profile and other features.

The Front-end is created with Blazor both to showcase more .NET skills and expertise, which is the main purpose of this repository, but also to make development easier. Most actual apps use Node.js based front-ends but this is more conveniet for a .NET backend project.
