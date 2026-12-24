////#:property PublishAot=false

//using System;
//using System.Runtime.InteropServices;

//class Program
//{
//    static void Main()
//    {
//        var studentService = new StudentService();
//        var csStudents = studentService.FilterData();

//        foreach (var student in csStudents)
//        {
//            Console.WriteLine($"{student.Id}: {student.Name} ({student.Department}) - GPA: {student.GPA}");
//        }
//    }
//}

//public class StudentService
//{
//    //In C#, a record is a special reference type (introduced in C# 9) 
//    // designed primarily for storing immutable data with built-in value-based equality.
//    // using a record saved us from writing 20+ lines of boilerplate class code just to 
//    // hold student data.

//    // Define a temp DTOs
//    public record Student(int Id, string Name, string Department, int Age, double GPA);
//    public record CourseEnrollment(int StudentId, string CourseName);

//    public List<Student> GetStudents()
//    {
//        return new List<Student>
//        {
//            new(1, "Aarav",   "CS",   20, 8.9),
//            new(2, "Priya",   "CS",   21, 9.4),
//            new(3, "Rohan",   "ECE",  22, 7.2),
//            new(4, "Ananya",  "MECH", 20, 8.1),
//            new(5, "Vikram",  "CS",   23, 6.5),
//            new(6, "Neha",    "ECE",  21, 8.9),
//            new(7, "Kabir",   "MECH", 22, 7.8)
//        };
//        //return new 
//        //[
//        //    new(1, "Aarav",   "CS",   20, 8.9),
//        //    new(2, "Priya",   "CS",   21, 9.4),
//        //    new(3, "Rohan",   "ECE",  22, 7.2),
//        //    new(4, "Ananya",  "MECH", 20, 8.1),
//        //    new(5, "Vikram",  "CS",   23, 6.5),
//        //    new(6, "Neha",    "ECE",  21, 8.9),
//        //    new(7, "Kabir",   "MECH", 22, 7.8)
//        //];
//    }

//    public List<CourseEnrollment> GetCourseEnrollments()
//    {
//        return new List<CourseEnrollment>
//        {
//            new(1, "Data Structures"),
//            new(1, "Operating Systems"),
//            new(2, "AI & ML"),
//            new(3, "Digital Circuits"),
//            new(6, "Embedded Systems")
//        };
//    }

//    public List<Student> FilterData()
//    {
//        var students = GetStudents();
//        var csStudents = students.Where(s => s.Department == "CS");
//        return csStudents.ToList();
//    }


//*************************
//static void Main(string[] args)
//{
//    var studentService = new StudentService();
//    //Query - 1 - Filter
//    // Goal- Find all CS Students
//    studentServiceService.FilterData();
//}

//public class StudentService
//{
//    //In C#, a record is a special reference type (introduced in C# 9) 
//    // designed primarily for storing immutable data with built-in value-based equality.
//    // using a record saved us from writing 20+ lines of boilerplate class code just to 
//    // hold student data.

//    // Define a temp DTOs
//    public record Student(int Id, string Name, string Department, int Age, double GPA);
//    public record CourseEnrollment(int StudentId, string CourseName);

//    public List<Student> GetStudents()
//    {
//        return new List<Student>
//        {
//            new(1, "Aarav",   "CS",   20, 8.9),
//            new(2, "Priya",   "CS",   21, 9.4),
//            new(3, "Rohan",   "ECE",  22, 7.2),
//            new(4, "Ananya",  "MECH", 20, 8.1),
//            new(5, "Vikram",  "CS",   23, 6.5),
//            new(6, "Neha",    "ECE",  21, 8.9),
//            new(7, "Kabir",   "MECH", 22, 7.8)
//        };
//    }

//    public List<CourseEnrollment> GetCourseEnrollments()
//    {
//        return new List<CourseEnrollment>
//        {
//            new(1, "Data Structures"),
//            new(1, "Operating Systems"),
//            new(2, "AI & ML"),
//            new(3, "Digital Circuits"),
//            new(6, "Embedded Systems")
//        };
//    }

