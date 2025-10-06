using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NationalPark1.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime BookingAppointment { get; set; }
        public double BookingTotal { get; set; }
        public string BookingStatus { get; set; }
        public string Name { get; set; }
        public string EmailAddress { get; set; }
        [Required]
        [Range(1, 100)]
        public double BookingRange { get; set; }
        public int TrailId { get; set; }
        public Trail Trail { get; set; }
        public string TransactionId { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        [NotMapped]
        public double Price { get; set; }
    }
}
