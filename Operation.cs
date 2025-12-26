using System.Runtime.InteropServices.Java;

public class Operation
{
    private SchoolDbContext db = new SchoolDbContext();
    private string[] course = { "Programming", "Software", "Finance", "DevOps" };
    private Random random = new Random();
    public void AddCategorySampleData()
    {
        for (int i = 1; i <= 10; i++)
        {
            Category category = new Category();
            category.Name = "Course-" + course[random.Next(course.Length)];
            db.Categories.Add(category);
            db.SaveChanges();
        }
        
    }
    public void AddStudentSampleData()
    {
        for (int i = 1; i <= 10; i++)
        {
            Student student = new Student();
            student.Name = "Student " + i;
            student.Address = "Phnom Penh";
            db.Students.Add(student);
            db.SaveChanges();
        }
    }
    public void AddCourseSampleData()
    {
        string[] courseName = {"C","Java","Python","C++","PHP"};
        for(int i = 1; i <=5; i++)
        {
            Course course = new Course();
            course.Title = courseName[i-1];
            course.Credits = 100;
            course.Category = db.Categories.FirstOrDefault();
            db.Courses.Add(course);
            db.SaveChanges();
        }
    }
}
