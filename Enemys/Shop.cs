using game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Enemys
{
    class Shop
    {
        static Methods methods = new Methods();
        //Main shop
        public static void shop(Player player, Enemy enemy)
        {
            Console.WriteLine("Welcome fellow Travelers, to my humble abo.");
            Console.WriteLine("We sell Weapons, armor and potions all.\n");
            while (true)
            {
                Console.WriteLine("+-------------------------+");
                Console.WriteLine("|(B)Buy|(S)Sell|(U)upgrade|");
                Console.WriteLine("+-------------------------+");
                Console.WriteLine("(1) Back");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    Intro.display(player, enemy);
                }
                else if (ans.ToLower() == "b" || ans.ToLower() == "buy")
                {
                    Buy(player, enemy);
                }
                else if (ans.ToLower() == "s" || ans.ToLower() == "sell")
                {
                    Sell(player, enemy);
                }
                else if (ans.ToLower() == "u" || ans.ToLower() == "upgrade")
                {
                    Upgrade(player, enemy);
                }
                else
                {
                    Console.WriteLine(">>Please select given options<<\n");
                }
            }
        }
        //Ui for Buying
        public static void Buy(Player player, Enemy enemy)
        {
            while (true)
            {
                Console.WriteLine("+------------------------------+");
                Console.WriteLine("|(W)Weapons|(P)Potions|(A)Armor|");
                Console.WriteLine("+------------------------------+");
                Console.WriteLine("(1)Back");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    shop(player, enemy);
                }
                else if (ans.ToLower() == "w" || ans.ToLower() == "weapons")
                {
                    buyWeapons(player, enemy);
                }
                else if (ans.ToLower() == "p" || ans.ToLower() == "potions")
                {
                    buyPotions(player, enemy);
                }
                else if (ans.ToLower() == "a" || ans.ToLower() == "armor")
                {
                    buyArmor(player, enemy);
                }
                else
                {
                    Console.WriteLine(">>Please select given options<<\n");
                }
            }
        }
        //Buy weapon method
        public static void buyWeapons(Player _player, Enemy enemy)
        {
            while (true)
            {
                List<Weapon> weapons = new List<Weapon>()
                {
                    new Weapon("Wooden Stick", 2, 25, 50, 100,ElementalType.none),
                    new Weapon("Rusty Sword", 3, 100, 100, 200,ElementalType.none),
                    new Weapon("Iron Sword", 5, 250, 200, 400, ElementalType.none)

                };
                Console.WriteLine("+-----------------------------------+");
                DisplayWeapons(weapons);
                Console.WriteLine("+-----------------------------------+");
                Console.WriteLine("(1)Back");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    shop(_player,enemy);
                }

                Weapon selectWeapon = weapons.FirstOrDefault(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));

                if (selectWeapon != null)
                {
                    if (_player.money >= selectWeapon.price)
                    {
                        _player.money -= selectWeapon.price;
                        Console.WriteLine($"Purchased {selectWeapon.name} for {selectWeapon.price}");
                        selectWeapon.price -= (int)(selectWeapon.price * 0.75);
                        _player.PlayerWeapons.Add(selectWeapon);
                    }
                    else
                    {
                        Console.WriteLine($"You do not have enough money to purchase {selectWeapon.name}.");
                    }

                }
                else
                {
                    Console.WriteLine($"There is no such weapon named {ans}.");
                }
            }
        }
        //Buy potion method
        public static void buyPotions(Player _player,Enemy enemy)
        {
            while (true)
            {
                List<Potion> potions = new List<Potion>()
                {
                    new Potion("Health potion",10,0,50),
                    new Potion("Mana potion",0,10,50)
                };
                Console.WriteLine("+-----------------------------------+");
                DisplayPotions(potions);
                Console.WriteLine("+-----------------------------------+");
                Console.WriteLine(" (1)Back");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    shop(_player,enemy);
                }
                Potion selectedPotion = potions.FirstOrDefault(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));
                if (selectedPotion != null)
                {
                    if (_player.money >= selectedPotion.price)
                    {
                        _player.money -= selectedPotion.price;
                        Console.WriteLine($"Purchased {selectedPotion.name} for {selectedPotion.price}");
                        selectedPotion.price -= (int)(selectedPotion.price * 0.75);
                        _player.PlayerPotions.Add(selectedPotion);
                    }
                    else
                    {
                        Console.WriteLine($"You do not have enough money to purchase {selectedPotion.name}.");

                    }
                }
                else
                {
                    Console.WriteLine($"There is no such weapon named {ans}.");
                }
            }
        }
        //Buy armor method
        public static void buyArmor(Player _player,Enemy enemy)
        {
            while (true)
            {
                List<Armor> armors = new List<Armor>
                {
                    new Armor("Leather armor",2,50,10,100),
                    new Armor("Iron armor",5,125,25,250)
                };
                Console.WriteLine("+-----------------------------------+");
                DisplayArmor(armors);
                Console.WriteLine("+-----------------------------------+");
                Console.WriteLine(" (1)Back");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    shop(_player, enemy);
                }
                Armor selectedArmor = armors.FirstOrDefault(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));
                if (selectedArmor != null)
                {
                    if (_player.money >= selectedArmor.price)
                    {
                        _player.money -= selectedArmor.price;
                        Console.WriteLine($"Purchased {selectedArmor.name} for {selectedArmor.price}");
                        selectedArmor.price -= (int)(selectedArmor.price * 0.75);
                        _player.PlayerArmor.Add(selectedArmor);
                    }
                    else
                    {
                        Console.WriteLine($"You do not have enough money to purchase {selectedArmor.name}.");
                    }
                }
                else
                {
                    Console.WriteLine($"There is no such weapon named {ans}.");

                }
            }
        }
        //Selling method
        public static void Sell(Player player,Enemy enemy)
        {
            while (true)
            {
                Console.WriteLine($" <+>{player.name} Inventory<+>");
                foreach (Weapon weapon in player.PlayerWeapons)
                {
                    Console.WriteLine($"    {weapon.name}({weapon.price})");
                }
                foreach (Potion potion in player.PlayerPotions)
                {
                    Console.WriteLine($"    {potion.name}({potion.price})");
                }
                foreach (Armor armor in player.PlayerArmor)
                {
                    Console.WriteLine($"    {armor.name}({armor.price})");
                }
                Console.WriteLine(" (1)Back");
                string ans = Console.ReadLine();
                var SelectedWeapon = player.PlayerWeapons.Find(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));
                var SelectedPotion = player.PlayerPotions.Find(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));
                var SelectedArmor = player.PlayerArmor.Find(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));
                Console.Clear();
                if (ans == "1")
                {
                    shop(player,enemy);
                    break;
                }
                if (SelectedWeapon != null)
                {
                    player.money += SelectedWeapon.price;
                    Console.WriteLine($"You have just sold your {SelectedWeapon.name} for {SelectedWeapon.price}");
                    player.PlayerWeapons.Remove(SelectedWeapon);
                }else if (SelectedPotion != null)
                {
                    player.money += SelectedPotion.price;
                    Console.WriteLine($"You have just sold your {SelectedPotion.name} for {SelectedPotion.price}");
                    player.PlayerPotions.Remove(SelectedPotion);
                }
                else if(SelectedArmor != null)
                {
                    player.money += SelectedArmor.price;
                    Console.WriteLine($"You have just sold your {SelectedArmor.name} for {SelectedArmor.price}");
                    player.PlayerArmor.Remove(SelectedArmor);
                }
                else
                {
                    Console.WriteLine($"You don't have {ans} in your inventory");
                }
            }
        }
        //Upgrading
        public static void Upgrade(Player player,Enemy enemy)
        {
            while (true)
            {
                foreach(Weapon weapon in player.PlayerWeapons)
                {
                    Console.WriteLine($"Upgrade {weapon.name} for {weapon.UpgradeCost}");
                }
                foreach(Armor armor in player.PlayerArmor)
                {
                    Console.WriteLine($"Upgrade {armor.name} for {armor.UpgradeCost}");
                }
                Console.WriteLine("(1)Back");
                string ans = Console.ReadLine();
                var SelectedWeapon = player.PlayerWeapons.Find(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));
                var SelectedArmor = player.PlayerArmor.Find(w => w.name.Equals(ans, StringComparison.OrdinalIgnoreCase));
                if(ans == "1")
                {
                    shop(player, enemy);
                }
                if(SelectedWeapon != null)
                {
                    Methods.UpgradeWeapon(player, SelectedWeapon);
                }
                else if (SelectedArmor != null)
                {
                    Methods.UpgradeArmor(player, SelectedArmor);
                }
                else
                {
                    Console.WriteLine($"You don't have {ans} in your inventory");
                }

            }

        }
        //Display Weapons
        public static void DisplayWeapons(List<Weapon> weapons)
        {
            foreach (Weapon weapon in weapons)
            {
                char fChar = weapon.name.ToLower()[0];
                Console.WriteLine($"({fChar}){weapon.name} for {weapon.price}");
            }
        }
        //Display Potions
        public static void DisplayPotions(List<Potion> potions)
        {
            foreach (Potion potion in potions)
            {
                char fChar = potion.name.ToLower()[0];
                Console.WriteLine($"({fChar}){potion.name} for {potion.price}");
            }
        }
        //Display Armor
        public static void DisplayArmor(List<Armor> armors)
        {
            foreach (Armor armor in armors)
            {
                char fChar = armor.name.ToLower()[0];
                Console.WriteLine($"({fChar}){armor.name} for {armor.price})");
            }
        }
    }   
}
