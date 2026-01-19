namespace ConsoleApp1
{
    internal class Area
    {
        public int X { get; set; }
        public int Y { get; set; }
        public TileState State { get; set; }

        public Area(int x, int y)
        {
            X = x;
            Y = y;
            State = TileState.Empty;
        }
    }
}
