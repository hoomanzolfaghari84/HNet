using HNet.Social.Application.Posts.Handlers;
using HNet.Social.Application.Profiles.Handlers;
using HNet.Social.Infrastructure;
using Microsoft.Win32;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("Default")!);


// register handlers(can later switch to MediatR)
builder.Services.AddScoped<CreatePostHandler>();
builder.Services.AddScoped<EditPostHandler>();
builder.Services.AddScoped<RequestFollowHandler>();
builder.Services.AddScoped<ApproveFollowHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // app.UseSwagger();
    // app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();

