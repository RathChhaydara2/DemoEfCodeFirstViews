
SchoolDbContext db = new SchoolDbContext();
db.Database.EnsureCreated();

Operation operation  = new Operation();
operation.AddCategorySampleData();
operation.AddStudentSampleData();
operation.AddCourseSampleData();

System.Console.WriteLine("Success");
Console.ReadLine();