namespace PortalApp.Models;

public class ProjectTeam
{
    private List<Student> students = new List<Student>();

    public ProjectTeam()
    {
        students.Add(new Student{Id = 1 , FirstName ="tejaswini", LastName = "Kumbhar"});
        students.Add(new Student{Id = 2 , FirstName ="Priyanka", LastName = "Koli"});

    }

    public List<Student> GetAllStudent()
    {
        return students;
    }
}