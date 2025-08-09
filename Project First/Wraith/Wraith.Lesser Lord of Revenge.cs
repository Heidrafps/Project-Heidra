namespace Project_First.Wraith;

public class Wraith_Lesser_Lord_of_Revenge : Wraith
{
    private static Dictionary<Element, float> wraith_res = new Dictionary<Element, float>()
    {
        { Element.Aerial, 0.5f },
        { Element.Blitz, 0.5f },
        { Element.Terra, 0.1f },
        { Element.Flames, 0.1f },
        { Element.Neptune, 0.1f },
        
    };
    
    /// <summary>
    /// Lesser Lord of Revenge is an ELITE enemy fought that has a relatively low BASE HP of 190678. Their HP, however, gets increased by a random
    /// percentage ranging from 50% to 150%. They have 900ATK and 2000 DEF at level 100. They are weak to Terra, Flames, and Neptune type damages.
    /// </summary>
    public Wraith_Lesser_Lord_of_Revenge() : base("Lesser Lord of Revenge", 190678, 900,1456,90, wraith_res, 120,50)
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
            Console.WriteLine("Lesser Lord of Revenge has their SPD increased by 10%");
            current_spd += base_spd * 0.1f;
        }
        if (ability < 64)
        {
            Console.WriteLine("Lesser Lord of Revenge used Blood Steal");
            return (uint)(current_atk * 0.2f);
        }
        if (ability < 94)
        {
            Console.WriteLine("Lesser Lord of Revenge used Sloppy Devour");
            return (uint)(current_atk * 0.4f);
        }
        Console.WriteLine("Lesser Lord of Revenge used Blood Moon Rage");
        return (uint)(current_atk * 1.5f);
    }
    
}