namespace Project_First;

public class Weapon_Engulfing_Flamas : Weapon
{
    
    /// <summary>
    /// Engulfing Flamas is a Polearm weapon.
    /// There is an additional 608 Base ATK added to Elivian and will give an additional 45.8% ATK to the wearer.
    /// It will buff their ATK by 24%.
    /// Their mastery damage will be also additionally increased by 40%. This buff will only work 50% of the time. Otherwise,
    /// thier Mastery damage will only be increased by 10%. 
    /// </summary>
    public Weapon_Engulfing_Flamas() : base("Engulfing Flamas", 608, 0.458f, 0.24f, Weapon_Type.Polearm)
    {
    }
    
    /// <summary>
    /// This method activates the weapon for the wearer.
    /// </summary>
    /// <returns></returns>
    public override bool Weapon_Activation()
    {
        is_activated = true;
        return is_activated;
    }

    public override uint get_base_atk()
    {
        return base_atk;
    }

    public override float get_base_buff()
    {
        return base_buff;
    }

    public override dynamic get_main_buff()
    {
        return main_buff;
    }
    /// <summary>
    /// This method will activate the Bonus part of the Weapon. 50% of the time, Elemental DMG will be buffed by an additional
    /// 40%. Otheriwse, his damage will only be buffed by 10%. 
    /// </summary>
    /// <returns></returns>
    public override float Weapon_Mastery_Bonus()
    {
        if (!is_activated)                      // If the weapon is not activated, do not activate the following buffs
        {
            return 0.0f;
        }
        Random random = new Random();
        int chance = random.Next(0,100);        // Selects a random number between 0 to 99
        if (chance >= 49)
        {
            Console.WriteLine("Greater Weapon Buff Activated");
            return 0.4f;
        }
        Console.WriteLine("Lesser Weapon Buff Activated");
        return 0.1f;
    }
}