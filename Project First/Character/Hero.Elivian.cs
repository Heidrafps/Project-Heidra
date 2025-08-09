namespace Project_First;

public class Hero_Elivian : Character
{
    private Weapon_Engulfing_Flamas armory;
    /// <summary>
    /// Elivian is an ATK scaling 5* Pryo Polearm Hero with a default 20% CR and 150% CD
    /// </summary>
    public Hero_Elivian() : base("Elivian", 1345,936,1090,99,190,Element.Flames,Weapon_Type.Polearm,Rarity.fivestar,50)
    {
        crit.add_crit_rate(15);
        crit.add_crit_dmg(1.0f);
        armory = new Weapon_Engulfing_Flamas();
        status_fx = false;
        
    }

    /// <summary>
    /// This method activates the weapon onto Elivian.
    /// The buffs from the weapon are then activated.
    /// Activating this weapon will decrease Elivian's HP by 20%.
    /// If the HP is insufficienct, Elivian's HP will be 1.
    /// </summary>
    public override float Equip_Weapon()
    {
        armory.Weapon_Activation();
        base_atk += armory.get_base_atk();
        max_atk = base_atk;
        max_atk += base_atk * armory.get_base_buff() + base_atk * armory.get_main_buff();
        Console.WriteLine($"Elivian has activated {armory.weapon_name}. His new atk is {max_atk}.");
        return 0.8f;
    }
    
    /// <summary>
    /// Elivian will regenerate extra 10 energy when using either Normal or Skill ability.
    /// Every Normal or Skill will also buff their ATK and DEF by 10%.
    /// </summary>
    public override void Talent()
    {
        
        energy += 10;
        Buff_Max_ATK(0.1f);
        Buff_Max_DEF(0.1f);
        Console.WriteLine("Elivian Talent Activated");
    }

    /// <summary>
    /// Elivian's Normal Attack will deal one instance of damage. Elivian will deal damage based
    /// on 110% of his ATK. 
    /// </summary>
    /// <returns></returns>
    public override uint Normal()
    {
       energy += 10;
       Talent();
       Console.WriteLine($"ENERGY: {energy}/{energy_max}");
       if (crit.crit_chance())
       {
           Console.WriteLine("Elivian Crit Normal Activated");
           return (uint)(max_atk*0.5 * (1+crit.get_crit_dmg()) * (1 + Mastery_Multiplier()+armory.Weapon_Mastery_Bonus()));
           
       }
       Console.WriteLine("Elivian Non-Crit Normal Activated");
       return (uint)(max_atk*0.5 * (1 + Mastery_Multiplier()+armory.Weapon_Mastery_Bonus()));
    }

    /// <summary>
    /// Elivian will deal two instances of damage based on his ATK.
    /// His first damage CANNOT crit and will deal 500% of his ATK that is NOT elemental. 
    /// His second instance of damage, with a chance of Crit-ing, will deal 240% of his ATK
    /// </summary>
    /// <returns></returns>
    public override uint Skill()
    {
        
        energy += 20;
        Talent();
        uint first_damage = max_atk * 5;
        Console.WriteLine("Elivian Base Skill Ability Unleased");
        Console.WriteLine($"ENERGY: {energy}/{energy_max}");
        if (crit.crit_chance())
        {
            Console.WriteLine("Elivian Crit Skill Activated");
            return first_damage + (uint)(max_atk * 0.8 * (1+crit.get_crit_dmg()) * (1 + Mastery_Multiplier() + armory.Weapon_Mastery_Bonus()));
        }
        Console.WriteLine("Elivian Non-Crit Skill Activated");
        return first_damage + (uint)(max_atk * 0.8 * (1 + Mastery_Multiplier() + armory.Weapon_Mastery_Bonus()));
    }

    /// <summary>
    /// Elivian's Ultimate have 2 effects.
    /// Iteration ONE: If the ultimate is used without having the required energy,
    /// Elivian will do damage that will 100% Crit. He will do Flames DMG based on his Mastery.
    /// Iteration TWO: If the ultimate is used with sufficient energy, Elivian will not deal any damage.
    /// Instead he will increase his CR by 20% and CD by 40%
    /// </summary>
    /// <returns></returns>
    public override uint Ultimate()
    {
        if (energy < energy_max)
        {
            Console.WriteLine("Elivian Ultimate Activated");
            max_hp = (uint)(max_hp * 0.5);
            Console.WriteLine($"ENERGY: {energy}/{energy_max}");
            return (uint)(500 * (1+crit.get_crit_dmg()) * (1 + Mastery_Multiplier()) + armory.Weapon_Mastery_Bonus());
        }

        energy = 0;
        Console.WriteLine($"ENERGY: {energy}/{energy_max}");
        Plus_Crit_Rate(20);
        Plus_Crit_DMG(0.4f);
        Console.WriteLine("Elivian Enhanced-Ultimate Activated");
        return 0;
    }
}