//    public List<Student> FilterData()
//    {
//        var students = GetStudents();
//        //var csStudents = students.Where(s => s.Department == "CS");

//        var summaries = students.Select(s => new
//        {
//            FullName = s.Name.ToUpper(),
//            IsHonor = s.GPA >= 8.5
//        });v

//        return csStudent.ToList();
//    }


//}

// #: property PublishAot=false
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;

public class Program
{
	static void Main()
	{
		var studentService = new StudentService();

		// Query 15 - Left Join (GroupJoin + SelectMany + DefaultIfEmpty)
		var allEnrollments = studentService.LeftJoin();
		Console.WriteLine("--- Query 15: All Students & Courses (Left Join) ---");
		foreach (var item in allEnrollments)
		{
			Console.WriteLine($"{item.StudentName} -> {item.CourseName}");
		}

		// Flattening Nested Collections (SelectMany)
		var uniqueSkills = studentService.FlattingNestedCollections();
		Console.WriteLine($"\n--- Unique Skills (SelectMany) ---\n{string.Join(", ", uniqueSkills)}");
	}
}

public class StudentService
{
	//In C#, a record is a special reference type (introduced in C# 9) 
	// designed primarily for storing immutable data with built-in value-based equality.
	// using a record saved us from writing 20+ lines of boilerplate class code just to 
	// hold student data.

	// Define a temp DTOs
	// Note: Method calls like 'var result = StudentService.Pagination();' must be placed inside a method (e.g., Main), not directly in the class body.
	public record Student(int Id, string Name, string Department, int Age, double GPA);
	public record CourseEnrollment(int StudentId, string CourseName);
	public record StudentGroupingData(string Department, int StudentCount, decimal AverageGPA);
	// global declaration
	public record StudentCourse(string StudentName, string CourseName);

	public List<Student> GetStudents()
	{
		return
		[
			new(1, "Aarav",   "CS",   20, 8.9),
			new(2, "Priya",   "CS",   21, 9.4),
			new(3, "Rohan",   "ECE",  22, 7.2),
			new(4, "Ananya",  "MECH", 20, 8.1),
			new(5, "Vikram",  "CS",   23, 6.5),
			new(6, "Neha",    "ECE",  21, 8.9),
			new(7, "Kabir",   "MECH", 22, 7.8)
		];
	}

	public List<CourseEnrollment> GetCourseEnrollments()
	{
		return new List<CourseEnrollment>
		{
			new(1, "Data Structures"),
			new(1, "Operating Systems"),
			new(2, "AI & ML"),
			new(3, "Digital Circuits"),
			new(6, "Embedded Systems")
		};
	}

	public List<Student> FilterData()
	{
		var students = GetStudents();
		// var csStudents = students.Where(s => s.Department == "CS");        
		//var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);
		//var names = students.Select(s => s.Name);
		// var summaries = students.Select(s => new 
		// { 
		//     FullName = s.Name.ToUpper(), 
		//     IsHonors = s.GPA >= 8.5 
		// }).ToList();
		//return csStudents.ToList();
		// var sortedByDept = students.OrderBy(s => s.Department)
		//                            .ThenByDescending(s => s.GPA);

		return new List<Student>();
	}

	/// <summary>
	/// Test summary - Paginates the list of students ordered by GPA
	/// </summary>                           
	/// <param name="pageNumber">The 1-based page number to retrieve</param>
	/// <param name="pageSize">The number of items per page</param>
	/// <returns>List of students for the requested page</returns>
	public List<Student> Pagination(int pageNumber = 1, int pageSize = 3)
	{
		if (pageNumber < 1) pageNumber = 1;
		if (pageSize < 1) pageSize = 3;

		var students = GetStudents();

		return [.. students.OrderByDescending(s => s.GPA)
						   .Skip((pageNumber - 1) * pageSize)
						   .Take(pageSize)];
	}

	//-----------------------------------------
	public Student? GetFirstStudent()
	{
		var students = GetStudents();

		return students.First();
	}

