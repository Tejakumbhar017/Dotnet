
using System.Text.Json;
using MentorGuidanceAPI.Models;

namespace MentorGuidanceAPI.Services;

public class MentorAssignmentService
{
    // JSON file path
    private string filePath = "Data/mentor-data.json";

    // Read JSON data
    private MentorData ReadData()
    {
        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<MentorData>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new MentorData();
    }

    // Save data into JSON
    private void SaveData(MentorData data)
    {
        string json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        );

        File.WriteAllText(filePath, json);
    }

    // Get active students
    public List<Student> GetStudents()
    {
        var data = ReadData();

        return data.Students.Where(s => s.Status == "active").ToList();
    }

    // Get active mentors
    public List<Mentor> GetMentors()
    {
        var data = ReadData();

        return data.Mentors.Where(m => m.Status == "active").ToList();
    }

    // Get assignment history
    public List<MentorAssignment> GetAssignments()
    {
        var data = ReadData();

        return data.Assignments;
    }

    // Assign or reassign primary mentor
    public string AssignMentor(AssignRequest request)
    {
        var data = ReadData();

        // Check student
        var student = data.Students.FirstOrDefault(s => s.Id == request.StudentId);

        if (student == null || student.Status != "active")
        {
            return "Student is not active.";
        }

        // Check mentor
        var mentor = data.Mentors.FirstOrDefault(m => m.Id == request.MentorId);

        if (mentor == null || mentor.Status != "active")
        {
            return "Mentor is not active.";
        }

        // Find existing active assignment
        var oldAssignment = data.Assignments.FirstOrDefault(
            a => a.StudentId == request.StudentId &&
                 a.EndedAt == null
        );

        // Check duplicate assignment
        if (oldAssignment != null &&
            oldAssignment.MentorId == request.MentorId)
        {
            return "This mentor is already assigned.";
        }

        // End previous assignment
        if (oldAssignment != null)
        {
            oldAssignment.EndedAt = DateTime.UtcNow;
        }

        // Create new assignment
        var newAssignment = new MentorAssignment
        {
            Id = data.Assignments.Count == 0
                ? 1
                : data.Assignments.Max(a => a.Id) + 1,

            StudentId = request.StudentId,
            MentorId = request.MentorId,
            AssignmentType = "primary",
            StartsAt = DateTime.UtcNow,
            EndedAt = null,
            AssignmentNotes = request.AssignmentNotes
        };

        // Add assignment
        data.Assignments.Add(newAssignment);

        // Save JSON file
        SaveData(data);

        return oldAssignment == null? "Mentor assigned successfully.": "Mentor reassigned successfully.";
    }
}
