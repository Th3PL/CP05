using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM550366.Model {

    [Table("MECANICO")]
    public class Mecanico
    {
        [Key]
        [Column("ID", TypeName = "RAW(16)")]
        public Guid Id { get; set; }

        [Required]
        [Column("NOME", TypeName = "NVARCHAR2(80)")]
        public string Name { get; set; }

        public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();


    }

}



