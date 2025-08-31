namespace lms_Project.Models
{
    public class Book
    {
        public int Id { get; set; } 
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; }
        public string Author { get; set; }
        public int Quantity { get; set; } 

    }
}
