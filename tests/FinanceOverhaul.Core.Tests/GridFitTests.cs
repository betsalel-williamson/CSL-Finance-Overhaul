using FinanceOverhaul.Core; // GridFit
using Xunit; // Assert, FactAttribute

namespace FinanceOverhaul.Core.Tests
{
    public class GridFitTests
    {
        [Fact]
        public void Columns_ShortSymbolsKeepFourColumns()
        {
            // 232 wide, three-letter symbols 54 wide: four columns of 58.
            Assert.Equal(4, GridFit.Columns(232f, 54f, 4));
        }

        [Fact]
        public void Columns_AFourLetterSymbolDropsToThree()
        {
            // "BOTB" measured 61 wide in the game: four columns of 58 would overlap.
            Assert.Equal(3, GridFit.Columns(232f, 61f, 4));
        }

        [Fact]
        public void Columns_ExactFitKeepsTheColumn()
        {
            Assert.Equal(4, GridFit.Columns(232f, 58f, 4));
        }

        [Fact]
        public void Columns_NeverMoreThanAsked()
        {
            Assert.Equal(4, GridFit.Columns(232f, 20f, 4));
        }

        [Fact]
        public void Columns_ACellWiderThanTheGridStillGetsOne()
        {
            Assert.Equal(1, GridFit.Columns(232f, 300f, 4));
        }

        [Fact]
        public void Columns_NothingToMeasureIsOne()
        {
            Assert.Equal(1, GridFit.Columns(232f, 0f, 4));
            Assert.Equal(1, GridFit.Columns(0f, 50f, 4));
            Assert.Equal(1, GridFit.Columns(232f, 50f, 0));
        }

        [Fact]
        public void Rows_RoundUp()
        {
            Assert.Equal(0, GridFit.Rows(0, 4));
            Assert.Equal(1, GridFit.Rows(4, 4));
            Assert.Equal(2, GridFit.Rows(5, 4));
            Assert.Equal(6, GridFit.Rows(17, 3));
        }
    }
}
