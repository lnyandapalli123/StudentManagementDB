using System;
using StudentManagementDB.Service;
using StudentManagementDB.Model;
using StudentManagementDB.Service.Impl;

namespace StudentManagementDB
{
    public class Program
    {
        static void Main(string[] args)
        {
            var context = new SchoolDbContext();
            IStudentService studentService = new StudentService(context);
            ICourseService courseService = new CourseService(context);

            Console.WriteLine("Student Management DB");

            int choice = 0;

            do
            {
                Console.WriteLine("1. Student Service");
                Console.WriteLine("2. Course Service");
                Console.WriteLine("3. Exit");

                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {

                    case 1:
                        Console.WriteLine("Student Service Options");
                        Console.WriteLine("1. Add Student");
                        Console.WriteLine("2. View All Students");
                        Console.WriteLine("3. Delete Student");
                        Console.WriteLine("4. Add Course to Student");
                        Console.WriteLine("5. View Student by Id");
                        Console.WriteLine("6. Update Student");
                        Console.WriteLine("Enter your choice: ");
                        int studentChoice = Convert.ToInt32(Console.ReadLine());

                        switch (studentChoice)
                        {
                            case 1:
                                Console.WriteLine("Enter Student Name: ");
                                string name = Console.ReadLine();
                                Console.WriteLine("Enter Student Age: ");
                                int age = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine("Enter Student Email: ");
                                String email = Console.ReadLine();
                                Student s = new Student { Name = name, Age = age, Email = email };
                                Console.WriteLine(studentService.AddStudent(s));
                                break;

                            case 2:
                                var students = studentService.GetAllStudents();
                                foreach (var student in students)
                                {
                                    Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}, Email: {student.Email}");
                                }
                                break;

                            case 3:
                                Console.WriteLine("Enter Student Id to Delete: ");
                                int id = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine(studentService.DeleteStudent(id));
                                break;

                            case 4:
                                Console.WriteLine("Enter Student Id: ");
                                int studentId = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine("Enter Course Id: ");
                                int courseId = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine(studentService.AddCourse(studentId, courseId));
                                break;

                            case 5:
                                Console.WriteLine("Enter Student Id: ");
                                int studentIdForView = Convert.ToInt32(Console.ReadLine());
                                var studentDetails = studentService.GetStudent(studentIdForView);   
                                if(studentDetails != null)
                                {
                                    Console.WriteLine($"Id: {studentDetails.Id}, Name: {studentDetails.Name}, Age: {studentDetails.Age}, Email: {studentDetails.Email}");
                                }
                                else
                                {
                                    Console.WriteLine("Student Not Found");
                                }
                                break;

                            case 6:
                                Console.WriteLine("Enter Student Id to Update: ");
                                int studentIdToUpdate = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine("Enter New Student Name: ");
                                string newName = Console.ReadLine();
                                Console.WriteLine("Enter New Student Age: ");
                                int newAge = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine("Enter New Student Email: ");
                                String newEmail = Console.ReadLine();
                                Student updatedStudent = new Student { Id = studentIdToUpdate, Name = newName, Age = newAge, Email = newEmail };
                                Console.WriteLine(studentService.UpdateStudent(updatedStudent));
                                break;

                            default:
                                Console.WriteLine("Invalid Choice");
                                break;
                        }

                        break;

                    case 2:
                        Console.WriteLine("Course Service Options:");
                        Console.WriteLine("1. Add Course");
                        Console.WriteLine("2. Delete Course");
                        Console.WriteLine("3. View All Courses");
                        Console.WriteLine("4. View Course by Id");
                        Console.WriteLine("5. Update Course");
                        Console.WriteLine("6. View Students by Course Id");
                        Console.WriteLine("Enter your choice: ");
                        int courseChoice = Convert.ToInt32(Console.ReadLine());

                        switch (courseChoice) {

                            case 1:
                                Console.WriteLine("Enter Course Name: ");
                                string courseName = Console.ReadLine();
                                Course c = new Course { Name = courseName};
                                Console.WriteLine(courseService.AddCourse(c));
                                break;

                            case 2:
                                Console.WriteLine("Enter Course Id to Delete: ");
                                int courseIdToDelete = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine(courseService.DeleteCourse(courseIdToDelete));
                                break;

                            case 3:
                                var courses = courseService.GetAllCourses();
                                foreach (var course in courses)
                                {
                                    Console.WriteLine($"Id: {course.Id}, Name: {course.Name}");
                                }
                                break;

                            case 4:
                                Console.WriteLine("Enter Course Id: ");
                                int courseIdForView = Convert.ToInt32(Console.ReadLine());
                                var courseDetails = courseService.GetCourse(courseIdForView);
                                if(courseDetails != null)
                                {
                                    Console.WriteLine($"Id: {courseDetails.Id}, Name: {courseDetails.Name}");
                                }
                                else
                                {
                                    Console.WriteLine("Course Not Found");
                                }
                                break;

                            case 5:
                                Console.WriteLine("Enter Course Id to Update: ");
                                int courseIdToUpdate = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine("Enter New Course Name: ");
                                string newCourseName = Console.ReadLine();
                                Course updatedCourse = new Course { Id = courseIdToUpdate, Name = newCourseName };
                                Console.WriteLine(courseService.UpdateCourse(updatedCourse));
                                break;

                            case 6:
                                Console.WriteLine("Enter Course Id: ");
                                int courseIdForStudents = Convert.ToInt32(Console.ReadLine());
                                var studentsInCourse = courseService.GetStudentsByCourse(courseIdForStudents);
                                if(studentsInCourse.Count > 0)
                                {
                                    foreach (var student in studentsInCourse)
                                    {
                                        Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}, Email: {student.Email}");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("No Students Enrolled or Course Not Found");
                                }
                                break;

                            default:
                                Console.WriteLine("Invalid Choice");
                                break;
                        }
                        break;

                    case 3:
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;

                }

            } while(choice != 3);

        }
    }
}