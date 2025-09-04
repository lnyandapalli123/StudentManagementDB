using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManagementDB.Model;

namespace StudentManagementDB.Service
{
    public interface ICourseService
    {
        public String AddCourse(Course c);
        public String DeleteCourse(int id);
        public String UpdateCourse(Course c);
        public Course GetCourse(int id);
        public List<Course> GetAllCourses();
        public List<Student> GetStudentsByCourse(int courseId);
    }
}
