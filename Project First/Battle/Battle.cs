using Project_First.Wraith;

namespace Project_First.Battle;

public class Battle
{
    private Character hero;
    private List<Wraith.Wraith> wraiths;
    private double hero_currenthp;
    private uint hero_currentatk;
    private List<double> wraith_currenthp;
    private double hero_AV;
    private List<double> wraith_AV;
    private uint skillpoints;
    private int boss_level;
    private bool has_won;
    private bool activated;

    /// <summary>
    /// Creates an instance of a battle and adds all the enemies with ascending level of difficulty in a List. Action Values of each character
    /// including the Hero's and Wraith's are calculated here. 
    /// </summary>
    /// <param name="character"></param>
    public Battle(Character character)
    {
        hero = character;
       
        wraiths = new List<Wraith.Wraith>();
        // Add all enemies
        wraiths.Add(new Wraith.Wraith_Abyssus_Mage());
        wraiths.Add(new Wraith_Lesser_Lord_of_Revenge());
        wraith_currenthp = new List<double>(new double[wraiths.Count]); 
        wraith_AV = new List<double>(new double[wraiths.Count]);
        hero_AV = 10000/hero.get_SPD();
        skillpoints = 2;
        hero_currenthp = hero.get_HP();
        for(int i = 0; i < wraiths.Count; i++)
        {
            wraith_AV[i] = 10000/wraiths[i].get_SPD();
            wraith_currenthp[i] = wraiths[i].get_HP();
        }
        boss_level = 0;                                 // The level starts at level 0, the least harddest difficulty
        has_won = false;
        hero_currentatk = hero.get_ATK();
        activated = false;                              // This is for the weapon. Weapon will not be activated if it has been
                                                        // already activated
    }

    /// <summary>
    /// This method will simulate the simulation between your hero and the list of Wraiths.
    /// </summary>
    public void SimulateBattle()
    {
        Console.WriteLine("--Simulating Battle--\n");
        
        double hero_currentAV = hero_AV;
        List<double> wraith_currentAV = new List<double>(new double[wraiths.Count]);
        for (int i = 0; i < wraiths.Count; i++)
        {
            wraith_currentAV[i] = wraith_AV[i];
        }
        Console.WriteLine($"{hero.get_Name()} vs. {wraiths[boss_level].get_Name()}\n");
        Console.WriteLine($"{hero.get_Name()} is at {(uint)hero_currenthp}HP\n");
        
        // Start Simulation:
        do
        {
            Console.WriteLine($"Skill Point Remaining {skillpoints}");
            string read;
            uint ability;
            
            if (hero_currentAV < wraith_currentAV[boss_level])    
            {
                Console.Write("Hero Ability: ");
                read = Console.ReadLine();
                ability = uint.Parse(read);
                check_spd();
                hero_currentAV = hero_AV;
                wraith_currentAV[boss_level] -= hero_AV;
                uint damage = Hero_Ability(ability);
                double total_damage = damage * wraiths[boss_level].Defense_MUL() * Resistance_MUL();;
                wraith_currenthp[boss_level] -= total_damage; 
                dead_check();
                Console.WriteLine($"{hero.get_Name()} has dealt {(uint)total_damage} {hero.get_ElementalType()} damage.\n" +
                                  $"{wraiths[boss_level].get_Name()} has {Enemy_HP_Percent(wraith_currenthp[boss_level])}% HP remaining.\n");
            }
            
            if (Winner_Condition() && wraith_currentAV[boss_level] < hero_currentAV)
            {
                check_spd();
                wraith_currentAV[boss_level] = wraith_AV[boss_level];
                hero_currentAV -= wraith_AV[boss_level];
                uint damage = wraiths[boss_level].Attack();
                double totalDamage = damage * hero.Defense_MUL();
                hero_currenthp -= totalDamage;
                dead_check();
                Console.WriteLine($"{wraiths[boss_level].get_Name()} has dealt {(uint)totalDamage} DMG\n" +
                                  $"{hero.get_Name()} has {(uint)hero_currenthp} HP remaining.\n");
                // Check Lost Condition
                Lost();
            }
        }while(!has_won);
    }

