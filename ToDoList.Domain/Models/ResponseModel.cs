namespace ToDoList.Domain.Models
{
    public class ResponseModel<T>
    {

        public ResponseModel()
        {
            _errors = new List<string>();
        }

        public bool Ok { get { return !_errors.Any(); } }
        public T Object { get; set; } = default!;
        public string Errors { get { return string.Join($"; {Environment.NewLine}", _errors); } }

        private List<string> _errors;

        public void AddError(string message)
        {
            _errors.Add(message);
        }

    }
}