	//	public Student? SafeSingleTimeRetrival(){
	//		return StudentService.FirstOrdefault<Student>{
	//			s => s.Department =="CIVIL");
	//}
	/// <summary>
	/// Query 8 - Safe Single Item Lookup - FirstOrDefault
	/// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
	/// </summary>
	/// <returns>List of student</returns>
	public Student? SafeSingleTimeRetrival()
	{
		var students = GetStudents();

		// Returns null instead of throwing InvalidOperationException (unlike .First())
		return students.FirstOrDefault(s => s.Department == "CIVIL");
	}

	public Student? UniqueIdLookUp()
	{
		var students = GetStudents();

		// Throws an exception if more than one student has Id == 2
		return students.SingleOrDefault(s => s.Id == 2);
	}

	/// <summary>
	/// Query 10 - Checking Conditions (Any and All)
	/// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
	/// </summary>
	/// <returns>Tuple values</returns>
	public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
	{
		var students = GetStudents();

		bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
		bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

		return (hasLowGpa, isAllAreAdults);
	}

	/// <summary>
	/// Query 12 - Remove Duplicates (Distinct / DistinctBy)
	/// Goal: List all unique departments offered.
	/// </summary>
	public List<string> RemoveDuplicates()
	{
		var students = GetStudents();

		return [.. students.Select(s => s.Department).Distinct()];
		// Or in modern .NET: 
		// return [.. students.DistinctBy(s => s.Department).Select(s => s.Department)];       
	}

	/// <summary>
	/// Query 13 - Grouping Data (GroupBy)
	/// Goal: Group students by department and calculate the average GPA per department.
	/// </summary>
	/// <returns></returns>
	public List<StudentGroupingData> GroupingData()
	{
		var students = GetStudents();

		return [.. students.GroupBy(s => s.Department)
						   .Select(group => new StudentGroupingData(
								group.Key,
								group.Count(),
								Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
						   ))];
	}

	/// 
	/// Query 14 - Inner Join (Join)
	/// Goal: Combine students with their enrolled courses (excludes students with no enrollments).
	/// 
	/// <summary>
	/// Query 14 - Inner Join (Join)
	/// Goal: Combine students with their enrolled courses (excludes students with no enrollments).
	/// </summary>
	public List<StudentCourse> InnerJoin()
	{
		var students = GetStudents();
		var enrollments = GetCourseEnrollments();

		// return students.Join(
		//         enrollments,
		//         student => student.Id,
		//         enrollment => enrollment.StudentId,
		//         (student, enrollment) => new
		//         {
		//             student.Name,
		//             enrollment.CourseName
		//         }).ToList();

		return [.. students.Join(
				enrollments,
				student => student.Id,
				enrollment => enrollment.StudentId,
				(student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
	}

	/// <summary>
	/// Query 15 - Left Join (GroupJoin + SelectMany + DefaultIfEmpty)
	/// Goal: List ALL students and their courses, showing "Not Enrolled" for students with no courses.
	/// </summary>
	public List<StudentCourse> LeftJoin()
	{
		var students = GetStudents();
		var enrollments = GetCourseEnrollments();

		return [.. students.GroupJoin(
				enrollments,
				student => student.Id,
				enrollment => enrollment.StudentId,
				(student, studentEnrollments) => new { student, studentEnrollments })
			.SelectMany(
				x => x.studentEnrollments.DefaultIfEmpty(),
				(x, enrollment) => new StudentCourse(
					x.student.Name,
					enrollment?.CourseName ?? "Not Enrolled"))];
	}

	/// <summary>
	/// Query 15 - Flattening Nested Collections (SelectMany)
	/// </summary>
	/// <returns>List of unique string</returns>
	public List<string> FlattingNestedCollections()
	{
		var studentSkills = new List<(string Name, List<string> Skills)>
		{
			("Aarav", new() { "C#", "SQL" }),
			("Priya", new() { "Python", "C#", "Docker" })
		};

		// Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
		return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
	}
}