    /// <summary>
    /// The Hero will preform the giving ability based off the input.
    /// 1. Normal ATK
    /// 2. Skill ATK
    /// 3. Activate Weapon
    /// 4. Ultimate ATK
    ///
    /// Activated a weapon that is already activated will NOT activate the weapon again.
    /// Doing this will use a turn of your Hero. 
    /// </summary>
    /// <param name="ability"></param>
    /// <returns></returns>
    private uint Hero_Ability(uint ability)
    {
        uint damage = 0;
        switch (ability)
        {
            case 2: 
                if (skillpoints < 1) 
                {
                    Console.WriteLine("OUT OF SKILL POINTS\n");
                    return damage;
                }
                skillpoints--;
                damage = hero.Skill();
                return damage;
            case 1:
                skillpoints++;
                damage = hero.Normal();
                return damage;
            case 3 when !activated:
                // If the character is Flames, Terra, or Blitz type, their HP is lowered by the Character's Curse
                // Otherwise, their HP is increased by the Character's Blessing
                float percent = hero.Equip_Weapon();
                if (hero.get_ElementalType() == Element.Flames ||
                    hero.get_ElementalType() == Element.Terra  ||
                    hero.get_ElementalType() == Element.Blitz)
                {
                    hero_currenthp *= percent;
                    
                    Console.WriteLine($"{hero.get_Name()}'s HP has been decreased by {(1-percent)*100:F0}%");
                }
                else
                {
                    hero_currenthp *= 1 + percent;
                }
                activated = true;
                return damage;
            case 4:
                damage = hero.Ultimate();
                return damage;
            default:
                Console.WriteLine($"{hero.get_Name()} missed their ability.");
                return 0;
        }
    }

    /// <summary>
    /// This method will calculate the resistance multiplier of the enemy based of the Hero's resistance.
    /// Give your hero's element will mitigate your damage based on the Wraith's resistance. 
    /// </summary>
    /// <returns></returns>
    private float Resistance_MUL()
    {
        
        float resistance = wraiths[boss_level].resistance[hero.get_ElementalType()];    // Retrieves the resistance level of the same time of the hero.
        float res_mul = 1 - resistance;
        if (resistance < 0)
        {
            res_mul = 1 - (resistance/ 2);
            return res_mul;
        }

        if (resistance > 0.75)
        {
            res_mul = 1/(4*resistance+1);
            return res_mul;
        }
        return res_mul;
    }

    /// <summary>
    /// This methtod will test whether your character has died after the Wraith's turn. If your character has died,
    /// the simulation will end. Otherwise, the simulation will continue
    /// </summary>
    /// <returns></returns>
    private void Lost()
    {
        if (hero_currenthp == 0)
        {
            Console.WriteLine($"{hero.get_Name()} has died");
            has_won = true;
        }
    }

    /// <summary>
    /// This method will test whether the enemy has died after your hero's turn. 
    /// </summary>
    /// <returns></returns>
    private bool Winner_Condition()
    {
        // Winner conditions
        if (wraith_currenthp[boss_level] == 0)
        {
            Console.WriteLine($"{hero.get_Name()} has defeated {wraiths[boss_level].get_Name()}\n");
            boss_level++;
            if (boss_level < wraiths.Count) { 
                hero.Level_Up();
                Console.WriteLine($"{hero.get_Name()} has HP restored to {hero.get_HP()}\n");
                hero_currenthp = hero.get_HP();
                Console.WriteLine($"----------------------------------------------------");
                Console.WriteLine($"{hero.get_Name()} vs. {wraiths[boss_level].get_Name()}");
                
            }
            else
            {
                has_won = true;
            }
            return false;
        }

        
        return true;
    }
    
    /// <summary>
    /// This method will display the percentage left of the Enemies HP
    /// </summary>
    /// <param name="wraith_currenthp"></param>
    /// <returns></returns>
    private uint Enemy_HP_Percent(double wraith_currenthp)
    {
        double percent = wraith_currenthp/wraiths[boss_level].get_HP();
        return (uint)(percent*100);
    }

    /// <summary>
    /// This method will set the HP of your enemies equal to 0 if the HP has gone below 0
    /// to avoid overflow. 
    /// </summary>
    private void dead_check()
    {
        if (wraith_currenthp[boss_level] < 0.0f)
        {
            wraith_currenthp[boss_level] = 0.0f;
        }

        if (hero_currenthp < 0.0f)
        {
            hero_currenthp = 0.0f;
        }
    }

    /// <summary>
    /// This method will re-evaluate if the characters including wraith and Hero's SPD has fluctuated in any way.
    /// Their Action Value will be recalculated accordingly.  
    /// </summary>
    private void check_spd()
    {
        hero_AV = 10000/hero.get_SPD();
        wraith_AV[boss_level] = 10000/wraiths[boss_level].get_SPD();
    }
}