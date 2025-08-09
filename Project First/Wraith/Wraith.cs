using System.Net.Sockets;
using System.Runtime.InteropServices.Marshalling;

namespace Project_First.Wraith;

public abstract class Wraith
{
    protected string wraith_name;
    protected uint max_hp;
    protected uint max_atk;
    protected uint max_def;
    protected uint current_hp;
    protected uint current_atk;
    protected uint current_def;
    protected int level;
    public Dictionary<Element, float> resistance;
    protected float base_spd;
    protected float current_spd;
    private uint status_fx;
    protected int ai_level;
    

    /// <summary>
    /// Creates an instance of a Wraith with a randomized stats and has a 10% resistance to all type of damage. 
    /// </summary>
    public Wraith()
    {
        Random rand = new Random();
        max_hp = (uint)rand.Next(10000, 54000);
        max_atk = (uint)rand.Next(300, 1000);
        max_def = (uint)rand.Next(900, 1300);
        level = 90;
        base_spd = 90;
        ai_level = 0;
        current_spd = base_spd;
        current_hp = max_hp;
        current_atk = max_atk;
        current_def = max_def;
        resistance = new Dictionary<Element, float>();
        resistance.Add(Element.Aerial,0.1f);
        resistance.Add(Element.Neptune,0.1f);
        resistance.Add(Element.Blitz,0.1f);
        resistance.Add(Element.Terra,0.1f);
        resistance.Add(Element.Flames,0.1f);
       
    }

    /// <summary>
    /// Creates an instance of Wraith with a given name. This instance must be provided a Dictionary filled with
    /// every element and their resistance percentage.
    /// <b>The ai_level also MUST be less than the level. Otherwise, they will be swapped autonomously</b> 
    /// </summary>
    /// <param name="wraithName"></param>
    /// <param name="maxHp"></param>
    /// <param name="maxAtk"></param>
    /// <param name="maxDef"></param>
    /// <param name="level"></param>
    /// <param name="resistance"></param>
    /// <param name="baseSpd"></param>
    /// <param name="ailevel"></param>
    public Wraith(string wraithName, uint maxHp, uint maxAtk, uint maxDef, int level, Dictionary<Element, float> resistance, uint baseSpd, int aiLevel)
    {
        wraith_name = wraithName;
        max_hp = maxHp;
        max_atk = maxAtk;
        max_def = maxDef;
        this.level = level;
        this.resistance = resistance;
        base_spd = baseSpd;
        ai_level = aiLevel;
        // Ensure aiLevel does not exceed level (swap if necessary)
        if (aiLevel > level)
        {
            (this.level, this.ai_level) = (aiLevel, level); // Modern C# tuple swap
        }
    }

    public abstract uint Attack();
    
    public float get_SPD()
    {
        return current_spd;
    }
    
    public float Defense_MUL()
    {
        return current_def/(float)(ai_level + level + current_def);
    }

    public uint get_HP()
    {
        return current_hp;
    }

    public string get_Name()
    {
        return wraith_name;
    }
}