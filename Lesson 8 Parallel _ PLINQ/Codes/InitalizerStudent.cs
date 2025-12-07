using Bogus;

namespace ConsoleApp1;

static class InitalizerStudent  // extention method for Student
{
    static private readonly Faker<Student> _faker;
    static InitalizerStudent()
    {
        _faker = new Faker<Student>();

        _faker.RuleFor(s => s.Id, f => f.IndexGlobal)
            .RuleFor(s => s.FirstName, f => f.Name.FirstName())
            .RuleFor(s => s.LastName, f => f.Name.LastName())
            .RuleFor(s => s.Mark, f => f.Random.Float(1, 12))
            .RuleFor(s => s.Group, f => f.Company.CompanyName())
            .RuleFor(s => s.BirthDate, f => f.Date.BetweenDateOnly(new DateOnly(2008, 6, 27), new DateOnly(1998, 8, 30)))
            .RuleFor(s => s.Email, f => f.Internet.Email()); 
    }


    static public List<Student> Generate(int count)
    {
        return _faker.Generate(count);
    }



    public static void Print(this Student student)
    {
        Console.WriteLine($@"
            Id: {student.Id}
            FirstName: {student.FirstName}
            LastName: {student.LastName}
            Mark: {student.Mark}
            Group: {student.Group}
            BirthDate: {student.BirthDate}
            Email: {student.Email}
        ");
    }



}
