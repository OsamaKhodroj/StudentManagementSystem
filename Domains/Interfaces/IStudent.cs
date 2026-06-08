using Pioneersacademy.Domains.DTOs;
using Pioneersacademy.Domains.Entities;

namespace Pioneersacademy.Domains.Interfaces;

public interface IStudent
{
    void Add(Student student);
    void Update(Student student);
    Student GetById(int id);
    List<GetAllStudentsDTO> GetAll();
    void Delete(int id);
    List<Student> Search(string name);
}
