using StudentMVC.Models;

namespace StudentMVC.Services;

public interface IStudentService
{
    List<Student> GetStudentsInStudyAge();
    void AddNewStudent(Student student);   
}


