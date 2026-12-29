using StudentMVC.Models;
using StudentMVC.Repositories;

namespace StudentMVC.Services;

public class StudentService : IStudentService
{
    public const int MinStudyAge = 18;
    public const int MaxStudyAge = 24;

    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public List<Student> GetStudentsInStudyAge()
    {
        return _studentRepository.GetAll()
            .Where(s => s.Age >= MinStudyAge && s.Age <= MaxStudyAge)
            .OrderBy(s => s.Age)
            .ToList();
    }
    public Student? GetStudentById(int id)
    {
        return _studentRepository.GetById(id);
    }

    public void AddNewStudent(Student student)
    {
        _studentRepository.Add(student);
    }

    public void UpdateStudent(Student student)
    {
        _studentRepository.Update(student);
    }

    public void DeleteStudent(int id)
    {
        _studentRepository.Delete(id);
    }
}
