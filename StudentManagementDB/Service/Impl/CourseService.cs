using StudentManagementDB.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementDB.Service.Impl
{
    public class CourseService : ICourseService
    {
        SchoolDbContext context;
        public CourseService(SchoolDbContext context)
        {
            this.context = context;
        }
        public string AddCourse(Course c)
        {
            context.Courses.Add(c);
            context.SaveChanges();
            return "Course Added Successfully";
        }

        public string DeleteCourse(int id)
        {
            var course = context.Courses.Find(id);
            if (course != null)
            {
                context.Courses.Remove(course);
                context.SaveChanges();
                return "Course Deleted Successfully";
            }
            else
            {
                return "Course Not Found.";
            }
        }

        public List<Course> GetAllCourses()
        {
            var courses = context.Courses.ToList();
            return courses;
        }

        public Course GetCourse(int id)
        {
            var course = context.Courses.Find(id);
            return course;
        }

        public List<Student> GetStudentsByCourse(int courseId)
        {
            var course = context.Courses.Find(courseId);
            if (course != null)
            {
                context.Entry(course).Collection("Students").Load();
                return course.Students.ToList();
            }
            else
            {
                return new List<Student>();
            }
        }

        public string UpdateCourse(Course c)
        {
            var course = context.Courses.Find(c.Id);
            if (course != null)
            {
                course.Name = c.Name;
                context.SaveChanges();
                return "Course Updated Successfully";
            }
            else
            {
                return "Course Not Found";
            }
        }
    }
}
