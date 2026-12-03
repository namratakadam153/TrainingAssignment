namespace BajajInterviewApp;

internal class Student
{
    private readonly string _CompanyName;

    public Student()
    {
        _CompanyName = "Bajaj finserv";
    }
    private int _StudentId;

    public int StudentId
    {
        get { return _StudentId; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Student id must be greater than zero");

            }
            _StudentId = value;


        }

    }
    public string StudentName { get; set; } = string.Empty;
    public int TotalMarks { get; set; }

    public string CalculateResult(int tMarks, ref string applyMessage)
    {
        if (tMarks > 70)
        {
           // applyMessage = "No message";
            return $"student{StudentName}has been selected in {_CompanyName}";
        }
        else
        {
            applyMessage = "you will not be allowed to apply for the interview for next 6 months!";
            return $"student{StudentName}has been rejected in {_CompanyName}";
        }
    }
    public void InterviewCities(params string[] cities)
    {
        for (int i = 0; i < cities.Length; i++)
        {
            Console.WriteLine($"bajaj interview is scheduled in city{cities[i]}");

        }

    }
}
