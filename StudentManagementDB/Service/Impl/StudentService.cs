using Microsoft.EntityFrameworkCore;
using StudentManagementDB.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementDB.Service.Impl
{
    public class StudentService: IStudentService
    {
        SchoolDbContext context;
        public StudentService(SchoolDbContext context)
        {
            this.context = context;
        }

        public string AddCourse(int studentId, int courseId)
        {
            var student = context.Students.Find(studentId);
            var course = context.Courses.Find(courseId);
            if(student != null && course != null)
            {
                student.Courses.Add(course);
                context.SaveChanges();
                return "Course Added to Student Successfully";
            }
            else
            {
                return "Student or Course Not Found";
            }
        }

        public string AddStudent(Student s)
        {
            context.Students.Add(s);
            context.SaveChanges();
            return "Student Added Successfully";
        }

        public string DeleteStudent(int id)
        {
            var student = context.Students.Find(id);
            if (student != null)
            {
                context.Students.Remove(student);
                context.SaveChanges();
                return "Student Deleted Successfully";
            }
            else
            {
                return "Student Not Found";
            }

        }

        public List<Student> GetAllStudents()
        {
            var students = context.Students.ToList();
            return students;
        }

        public Student GetStudent(int id)
        {
            var student = context.Students.Find(id);
            return student;
        }

        public string UpdateStudent(Student s)
        {
            var student = context.Students.Find(s.Id);
            if (student != null)
            {
                student.Name = s.Name;
                student.Age = s.Age;
                student.Email = s.Email;
                context.SaveChanges();
                return "Student Updated Successfully";
            }
            else
            {
                return "Student Not Found";
            }
        }
    }
}
