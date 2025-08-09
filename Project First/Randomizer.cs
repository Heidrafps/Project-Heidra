namespace Project_First;

public class Randomizer
{
    private int crit_rate;
    private float crit_dmg;
    private Random chance;

    /// <summary>
    /// Creates an instance of a randomzier. A character will by default,
    /// have a 5% chance of crit-ing and a base chance of 50% crit damage. 
    /// </summary>
    public Randomizer()
    {
        crit_rate = 5;
        crit_dmg = 0.5f;
    }
    
    /// <summary>
    /// Creates an instance of a randomizer where a character will have a chance of crit-ing
    /// and crit damage based on the given parameters.
    /// </summary>
    /// <param name="critrate">Integer value for a chance of crit-ing </param>
    /// <param name="critdmg">floating point value for the damage multiplier</param>
    public Randomizer(int critrate, float critdmg)
    {
        crit_rate = critrate;
        crit_dmg = critdmg;
    }
    
    /// <summary>
    /// This method checks to see whether a character will crit
    /// </summary>
    /// <returns></returns>
    public bool crit_chance()
    {
        chance = new Random();
        return crit_rate >= chance.Next(0, 100);
    }

    /// <summary>
    /// Adds crit_rate to the existing crit rate your character has
    /// </summary>
    /// <param name="critrate"></param>
    /// <returns></returns>
    public int add_crit_rate(int critrate)
    {
        crit_rate += critrate;
        return crit_rate;
    }
    
    /// <summary>
    /// Adds crit_rate to the existing crit rate your character has
    /// </summary>
    /// <param name="critrate"></param>
    /// <returns></returns>
    public float add_crit_dmg(float critdmg)
    {
        crit_dmg += critdmg;
        return critdmg;
    }
    
    /// <summary>
    /// Subtracts crit_rate to the existing crit rate your character has
    /// </summary>
    /// <param name="critrate"></param>
    /// <returns></returns>
    public int sub_crit_rate(int critrate)
    {
        crit_rate -= critrate;
        return crit_rate;
    }
    
    /// <summary>
    /// Subtracts crit_rate to the existing crit rate your character has
    /// </summary>
    /// <param name="critrate"></param>
    /// <returns></returns>
    public float sub_crit_dmg(float critdmg)
    {
        crit_dmg -= critdmg;
        return critdmg;
    }

    /// <summary>
    /// This is a getter for crit_damage to be applied to the overall damage equation
    /// </summary>
    /// <returns>Crit Damage</returns>
    public float get_crit_dmg()
    {
        return crit_dmg;
    }
    
    
}