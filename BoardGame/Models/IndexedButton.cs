using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGame.Models
{
    public class IndexedButton:Button
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int GridIndex {  get; set; }

        public IndexedButton(double size)
        {
            HeightRequest = size;
            WidthRequest = size;
            CornerRadius = (int)size / 2;
        }
    }
}
