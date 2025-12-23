
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace Stot_company.DataAss.Entity
{
    public class Const_Comp
    {

        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdComp { get; set; }

        [Required]
        public string? Name_Comp { get; set; }
        [Required]
        public string? Work_Price { get; set; }

        [Required]
        public string? Location { get; set; }

        [Required]
        public int Quantity_Worker { get; set; }

        public int IdOrder { get; set; }
        
        public Order? Order { get; set; }

        public ICollection<Worker>? Workers { get; set; }


        public override string ToString()
        {
            return $"IdComp: {IdComp},\n" +
                $"Name_Comp: {Name_Comp},\n" +
                $"Work_Price: {Work_Price},\n" +
                $"Location: {Location},\n" +
                $"Quantity_Worker: {Quantity_Worker},\n" +
                $"IdOrder: {IdOrder},\n";
        }

    }
}
