using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TESORO
{
    public enum CellType
    {
        Empty,
        Treasure,
        Bomb,
        
    }
    internal class Cell
    {
     
        private CellType type;
        private bool isRevealed;

        public CellType Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }
        public bool IsRevealed
        {
            get
            {
                return isRevealed;
            }
            set
            {
                isRevealed = value;
            }
        }

        //Constructor
        public Cell(CellType type)
        {
            Type = type;
            IsRevealed = false;

        }
    }
}

