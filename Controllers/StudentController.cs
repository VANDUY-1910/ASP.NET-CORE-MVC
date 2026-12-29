using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudentMVC.Models;
using StudentMVC.Repositories;
using StudentMVC.Services;

namespace StudentMVC.Controllers;

public class StudentController : Controller
{
  private readonly IStudentService _studentService;

  public StudentController(IStudentService studentService)
  {
    _studentService = studentService;
  }

  public IActionResult Index()
  {
    var students = _studentService.GetStudentsInStudyAge();
    return View(students);
  }

    public IActionResult AddStudent()
    {
        return View();
    }

    public IActionResult EditStudent(int id)
    {
        var student = _studentService.GetStudentById(id);
        if (student == null)
        {
            return NotFound();
        }

        return View("AddStudent", student);
    }

    [HttpPost]
    public IActionResult SaveStudent(Student student)
    {
        if (!ModelState.IsValid)
        {
            return View("AddStudent", student);
        }

        if (student.StudentId == 0)
        {
            _studentService.AddNewStudent(student);
        }
        else
        {
            _studentService.UpdateStudent(student);
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult DeleteStudent(int id)
    {
        _studentService.DeleteStudent(id);
        return RedirectToAction("Index");
    }
}
