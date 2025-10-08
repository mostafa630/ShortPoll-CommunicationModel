using System.Collections.Concurrent;
using Microsoft.AspNetCore.Http.HttpResults;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var jobs = new ConcurrentDictionary<Guid, int>();  //job_id : job-progress

app.MapPost("/start-job", () =>
{
    var JobId = Guid.NewGuid();
    jobs[JobId] = 0;

    // Simulate processing the  job
    _ = Task.Run(async () =>
    {
        while (jobs[JobId] < 100)
        {
            await Task.Delay(3000);
            jobs[JobId] += 10;
        }
    });

    // immediately respond wiht job-id
    return Results.Ok(new { JobId });
});

app.MapGet("/job-status/{JobId:guid}", (Guid JobId) =>
{
    if (jobs.TryGetValue(JobId, out int Progress))
    {
        return Results.Ok(new { JobId , Progress });
    }
    else
    {
        return Results.NotFound("Job not Found");
    }
});


app.Run();

