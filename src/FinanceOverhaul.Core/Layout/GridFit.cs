namespace FinanceOverhaul.Core
{
    /// <summary>
    /// How many equal columns a grid of cells gets: as many as fit the widest cell, so no cell
    /// runs into the next one (the Stock Monitor's "Stocks shown" checkboxes, where a local
    /// company's four-letter symbol is wider than a three-letter one).
    /// </summary>
    public static class GridFit
    {
        /// <summary>
        /// Columns for cells of at most <paramref name="widest"/> in <paramref name="width"/>:
        /// never more than <paramref name="most"/>, never fewer than one.
        /// </summary>
        public static int Columns(float width, float widest, int most)
        {
            if (most < 1 || widest <= 0f || width <= 0f)
            {
                return 1;
            }

            int fit = (int)(width / widest);
            return fit < 1 ? 1
                : fit > most ? most
                : fit;
        }

        /// <summary>Rows needed for <paramref name="cells"/> cells in that many columns.</summary>
        public static int Rows(int cells, int columns)
        {
            return cells <= 0 || columns < 1 ? 0 : (cells + columns - 1) / columns;
        }
    }
}
