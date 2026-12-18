
namespace MentorGuidanceAPI.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Status { get; set; } = "";
}

public class Mentor
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Status { get; set; } = "";
}

public class MentorAssignment
{
    public int Id { get; set; }
    public int MentorId { get; set; }
    public int StudentId { get; set; }
    public string AssignmentType { get; set; } = "primary";
    public DateTime StartsAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string? AssignmentNotes { get; set; }
}

public class MentorData
{
    public List<Student> Students { get; set; } = new();
    public List<Mentor> Mentors { get; set; } = new();
    public List<MentorAssignment> Assignments { get; set; } = new();
}

public class AssignRequest
{
    public int StudentId { get; set; }
    public int MentorId { get; set; }
    public string? AssignmentNotes { get; set; }
}
