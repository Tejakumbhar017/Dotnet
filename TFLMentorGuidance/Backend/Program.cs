
using MentorGuidanceAPI.Models;
using MentorGuidanceAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Register service
builder.Services.AddSingleton<MentorAssignmentService>();

// Configure CORS for React
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5174",
                "http://localhost:5173"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Enable CORS
app.UseCors("ReactPolicy");

// GET: Active students
app.MapGet("/api/students/active",
    (MentorAssignmentService service) =>
{
    return Results.Ok(service.GetStudents());
});

// GET: Active mentors
app.MapGet("/api/mentors/active",
    (MentorAssignmentService service) =>
{
    return Results.Ok(service.GetMentors());
});

// GET: Assignment history
app.MapGet("/api/mentor-assignments",
    (MentorAssignmentService service) =>
{
    return Results.Ok(service.GetAssignments());
});

// POST: Assign primary mentor
app.MapPost("/api/mentor-assignments/primary",
    (AssignRequest request, MentorAssignmentService service) =>
{
    string result = service.AssignMentor(request);

    if (result.Contains("not active"))
    {
        return Results.BadRequest(new { message = result });
    }

    if (result.Contains("already assigned"))
    {
        return Results.Conflict(new { message = result });
    }

    return Results.Ok(new { message = result });
});

app.Run();
