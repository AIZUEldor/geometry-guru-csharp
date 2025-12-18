using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryGuru.Domain.Models
{
    public class Geometry
    {
        public double radius { get; set; }
        public double tomon1 { get; set; }
        public double tomon2 { get; set; }
        public double tomon3 { get; set; }

        public double tomon4 { get; set; }
        public double balandlik { get; set; }
        public string ShapeName { get; set; }   
        public string Operation { get; set; }   
        public double Result { get; set; }

    }
}
