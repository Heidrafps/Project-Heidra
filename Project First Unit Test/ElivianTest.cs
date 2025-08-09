namespace Project_First_Unit_Test;
using Project_First;

[TestFixture]
public class ElivianTest
{

    [Test] 
    public void ElivianNormalATK()
    {
        // Arrange
        Hero_Elivian Elivian = new Hero_Elivian();
        
        // Act
        Elivian.Sub_Crit_Rate(10);
        
        // Assert
        Assert.AreEqual(Elivian.Normal(), 1987);
    }
}