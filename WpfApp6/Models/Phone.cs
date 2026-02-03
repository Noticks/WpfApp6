namespace PhoneDatabaseApp.Models
{
    public class Phone
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int CompanyId { get; set; }
        public decimal Price { get; set; }

        // Навигационное свойство
        public Company Company { get; set; }
    }
}