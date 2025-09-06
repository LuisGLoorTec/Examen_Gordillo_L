using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Gordillo_L.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    [Table("NEGOCIOS")]
        public class Negocio
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            [Column("ID")]
            public int id { get; set; }

            [Required]
            [Column("NOMBRE")]
            [MaxLength(100)]
            public string nombre { get; set; }

            [Required]
            [Column("ruc")]
            [MaxLength(13)]
            public string ruc { get; set; }

            [Required]
            [Column("FECHA_REGISTRO")]
            public DateTime fechaRegistro { get; set; } // Date

            [Required]
            [Column("INGRESOS_MENSUALES")]
            [DataType("Decimal(10,2)")]
            public decimal ingresosMensuales { get; set; } // Decimal

            [Required]
            [Column("NUM_EMPLEADOS")]
            public int numEmpleados { get; set; } // Integer

            [Required]
            [Column("CIUDAD")]
            [MaxLength(50)]
            public string ciudad { get; set; }

            [Required]
            [Column("SECTOR")]
            [MaxLength(50)]
            public string sector { get; set; }

            [Required]
            [Column("ES_ACTIVO")]
            public bool esActivo { get; set; }

            [Required]
            [Column("FECHA_ULTIMA_ACTUALIZACION")]
            public DateTime fechaUltimaActualizacion { get; set; }

            public Negocio(string nombre, string ruc, DateTime fechaRegistro, decimal ingresosMensuales, int numEmpleados, string ciudad, string sector)
            {
                this.nombre = nombre;
                this.ruc = ruc;
                this.fechaRegistro = fechaRegistro;
                this.ingresosMensuales = ingresosMensuales;
                this.numEmpleados = numEmpleados;
                this.ciudad = ciudad;
                this.sector = sector;

                esActivo = true;
                fechaUltimaActualizacion = DateTime.Now;
            }

            public void Imprimir()
            {
                Console.WriteLine($"ID: {id}");
                Console.WriteLine($"nombre: {nombre}");
                Console.WriteLine($"ruc: {ruc}");
                Console.WriteLine($"Fecha Registro: {fechaRegistro.ToShortDateString()}");
                Console.WriteLine($"Ingresos Mensuales: {ingresosMensuales}");
                Console.WriteLine($"Número de Empleados: {numEmpleados}");
                Console.WriteLine($"ciudad: {ciudad}");
                Console.WriteLine($"sector: {sector}");
                Console.WriteLine($"Activo: {esActivo}");
                Console.WriteLine($"Última Actualización: {fechaUltimaActualizacion}");
            }
        }
    }

