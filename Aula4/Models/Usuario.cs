using System.Collections.Generic;

namespace Aula4.Models
{
    public class Usuario
    {
        public string Empresa { get; set; }
        public string Setor { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }

        public static List<Usuario> Lista
        {
            get
            {
                var lista = new List<Usuario>
                {
                    new Usuario { Empresa = "Ihara", Setor = "Agropecuária", Cidade = "Salto", Estado = "SP" },
                    new Usuario { Empresa = "Acidis", Setor = "Produtos Químicos", Cidade = "Sorocaba", Estado = "SP" },
                    new Usuario { Empresa = "Mordidus", Setor = "Alimentação", Cidade = "São Paulo", Estado = "SP" }
                };

                return lista;
            }
        }
    }
}