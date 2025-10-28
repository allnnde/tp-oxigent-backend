using System.Text;

namespace ToDoList.Domain.Models
{
    public class ToDoListModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public bool IsCompleted { get { return Progressions.Any() && Progressions.Sum(p => p.Percent) == 100; } }
        public IList<ProgressionModel> Progressions { get; set; } = new List<ProgressionModel>();

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"({Id}) {Title} - {Description} ({Category}) Completed:{IsCompleted}.");
            decimal percent = 0;
            foreach (var pro in Progressions)
            {
                percent += pro.Percent;
                var progresbar = string.Join("", Enumerable.Repeat("0", (int)percent)).PadRight(100, ' ');
                sb.AppendLine($"{pro.DateTime:dd/MM/yyyy HH:mm} - {percent}%    |{progresbar}|");
            }
            return sb.ToString();
        }
    }
}
