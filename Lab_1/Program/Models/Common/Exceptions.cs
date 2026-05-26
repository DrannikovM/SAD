namespace Program.Models.Common
{
    //public class ExampleOfException : Exception
    //{
    //    public ExampleOfException(string message) : base(message) { }
    //}
    public class LessonValidationException : Exception
    {
        public LessonValidationException(string  message) :
            base("Lesson cannot be started! ValidationError: " + message) { }
    }
    public class WorkSubmissionException : Exception
    {
        public WorkSubmissionException(string message) :
            base("Submission error: " + message) { }
    }
}
