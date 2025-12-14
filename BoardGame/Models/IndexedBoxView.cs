using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGame.Models
{
    internal class IndexedBoxView:BoxView
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int GridIndex { get; set; }

    }
}
