namespace Project_First;

public abstract class Character
{
    private string character_name;
    private uint base_hp;
    protected uint base_atk;
    protected uint base_def;
    protected float base_spd;
    private uint mastery;
    private Element elemental_type;
    private Weapon_Type weapon_type;
    private Rarity rarity;
    protected Randomizer crit;
    protected uint max_hp;
    protected uint max_atk;
    protected uint max_def; 
    protected float max_spd;
    protected uint energy;
    protected uint energy_max;
    private uint level;
    protected bool status_fx;

    public Character()
    {
        energy = 0;
        level = 1;
    }
    /// <summary>
    /// Creates an instance of a character 
    /// </summary>
    /// <param name="characterName">Character's name</param>
    /// <param name="baseHp">Character's base health point</param>
    /// <param name="baseAtk">Character's base attack</param>
    /// <param name="baseDef">Character's base </param>
    /// <param name="elementalMastery">Character's elementary mastery</param>
    /// <param name="elementalType">Character's elemental type</param>
    /// <param name="weaponType">Character's weapon type</param>
    /// <param name="rarity">Character's rarity</param>
    public Character(string characterName, uint baseHp, uint baseAtk, uint baseDef, float spd, uint Mastery,
        Element elementalType, Weapon_Type weaponType, Rarity rarity, uint energy_max)
    {
        character_name = characterName;
        base_hp = baseHp;
        base_atk = baseAtk;
        base_def = baseDef;
        base_spd = spd;
        mastery = Mastery;
        elemental_type = elementalType;
        weapon_type = weaponType;
        this.rarity = rarity;
        crit = new Randomizer();
        max_hp = base_hp;
        max_atk = base_atk;
        max_def = base_def;
        max_spd = base_spd;
        this.energy_max = energy_max;
        energy = 0;
        level = 1;
        status_fx = false;
    }
    
    
    /// <summary>
    /// Adds crit rate to allow your character to have a better chance to crit more
    /// </summary>
    /// <param name="critrate"></param>
    public void Plus_Crit_Rate(int critrate) 
    {
        Console.Write($"{character_name} Crit Rate increased by {critrate}% \n");
        crit.add_crit_rate(critrate);
    }

    /// <summary>
    /// Adds crit damage that amplifies damage by that percentage. 
    /// </summary>
    /// <param name="critdmg"></param>
    public void Plus_Crit_DMG(float critdmg)
    {
        Console.Write($"{character_name} Crit DMG increased by {critdmg * 100}% \n");
        crit.add_crit_dmg(critdmg);
    }
    
    /// <summary>
    /// Subtracts crit rate to allow your character to have a better chance to crit more
    /// </summary>
    /// <param name="critrate"></param>
    public void Sub_Crit_Rate(int critrate) 
    {
        Console.Write($"{character_name} Crit Rate decreased by {critrate}% \n");
        crit.sub_crit_rate(critrate);
    }

    /// <summary>
    /// Subtracts crit damage that amplifies damage by that percentage. 
    /// </summary>
    /// <param name="critdmg"></param>
    public void Sub_Crit_DMG(float critdmg)
    {
        Console.Write($"{character_name} Crit DMG decreased by {critdmg * 100}% \n");
        crit.sub_crit_dmg(critdmg);
    }

    /// <summary>
    /// Buffs the maximum HP of your character by multiplying the percentage by
    /// the BASE HP
    /// </summary>
    /// <param name="buffhp"></param>
    public void Buff_Max_HP(float buffhp)
    {
        max_hp += (uint)(base_hp*buffhp);
    }

    /// <summary>
    /// Buffs the maximum ATK of your character by multiplying the given percentage by the
    /// BASE ATK
    /// </summary>
    /// <param name="buffatk"></param>
    public void Buff_Max_ATK(float buffatk)
    {
        max_atk += (uint)(base_atk * buffatk);
    }

    /// <summary>
    /// Buffs the maximum DEF of your character by multiplying the given percentage by the
    /// BASE DEF
    /// </summary>
    /// <param name="buffdef"></param>
    public void Buff_Max_DEF(float buffdef)
    {
        max_def += (uint)(base_def * buffdef);
    }

    /// <summary>
    /// Adds to MAX SPD of your character by adding the speed to the total speed
    /// </summary>
    /// <param name="buffspd"></param>
    public void Add_Max_SPD(float addspd)
    {
        max_spd += addspd;
    }
    
    /// <summary>
    /// Buffs the maximum SPD of your character by multiplying by the base HP
    /// </summary>
    /// <param name="buffspd"></param>
    public void Buff_Max_SPD(float buffspd)
    {
        max_spd += (base_spd * buffspd);
    }
    
    /// <summary>
    /// This method will be added to the mastery bonus to the Hero's overall DMG
    /// </summary>
    /// <returns></returns>
    protected float Mastery_Multiplier()
    {
        float mastery_bonus = (5.0f * mastery) / (mastery + 1600);
        return mastery_bonus;
    }
    
    /// <summary>
    /// Level's up your character by one. Everytime your character levels up,
    /// character's Max HP is increased by 70% ATK is increased by 40%. 
    /// </summary>
    public virtual void Level_Up()
    {
        max_hp += (uint)(base_hp * 0.5+1000);
        max_atk += (uint)(base_atk * 0.4 + 400);
        level++;
    }

    /// <summary>
    /// This method equips the character's signature weapon and unlocks their buffs. 
    /// </summary>
    public abstract float Equip_Weapon();

    /// <summary>
    /// This method returns the elementaltype for your characters.
    /// </summary>
    /// <returns></returns>
    public Element get_ElementalType()
    {
        return elemental_type;
    }

    /// <summary>
    /// Getter for the Hero's SPD
    /// </summary>
    /// <returns></returns>
    public float get_SPD()
    {
        return max_spd;
    }

    /// <summary>
    /// This method retrieves the DEF MUL to mitigate enemy DMG
    /// </summary>
    /// <returns></returns>
    public float Defense_MUL()
    {
        return (float)(max_def/(max_def + Math.Pow(level,5) + 100));
    }

    /// <summary>
    /// This method is a getter for the Hero's HP
    /// </summary>
    /// <returns></returns>
    public uint get_HP()
    {
        return max_hp;
    }

    /// <summary>
    /// This method is a getter for the Hero's Name
    /// </summary>
    /// <returns></returns>
    public string get_Name()
    {
        return character_name;
    }
    
    /// <summary>
    /// This method is a geter for the Hero's ATK
    /// </summary>
    /// <returns></returns>
    public uint get_ATK()
    {
        return max_atk;
    }
    
    // CHARACTER ABILITIES BASED ON ATK BY DEFAULT
    public abstract void Talent();
    public abstract uint Normal();

    public abstract uint Skill();

    public abstract uint Ultimate();
}