using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManagementDB.Model;

namespace StudentManagementDB.Service
{
    public interface IStudentService
    {
        public String AddStudent(Student s);
        public String DeleteStudent(int id);
        public String UpdateStudent(Student s);
        public Student GetStudent(int id);
        public List<Student> GetAllStudents();
        public String AddCourse(int studentId, int courseId);
    }
}
