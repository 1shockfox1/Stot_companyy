using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace Stot_company.DataAss.Entity
{
    public class Worker
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdWorker { get; set; }

        [Required]
        public string? Name_Worker { get; set; }

        [Required]
        public string? Last_Name_Worker { get; set; }

        public string? Post { get; set; }

        public int IdComp {  get; set; }

        public Const_Comp? Const_Comp { get; set; }


        public override string ToString()
        {
            return $"IdWorker: {IdWorker},\n" +
                $"Name_Worker: {Name_Worker},\n" +
                $"Last_Name_Worker: {Last_Name_Worker},\n" +
                $"Post: {Post},\n" +
                $"IdComp: {IdComp},\n";
        }
    }
}
