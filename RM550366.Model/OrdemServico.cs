using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM550366.Model
{

    [Table("ORDEM_SERVICO")]
    public class OrdemServico
    {
        [Key]
        [Column("ID", TypeName = "RAW(16)")]
        public Guid Id { get; set; }

        [Required]
        [Column("INICIO", TypeName = "TIMESTAMP(6)")]
        public DateTime Inicio { get; set; }

        [Required]
        [Column("PREVISAO_ENTREGA", TypeName = "TIMESTAMP(6)")]
        public DateTime PrevisaoDeEntrega { get; set; }

        [Required]
        [Column("MECANICO_ID", TypeName = "RAW(16)")]
        public Guid MecanicoId { get; set; }

        [ForeignKey(nameof(MecanicoId))]
        public Mecanico Mecanico { get; set; }

        [Required]
        [Column("DESCRICAO", TypeName = "NVARCHAR2(80)")]
        public string Descricao { get; set; }
    }

}
