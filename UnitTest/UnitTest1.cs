using Balatro_project_C_;
namespace UnitTest
{
    public class UnitTest1
    { 
        [Fact]
        public void Test52Cards()
        {
            


            Deck myDeck = new Deck();
            Assert.Equal(52, myDeck.AvailableCount);

        }
        [Fact]
        public void TestDrawCard()
        {
            Deck myDeck = new Deck();

            Card drawnCard = myDeck.DrawCard();
            
            Assert.Equal(1, myDeck.DrawnCount);
            Assert.Equal(51, myDeck.AvailableCount);
        }
        [Fact]
        public void TestEmptyDeck()
        {
            Deck myDeck = new Deck();

            for (int i = 0; i < 52; i++)
            {
                myDeck.DrawCard();
            }

            Assert.Throws<InvalidOperationException>(() => myDeck.DrawCard());
        }

       
    }
}
