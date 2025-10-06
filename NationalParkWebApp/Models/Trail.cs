using System.ComponentModel.DataAnnotations;

namespace NationalParkWebApp.Models
{
    public class Trail
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Distance { get; set; }
        public string Elevation { get; set; }
        public enum DifficultyType  {Easy,Moderate,Difficult  }
        public DifficultyType difficulty { get; set; }
        [Display(Name ="National Park Name")]
        public int NationalParkId { get; set; }
        public NationalPark NationalPark { get; set; }
    }
}
