namespace Project_First;

public class Hero_Velocity : Character
{
    private Weapon_Engulfing_Flamas armory;
    /// <summary>
    /// Veloity is an ATK scaling 5* Blitz Sword Hero with a default 80% CR and 50% CD
    /// </summary>
    public Hero_Velocity() : base("Velocity", 1567,754,800,110,541,Element.Blitz,Weapon_Type.Sword,Rarity.fivestar,300)
    {
        crit.add_crit_rate(80);
        crit.add_crit_dmg(0.5f);
        armory = new Weapon_Engulfing_Flamas();
        status_fx = false;
        
    }

    /// <summary>
    /// This method activates the weapon onto Velocity.
    /// The buffs from the weapon are then activated.
    /// Activating this weapon will decrease Velocity's HP by 5%.
    /// If the HP is insufficienct, Velocity's HP will be 1.
    /// </summary>
    public override float Equip_Weapon()
    {
        armory.Weapon_Activation();
        base_atk += armory.get_base_atk();
        max_atk = base_atk;
        max_atk += (uint)(base_atk - armory.get_base_buff());
        Plus_Crit_DMG(armory.get_main_buff());
        Console.WriteLine($"Velocity has activated {armory.weapon_name}. His new atk is {max_atk}.");
        return 0.95f;
    }
    
    /// <summary>
    /// Velocity will regenerate extra 5 energy when using either Normal or Skill ability.
    /// Every Normal their skill is increased by 12%.
    /// </summary>
    public override void Talent()
    {

        energy += 5;
        Buff_Max_SPD(0.12f);
        Console.WriteLine("Velocity Normal Talent Activated");
    }

    public void Talent2()
    {
        energy += 5;
        Buff_Max_SPD(0.6f);
        Console.WriteLine("Velocity Skill Talent Activated");
    }

    /// <summary>
    /// Velocity's Normal Attack will deal one instance of damage. Velocity will deal damage based
    /// on 30% of his ATK. 
    /// </summary>
    /// <returns></returns>
    public override uint Normal()
    {
       energy += 10;
       Talent();
       Console.WriteLine($"ENERGY: {energy}/{energy_max}");
       if (crit.crit_chance())
       {
           Console.WriteLine("Velocity Crit Normal Activated");
           return (uint)(max_atk*0.55 * (1+crit.get_crit_dmg()) * (1 + Mastery_Multiplier()+armory.Weapon_Mastery_Bonus()));
           
       }
       Console.WriteLine("Velocity Non-Crit Normal Activated");
       return (uint)(max_atk*0.55 * (1 + Mastery_Multiplier()+armory.Weapon_Mastery_Bonus()));
    }

    /// <summary>
    /// Velocity will deal two instances of damage based on his ATK.
    /// His first damage CANNOT crit and will deal 900% of his Base ATK that is NOT elemental. 
    /// His second instance of damage, with a chance of Crit-ing, will deal 90% of his ATK
    /// </summary>
    /// <returns></returns>
    public override uint Skill()
    {
        
        energy += 20;
        Talent2();
        uint first_damage = base_atk * 9;
        Console.WriteLine("Velocity Base Skill Ability Unleased");
        Console.WriteLine($"ENERGY: {energy}/{energy_max}");
        if (crit.crit_chance())
        {
            Console.WriteLine("Velocity Crit Skill Activated");
            return first_damage + (uint)(max_atk * 0.9 * (1+crit.get_crit_dmg()) * (1 + Mastery_Multiplier() + armory.Weapon_Mastery_Bonus()));
        }
        Console.WriteLine("Velocity Non-Crit Skill Activated");
        return first_damage + (uint)(max_atk * 0.9 * (1 + Mastery_Multiplier() + armory.Weapon_Mastery_Bonus()));
    }

    /// <summary>
    /// Velocity's Ultimate have 2 effects.
    /// Iteration ONE: If the ultimate is used without having the required energy,
    /// Velocity will do damage that will 100% Crit. He will do Blitz DMG based on his Mastery.
    /// Iteration TWO: If the ultimate is used with sufficient energy, Velocity will not deal any damage.
    /// Instead, he will increase his SPD by 50%
    /// </summary>
    /// <returns></returns>
    public override uint Ultimate()
    {
        if (energy < energy_max)
        {
            Console.WriteLine("Velocity Ultimate Activated");
            max_hp = (uint)(max_hp * 0.5);
            Console.WriteLine($"ENERGY: {energy}/{energy_max}");
            return (uint)(500 * (1+crit.get_crit_dmg()) * (1 + Mastery_Multiplier()) + armory.Weapon_Mastery_Bonus());
        }

        energy = 0;
        Console.WriteLine($"ENERGY: {energy}/{energy_max}");
        Buff_Max_SPD(0.5f);
        Console.WriteLine("Velocity Enhanced-Ultimate Activated");
        return 0;
    }
}