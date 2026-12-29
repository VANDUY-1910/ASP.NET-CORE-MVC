using StudentMVC.Models;

namespace StudentMVC.Services;

public interface IStudentService
{
    List<Student> GetStudentsInStudyAge();
    Student? GetStudentById(int id);
    void AddNewStudent(Student student);
    void UpdateStudent(Student student);
    void DeleteStudent(int id);
}


