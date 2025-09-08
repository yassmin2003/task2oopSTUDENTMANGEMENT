using System.Xml.Linq;

namespace task2oop
{
    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; }

        public Student(int studentId, string name, int age, List<Course> courses)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            Courses = courses ?? new List<Course>();
        }

        public bool Enroll(Course course)
        {
            Courses.Add(course);
            return true;
        }
        public override string ToString()
        {
            string courseDetails = "";

            if (Courses.Count == 0)
            {
                courseDetails = "No courses enrolled";
            }
            else
            {
                foreach (var course in Courses)
                {
                    courseDetails += course.Title + ", ";
                }
               
                courseDetails = courseDetails.TrimEnd(',', ' ');
            }

            return $"StudentId is {StudentId}, Name is {Name}, Age is {Age}, enrolled courses are [{courseDetails}]";
        }


        public void PrintDetails()
        {
            Console.WriteLine(this);

        }
    }
    class Course
    {
        public Course(int courseId, string title, Instructor instructor)
        {
            CourseId = courseId;
            Title = title;
            Instructor = instructor;
        }

        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public override string ToString()
        {
            return ($"CourseId is {CourseId} , Title is {Title} , Instructor is {Instructor.InstructorId}");
        }
        public void PrintDetails()
        {
            Console.WriteLine(this);

        }
    }
    class Instructor
    {
        public Instructor(int instructorId, string name, string specialization)
        {
            InstructorId = instructorId;
            Name = name;
            Specialization = specialization;
        }

        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public override string ToString()
        {
            return ($"InstructorId is {InstructorId} , Name is {Name} , Specialization is {Specialization}");
        }

        public void PrintDetails()
        {
            Console.WriteLine(this);
        }
    }
    class StudentManager
    {
        public StudentManager(List<Student> students, List<Course> courses, List<Instructor> instructors)
        {
            Students = students ?? new List<Student>();
            Courses = courses ?? new List<Course>();
            Instructors = instructors ?? new List<Instructor>();
        }

        public  List<Student> Students        { get; set; }
        public  List<Course> Courses          { get; set; }
        public  List<Instructor> Instructors  { get; set; }

        public  bool AddStudent(Student student)
        {
            Students.Add(student);
            return true;
        }
        public  bool AddCourse(Course course)
        {
            Courses.Add(course);
            return true;
        }
        public  bool AddInstructor(Instructor instructor)
        {
            Instructors.Add(instructor);
            return true;
        }
        public  Student? FindStudent(int studentId)
        {
            for(int i = 0; i< Students.Count; i++)
            {
                if(Students[i].StudentId == studentId)
                    return Students[i];
            }

            return null;
            
        }
        public  Course? FindCourse(int courseId)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseId)
                    return Courses[i];
            }
            return null;
        }

        public Course? FindCourseName(string coursename)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].Title == coursename)
                    return Courses[i];
            }
            return null;
        }
        public  Instructor? FindInstructor(int instructorId)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructorId)
                    return Instructors[i];
            }

            return null ;
        }
        public  bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student? student = FindStudent(studentId);
            if (student == null) return false;

            Course? course = FindCourse(courseId);
            if (course == null) return false;

            student.Courses.Add(course);
            return true;
        }
        public  bool DeleteStudent(int studentId)
        {
            Student? student = FindStudent(studentId);
            if (student == null) return false;

            Students.Remove(student);
            return true;
        }
        public  bool UpdateStudent(int studentId, string newName, int newAge)
        {
            Student? student = FindStudent(studentId);
            if (student == null) return false;

            student.Name = newName;
            student.Age = newAge;
            return true;
        }





    }
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager(new List<Student>() , new List<Course>(), new List<Instructor>());
            List<string> options = new List<string>
            {
                "1. Add Student",
                "2. Add Instructor",
                "3. Add Course",
                "4. Enroll Student in Course",
                "5. Show All Students",
                "6. Show All Courses",
                "7. Show All Instructors",
                "8. Find the student by id",
                "9. Find the course by id",
                "10.Update Student Data (Name/Age)",
                "11.Delete Student by id",
                "12.Check if the student enrolled in specific course",
                "13.Return the instructor name by course name",
                "14. Exit"
            };

            Console.WriteLine("Welcome to the Student Manager system........");
            while (true)
            {
                Console.WriteLine("====================================================================");
                Console.WriteLine("Pls select a number from menu");
                Console.WriteLine("Menu");

                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine(options[i]);
                }

                int op = Convert.ToInt32(Console.ReadLine());

                switch (op)
                {
                    case 1:
                    Console.Write("Enter Student ID: ");
                    int sid = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Student Name: ");
                    string sname = Console.ReadLine()!;
                    Console.Write("Enter Age: ");
                    int sage = Convert.ToInt32(Console.ReadLine());
                    manager.AddStudent(new Student(sid, sname, sage, new List<Course>()));
                    Console.WriteLine("Student added successfully!");
                    break;

                case 2:
                    Console.Write("Enter Instructor ID: ");
                    int iid = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Instructor Name: ");
                    string iname = Console.ReadLine()!;
                    Console.Write("Enter Specialization: ");
                    string spec = Console.ReadLine()!;
                    manager.AddInstructor(new Instructor(iid, iname, spec));
                    Console.WriteLine("Instructor added successfully!");
                    break;

                case 3:
                    Console.Write("Enter Course ID: ");
                    int cid = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Course Title: ");
                    string ctitle = Console.ReadLine()!;
                    Console.Write("Enter Instructor ID: ");
                    int instId = Convert.ToInt32(Console.ReadLine());
                    var instructor = manager.FindInstructor(instId);
                    if (instructor != null)
                    {
                        manager.AddCourse(new Course(cid, ctitle, instructor));
                        Console.WriteLine("Course added successfully!");
                    }
                    else Console.WriteLine("Instructor not found!");
                    break;

                case 4:
                    Console.Write("Enter Student ID: ");
                    int esid = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Course ID: ");
                    int ecid = Convert.ToInt32(Console.ReadLine());
                    if (manager.EnrollStudentInCourse(esid, ecid)) Console.WriteLine("Enrollment successful!");
                    else Console.WriteLine("Enrollment failed (student or course not found).");
                    break;

                case 5:
                    manager.Students.ForEach(s => s.PrintDetails());
                    break;

                case 6:
                    manager.Courses.ForEach(c => c.PrintDetails());
                    break;

                case 7:
                    manager.Instructors.ForEach(i => i.PrintDetails());
                    break;

                case 8:
                    Console.Write("Enter Student ID: ");
                    int fsid = Convert.ToInt32(Console.ReadLine());
                    var foundStudent = manager.FindStudent(fsid);
                    if (foundStudent != null) foundStudent.PrintDetails();
                    else Console.WriteLine("Student not found.");
                    break;

                case 9:
                    Console.Write("Enter Course ID: ");
                    int fcid = Convert.ToInt32(Console.ReadLine());
                    var foundCourse = manager.FindCourse(fcid);
                    if (foundCourse != null) foundCourse.PrintDetails();
                    else Console.WriteLine("Course not found.");
                    break;

                 case 10:

                    Console.Write("Enter Student ID to update: ");
                        int usid = Convert.ToInt32(Console.ReadLine());
                        var studentUpdate = manager.FindStudent(usid);
                        if (studentUpdate != null)
                        {
                            Console.Write("Enter new Name: ");
                            string newName = Console.ReadLine()!;
                            Console.Write("Enter new Age: ");
                            int newAge = Convert.ToInt32(Console.ReadLine());
                            manager.UpdateStudent(usid, newName, newAge);
                            Console.WriteLine("Student updated successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;

                 case 11:
                        Console.Write("Enter Student ID to delete: ");
                        int dsid = Convert.ToInt32(Console.ReadLine());
                        if (manager.DeleteStudent(dsid))
                            Console.WriteLine("Student deleted successfully!");
                        else
                            Console.WriteLine("Student not found.");
                        break;
                 case 12:
                        Console.Write("Enter Student ID: ");
                        int stId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Course ID: ");
                        int crsId = Convert.ToInt32(Console.ReadLine());

                        Student? st = manager.FindStudent(stId);
                        Course? crs = manager.FindCourse(crsId);

                        if (st != null && crs != null)
                        {
                            if (st.Courses.Contains(crs))
                                Console.WriteLine($"{st.Name} is enrolled in {crs.Title}");
                            else
                                Console.WriteLine($"{st.Name} is NOT enrolled in {crs.Title}");
                        }
                        else
                        {
                            Console.WriteLine("Student or Course not found.");
                        }
                        break;

                    case 13:
                        Console.Write("Enter Course Name: ");
                        string cname = Console.ReadLine();

                        Course? foundC = manager.FindCourseName(cname);
                        if (foundC != null)
                            Console.WriteLine($"Instructor for {foundC.Title} is {foundC.Instructor.Name}");
                        else
                            Console.WriteLine("Course not found.");
                        break;

                    case 14:
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
                }

            } }
    }
}
