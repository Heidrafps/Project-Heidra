namespace Project_First.Wraith;

public class Wraith_Abyssus_Mage : Wraith
{
    private static Dictionary<Element, float> wraith_res = new Dictionary<Element, float>()
    {
        { Element.Aerial, 1f },
        { Element.Blitz, 1f },
        { Element.Terra, 0.3f },
        { Element.Flames, 0.3f },
        { Element.Neptune, 0.3f },
    };

    /// <summary>
    /// The Abyssus Mage is one of the common enemies fought that has a relatively low BASE HP of 15697. Their HP, however, gets increased by a random
    /// percentage ranging from 50% to 150%. They have 400ATK and 1456 DEF at level 90. They are weak to Terra, Flames, and Neptune type damages.
    /// </summary>
    public Wraith_Abyssus_Mage() : base("Abyssus Mage", 15697, 400,1456,90, wraith_res, 90,20 )
    {
        Random random = new Random();
        max_hp = (uint)(max_hp + max_hp * (random.Next(50, 150)/100.0f));
        current_hp = max_hp;
        current_atk = max_atk;
        current_def = max_def;
        current_spd = base_spd;
    }

    /// <summary>
    /// This method will return true if it succeeds an AI in level chance.
    /// Otherwise, it will not preform the special ability.
    /// </summary>
    /// <returns></returns>
    private bool Enchanced_Ability()
    {
        Random random = new Random();
        int enchanced_ability = random.Next(0, level);
        if (enchanced_ability < ai_level)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// This method will randomized attack for Abyssus Mage.
    /// They will have a 50% chance to preform Spirits Breath.
    /// They will have a 40% to preform Residual Magic
    /// They will have a 10% to preform Necromantic Vortex of Finality which does 40% of their attack.
    /// </summary>
    /// <returns></returns>
    public override uint Attack()
    {
        Random random = new Random();
        int ability = random.Next(100);
        if (Enchanced_Ability())
        {
            Console.WriteLine("Abyssus Mage has their ATK increased by 10%");
            current_atk += (uint)(max_atk * 0.1f);
        }
        if (ability <= 50)
        {
            Console.WriteLine("Abyssus Mage used Spirits Breath Attack");
            return (uint)(current_atk * 0.1f);
        }
        if (ability < 90)
        {
            Console.WriteLine("Abyssus Mage used Residual Magic Attack");
            return (uint)(current_atk * 0.15f);
        }
        Console.WriteLine("Abyssus Mage used Necromantic Vortex of Finality");
        return (uint)(current_atk * 0.4f);
    }
    
}