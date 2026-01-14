using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace Enemys
{
    //Player class
    class Player
    {
        //Field for Player
        public List<Weapon> PlayerWeapons;
        public List<Potion> PlayerPotions;
        public List<Armor> PlayerArmor;
        public string name;
        public int MaxHp = 20;
        public int hp;
        public float speed;
        public int Damage;
        public int armor;
        public int mana;
        public float resistance;
        public int experience;
        public int money;
        public int lvl = 1;
        public int expNeed = 100;
        public int maxBag = 20;
        public int bag = 0;
        //Constructer for default state
        public Player(string _name) //basic states
        {
            name = _name;
            hp = 20;
            speed = 1.00f;
            Damage = 5;
            armor = 0;
            mana = 0;
            resistance = 0;
            experience = 0;
            money = 1000;
            PlayerWeapons = new List<Weapon>();
            PlayerPotions = new List<Potion>();
            PlayerArmor = new List<Armor>();
        }
        //Player stats ui display
        public void ShowStats()
        {
            Console.WriteLine("        Player Stats        ");
            Console.WriteLine("+==========================*>");
            Console.WriteLine($"| Name: {name}");
            Console.WriteLine($"| Level: {lvl}");
            Console.WriteLine($"| Money: {money}");
            Console.WriteLine($"| Health: {hp}");
            Console.WriteLine($"| Mana: {mana}");
            Console.WriteLine($"| Speed: {speed}");
            Console.WriteLine($"| Damage: {Damage}");
            Console.WriteLine($"| Armor: {armor}");
            Console.WriteLine($"| Resistance: {resistance}");
            Console.WriteLine($"| Exp till level up - ({experience}/{expNeed})");
            Console.WriteLine("+==========================*>");
        }
        //Level up method
        public void LvlUp()
        {   
            if( experience > expNeed)
            {
                Methods.WriteBad(" *You have leveled up*",false);
                lvl++;
                expNeed = 100 * lvl;
                MaxHp += 5;
                hp = MaxHp;
                Damage += 2;
            }
        }
        //Player inventory
        public void inventory(Player player,Enemy enemy)
        {
            while (true)
            {
                Console.WriteLine("      <+>Inventory<+>     ");
                Console.WriteLine("<+>------------------------<+>");
                if (PlayerWeapons.Count == 0 && PlayerPotions.Count == 0)
                {
                    Console.WriteLine("   No items in bag");
                }
                else
                {
                    //Displays weapons
                    foreach (Weapon weapon in PlayerWeapons)
                    {
                        Console.WriteLine($"   {weapon.name}({weapon.price})");
                    }
                    //Displays potions
                    foreach (Potion potion in PlayerPotions)
                    {
                        Console.WriteLine($"   {potion.name}({potion.price})");
                    }
                    //Display armor
                    foreach(Armor armor in PlayerArmor)
                    {
                        Console.WriteLine($"   {armor.name}({armor.price})");
                    }
                }
                Console.WriteLine("<+>------------------------<+>");
                Console.WriteLine("(1)Back");
                Console.WriteLine("(2)Use item");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    if(enemy != null)
                    {
                        Intro.Combat(player, enemy);
                    }
                    else
                    {
                        Intro.display(player, enemy);
                    }
                    break;
                }
                else if(ans == "2")
                {
                    Console.WriteLine("(1)Back");
                    Console.WriteLine("(2)Use health potion");
                    Console.WriteLine("(3)Use mana potion");
                    string ans2 = Console.ReadLine();
                    Console.Clear();
                    if(ans2 == "1")
                    {
                        player.inventory(player, enemy);
                        break;
                    }
                    else if(ans2 == "2")
                    {
                        Methods.UsePotion(player,"Health potion",ref player.hp);
                    }
                    else if(ans2 == "3")
                    {
                        Methods.UsePotion(player,"Mana potion",ref player.mana);
                    }
                    else
                    {
                        Console.WriteLine(">>Please Select given options<<\n");
                    }
                }
                else
                {
                    Console.WriteLine(">>Please select given options<<\n");
                }

            }
        }
    }
    //Enemy class
    public class Enemy
    {
        //fields of enemy
        public string name;
        public int hp;
        public float speed;
        public int damage;
        public int armor;
        public ElementalType ElementalResistance;
        public int dropMoney;
        public int exp;
        public Class role;
        public Weapon DropWeapon;
        //Constructor of enemy
        public Enemy(string _name, int _hp, float _speed, int _damage, int _armor, ElementalType _ElementalResistance, int _dropMoney, int _exp, Class role, Weapon dropWeapon)
        {
            name = _name;
            hp = _hp;
            speed = _speed;
            damage = _damage;
            armor = _armor;
            this.ElementalResistance = _ElementalResistance;
            dropMoney = _dropMoney;
            exp = _exp;
            this.role = role;
            this.DropWeapon = dropWeapon;
        }
    }
    //Potion class
    public class Potion
    {
        //field of potion
        public string name;
        public int hpGain;
        public int manaGain;
        public int price;
        //Constructor of potion
        public Potion(string _name, int _hpGain, int _manaGain, int _price)
        {
            name = _name;
            hpGain = _hpGain;
            manaGain = _manaGain;
            price = _price;
        }

        public static List<Potion> GetPotions()
        {
            List<Potion> potions = new List<Potion>()
            {
                new Potion("Health potion",10,0,50),
                new Potion("Mana potion",0,10,50)
            };
            return potions;
        }
    }
    //Weapon class
    public class Weapon
    {
        //fields for weapon
        public string name;
        public int dmg;
        public int price;
        public int durability;
        public int UpgradeCost;
        public ElementalType Element;
        //Constructor for weapon
        public Weapon(string _name, int _dmg, int _price, int _durability, int _upgradeCost, ElementalType _Elemen)
        {
            name = _name;
            dmg = _dmg;
            price = _price;
            durability = _durability;
            UpgradeCost = _upgradeCost;

        }

        public static List<Weapon> GetWeapon()
        {
            List<Weapon> weapons = new List<Weapon>()
            {
            new Weapon("Wooden Stick", 2, 25, 50, 100,ElementalType.none),
            new Weapon("Rusty Sword", 3, 100, 100, 200,ElementalType.none),
            new Weapon("Iron Sword", 5, 250, 200, 400, ElementalType.none)
            };
            return weapons;
        }
    }
    //Armor class
    public class Armor
    {
        //Fields for armor
        public string name;
        public int def;
        public int price;
        public int durability;
        public int UpgradeCost;
        //Constructer for armor
        public Armor(string _name, int _def, int _price, int _durability, int _upgradeCost)
        {
            name = _name;
            def = _def;
            price = _price;
            durability = _durability;
            UpgradeCost = _upgradeCost;
        }

        public static List<Armor> GetArmors()
        {
            List<Armor> armors = new List<Armor>
            {
                new Armor("Leather armor",2,50,10,100),
                new Armor("Iron armor",5,125,25,250)
            };
            return armors;
        }
    }

    public enum ElementalType
    {
        none,
        Fire,
        water,
        Earth,
        Electric
    }

    public enum Class
    {
        Range,
        Warrior,
        Tank,
        Mage,
        Boss
    }
}
