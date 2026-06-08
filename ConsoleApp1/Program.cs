using Pioneersacademy.Services;
using System.Text.RegularExpressions;
using System.IO;
using Pioneersacademy.Domains.Entities;
using Pioneersacademy.Domains.Enums;


namespace ConsoleApp1;

internal class Program
{
    static void Main(string[] args)
    {
        var studentService = new StudentService();


        var studnet1 = new Student()
        {
            Name = "Osama", 
            Address = "Cairo",
            PhoneNumber = "0123456789"
        };

        var studnet2 = new Student()
        {
            Name = "Ahmad",
            Address = "Cairo",
            PhoneNumber = "0123456789"
        };


        studentService.Add(studnet1);
        studentService.Add(studnet2);

    }
}