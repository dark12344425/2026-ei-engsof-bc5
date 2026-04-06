using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoTalentos.Domain
{
    public class Experiencia
    {
        public int Id { get; set; }
        public string titulo { get; set; }
        public string empresa { get; set; }
        public DateOnly dt_ini {  get; set; }
        public DateOnly dt_fim { get; set; }
    }
}
