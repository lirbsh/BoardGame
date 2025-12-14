using BoardGame.Models;
using BoardGame.Utilities;

namespace BoardGame.ModelsLogic
{
    internal class Game
    {
        private readonly Grid grdBoard;
        private const int ROWS = 8, COLS = 8;
        private readonly double boxSize;
        private readonly Checkers whiteCheckers, blackCheckers;
        public Game(Grid grdBoard, double width)
        {
            this.grdBoard = grdBoard;
            this.boxSize = width/ROWS;
            InitBoard();
            whiteCheckers = new Checkers(grdBoard, boxSize, Colors.White);
            blackCheckers = new Checkers(grdBoard, boxSize, Colors.Black);
        }

        private void InitBoard()
        {
            BoxView bv;
            Color c;
            DropGestureRecognizer dropGestureRecognizer;
            
            for (int row = 0; row < ROWS; row++)
                grdBoard.RowDefinitions.Add(new RowDefinition(boxSize));
            for (int col = 0; col < COLS; col++)
                grdBoard.ColumnDefinitions.Add(new ColumnDefinition(boxSize));
            for (int row = 0; row < ROWS; row++)
                for (int col = 0; col < COLS; col++)
                {
                    bool dark = (row + col) % 2 == 0;
                    c = dark ? Colors.DarkCyan : Colors.Cyan;
                    bv = new IndexedBoxView() { BackgroundColor = c, Row = row, Column = col, GridIndex = grdBoard.Children.Count};
                    dropGestureRecognizer = new() { AllowDrop = dark };
                    dropGestureRecognizer.Drop += OnDrop;
                    bv.GestureRecognizers.Add(dropGestureRecognizer);
                    grdBoard.Add(bv, col, row);
                }
        }

        private void OnDrop(object? sender, DropEventArgs e)
        {
            int targetRow,targetCol, 
                index = (int)e.Data.Properties[General.KEY_INDEX];
            Color color =((IndexedButton) grdBoard.Children[index]).BackgroundColor;
            Checkers chkrs = color == Colors.White ? whiteCheckers : blackCheckers;
            Element? elm = (sender as Element)?.Parent;
            if(elm != null)
            {
                IndexedBoxView ibv = (IndexedBoxView)elm;
                targetRow = ibv.Row;
                targetCol = ibv.Column;
                chkrs.MoveChecker(targetRow,targetCol,color,index);
            }
        }
    }
}
