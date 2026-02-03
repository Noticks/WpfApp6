using System.Collections.Generic;

namespace PhoneDatabaseApp.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CEO { get; set; }
        public decimal Capital { get; set; }

        // Навигационное свойство
        public List<Phone> Phones { get; set; } = new List<Phone>();
    }
}