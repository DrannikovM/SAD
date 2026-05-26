namespace Program.Models.Common
{
    public class ValidationResult
    {
        public bool IsValid => !Errors.Any();
        public List<String> Errors { get; } = new();

        public void AddError(string message) => Errors.Add(message);
    }
}
