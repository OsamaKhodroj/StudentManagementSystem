using Pioneersacademy.Domains.DTOs;
using Pioneersacademy.Domains.Entities;
using Pioneersacademy.Domains.Enums;
using Pioneersacademy.Domains.Interfaces;
using System.Xml.Linq;

namespace Pioneersacademy.Services;

public class StudentService : IStudent
{
    #region Variables

    private readonly List<Student> _students;

    #endregion

    #region Constructors

    public StudentService()
    {
        if (_students is null)
        {
            _students = new List<Student>();
        }
    }

    #endregion

    #region Public Methods


    /// <summary>
    /// Adds a new student to the system.
    /// </summary>
    /// <param name="student">The student to add object.</param> 
    public void Add(Student student)
    {
        try
        {
            var isValid = Validation(student.Name, student.PhoneNumber);
            if (!isValid) 
                throw new ArgumentException("Invalid student data.");
               
            student.Id = GetNextId();
            student.StudentStatus = Status.Active;
            student.AccountStatus = AccountStatus.Active;
            _students.Add(student);
        }
        catch (Exception)
        {

            throw;
        }
    }

    /// <summary>
    /// Deletes a student from the system based on their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the student to delete.</param>
    public void Delete(int id)
    {
        try
        {
            var student = GetStudentById(id);
            _students.Remove(student);
        }
        catch (Exception)
        {
            throw;
        }
    }

    /// <summary>
    /// This method retrieves a list of all students in the system. It returns a collection of student objects, allowing you to access their details and information.
    /// </summary>
    /// <returns>A list of all students in the system.</returns> 
    public List<GetAllStudentsDTO> GetAll()
    {
        try
        {
            var result =  _students.Where(q => q.StudentStatus != Domains.Enums.Status.Deleted)
                .Select(q=> new GetAllStudentsDTO()
                {
                     Name = q.Name,
                     Address = q.Address,
                })
                .ToList(); 

            return result;

        }
        catch (Exception)
        {

            throw;
        }
    }

    /// <summary>
    /// This method retrieves a student from the system based on their unique identifier. It takes an integer parameter representing the student's ID and returns the corresponding student object if found. If no student with the specified ID exists, it may return null or throw an exception, depending on the implementation.
    /// </summary>
    /// <param name="id">The unique identifier of the student to retrieve.</param>
    /// <returns>The student object with the specified ID, or null if not found.</returns> 
    public Student GetById(int id)
    {
        var student = GetStudentById(id);
        return student;
    }

    /// <summary>
    /// This method allows you to search for students in the system based on their name. It takes a string parameter representing the name to search for and returns a list of student objects that match the search criteria. The search can be implemented to support partial matches, case-insensitive searches, or other search strategies depending on the requirements of the application.
    /// </summary>
    /// <param name="name">The name to search for.</param>
    /// <returns>A list of student objects that match the search criteria.</returns> 
    public List<Student> Search(string name)
    {
        var students = _students.Where(q => q.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return students;
    }

    /// <summary>
    /// This method updates the information of an existing student in the system. It takes a student object as a parameter, which contains the updated details of the student. The method will typically identify the student to update based on a unique identifier (such as an ID) within the student object and then apply the changes to the existing record in the system. If the student does not exist, it may throw an exception or handle it according to the application's requirements.
    /// </summary>
    /// <param name="student">The student object containing the updated information.</param> 
    public void Update(Student student)
    {
        var exists = GetStudentById(student.Id);
        if (exists != null)
        {
            exists.Name = student.Name;
            exists.Address = student.Address;
            exists.PhoneNumber = student.PhoneNumber;
            exists.StudentStatus = student.StudentStatus;
            exists.AccountStatus = student.AccountStatus;
        }
    }

    #endregion

    #region Private Methods

    private Student GetStudentById(int id)
    {
        if (id < 0)
            throw new Exception("Student id is invalid");

        var student = _students.Where(q => q.Id == id)
            .FirstOrDefault();

        if (student == null)
        {
            throw new Exception("Student not found");
        }
        return student;
    }

    private int GetNextId()
    {
        if (_students.Count == 0)
            return 1;
        return _students.Max(q => q.Id) + 1;
    }

    private bool Validation(string name, string phoneNumber)
    {
        if (string.IsNullOrEmpty(name))
            return false;

        if (string.IsNullOrEmpty(phoneNumber))
            return false;

        return true;
    }

    #endregion
}
