namespace BajajInterviewApp; 

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Bajaj inteview App!");
        try
        {
            Student student = new Student();
            student.StudentId = -277;
            student.StudentName = "namrata";
            student.TotalMarks = 80;
            string companyRuleAfterinterview = "Congratulations";
            Console.WriteLine(student.CalculateResult
                (student.TotalMarks,ref companyRuleAfterinterview));
            student.InterviewCities("pune", "delhi", "chennai");
            Console.WriteLine("");
            student.InterviewCities("pune","delhi","chennai","bangolor","mumbai");
        
        }
        catch (ArgumentException ae)
        {
            Console.WriteLine(ae.Message);

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
        finally
        {
            Console.WriteLine("program execution completed");
        }

    }
}
