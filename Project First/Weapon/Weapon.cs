namespace Project_First;

public abstract class Weapon
{
    private Weapon_Type _type;
    public string weapon_name;
    protected bool is_activated;
    protected uint base_atk;
    protected dynamic main_buff;
    protected float base_buff;

    public Weapon()
    {
        base_buff = 0;
    }
    
    /// <summary>
    /// This method creates an instance of a weapon. The weapon will have a BASE ATK and a MAIN BUFF.
    /// The Main buff can give any necessary buffs. The weapon buff will also give a base BUFF as well as a Mastery Bonus
    /// </summary>
    /// <param name="name">Name of Weapon</param>
    /// <param name="base_atk">Base ATK 542-742</param>
    /// <param name="mainbuff">MAIN STAT BUFF</param>
    /// <param name="buff">Base buff of the weapon</param>
    /// <param name="type">Type of Weapon</param>
    public Weapon(string name, uint base_atk, dynamic mainbuff, float buff, Weapon_Type type)
    {
        weapon_name = name;
        this.base_atk = base_atk;
        main_buff = mainbuff;
        base_buff = buff;
        _type = type;
        is_activated = false;
    }

    public abstract bool Weapon_Activation();
    public abstract uint get_base_atk();

    public abstract float get_base_buff();

    public abstract dynamic get_main_buff();
    public abstract float Weapon_Mastery_Bonus();
}