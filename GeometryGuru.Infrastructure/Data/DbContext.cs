using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GeometryGuru.Domain.Models;

namespace GeometryGuru.Infrastructure.Data
{
    public class DbContext
    {
        public DbContext()
        {
            this.Geometry = new Geometry[30];
        }
        public Geometry[] Geometry { get; set; }

    }
}
