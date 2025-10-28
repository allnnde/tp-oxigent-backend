namespace ToDoList.Domain.Models
{
    public class ValidateResultModel
    {
        public ValidateResultModel()
        {
            IsValid = true;
        }
        public bool IsValid { get; set; }
        public string Error { get; set; }
    }
}
