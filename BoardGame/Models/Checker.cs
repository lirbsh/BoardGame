namespace BoardGame.Models
{
    internal class Checker(int row, int col, Color color)
    {
        public int Row { get; set; } = row;
        public int Col { get; set; } = col;
        public Color Color { get; set; } = color;
    }
}
