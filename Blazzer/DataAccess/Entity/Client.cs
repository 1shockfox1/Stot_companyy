using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stot_company.DataAss.Entity
{
    public class Client
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdClient { get; set; }
        [Required]
        public string? Name_Client { get; set; }
        [Required]
        public string? Last_name_Client { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }


        public DateTime ArrearsClient {  get; set; }

        public decimal? Payment {  get; set; }

        [Required]
        [Range(minimum:18, maximum:80)]
        public int Age { get; set; }
        [Required]
        public int Passport { get; set; }
        [Required]
        public string? Sex { get; set; }
       
        public ICollection<Order>? Orders { get; set; }

        public override string ToString()
        {
            return $"IdClient: {IdClient},\n" +
                $"Name_Client: {Name_Client},\n" +
                $"Last_name_Client: {Last_name_Client},\n" +
                $"Email: {Email},\n" +
                $"ArrearsClient: {ArrearsClient},\n" +
                $"Payment: {Payment},\n" +
                $"Age: {Age},\n" +
                $"Sex: {Sex},\n" +
                $"Passport: {Passport},\n";
        }


    }
}
