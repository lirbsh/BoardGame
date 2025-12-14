using BoardGame.Models;
using BoardGame.Utilities;

namespace BoardGame.ModelsLogic
{
    internal class Checkers
    {
        private readonly double size;
        private readonly Grid grdBoard;
        public Checkers(Grid grdBoard,double size, Color color)
        {
            int startRow, endRow;
            this.grdBoard = grdBoard;
            if (color == Colors.White)
                startRow = 0;
            else
                startRow = grdBoard.RowDefinitions.Count - 3;
            endRow = startRow + 3;
            size *= 0.8;
            this.size = size;
            for (int i = startRow; i < endRow; i++)
                for (int j = 0; j < grdBoard.ColumnDefinitions.Count; j++)
                    if((i + j) % 2 == 0)
                    {
                        IndexedButton btn = new(size)
                        {
                            BackgroundColor = color,
                            Row = i,
                            Column = j,
                            GridIndex = grdBoard.Children.Count
                        };
                        DragGestureRecognizer dragGestureRecognizer = new() { CanDrag = true };
                        dragGestureRecognizer.DragStarting += OnDragStart;
                        btn.GestureRecognizers.Add(dragGestureRecognizer);
                        grdBoard.Add(btn,j,i);
                    }
        }

        internal void MoveChecker(int targetRow, int targetCol,Color color, int index)
        {
            IndexedButton ib = new (size) { Row = targetRow, Column = targetCol, BackgroundColor = color, GridIndex = grdBoard.Children.Count};
            DragGestureRecognizer dragGestureRecognizer = new() { CanDrag = true };
            dragGestureRecognizer.DragStarting += OnDragStart;
            ib.GestureRecognizers.Add(dragGestureRecognizer);
            grdBoard.Add(ib, targetCol, targetRow);
            grdBoard.RemoveAt(index);
            for (int i = index; i < grdBoard.Children.Count; i++)
                if (grdBoard.Children[i] is IndexedButton ibtn)
                    ibtn.GridIndex--;
                else if (grdBoard.Children[i] is IndexedBoxView ibv)
                    ibv.GridIndex--;
        }

        private void OnDragStart(object? sender, DragStartingEventArgs e)
        {
            // if ((sender as Element)?.Parent is IndexedButton ib)
            if (sender is Element { Parent: IndexedButton ib })
                e.Data.Properties.Add(General.KEY_INDEX, ib.GridIndex);
        }
    }
}
