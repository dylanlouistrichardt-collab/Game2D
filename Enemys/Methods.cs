using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Enemys
{
    class Methods
    {
        //Damage calculator
        public static int dmgCal(int _dmg,int _armor,int _res)
        {
            int CalDmg = (_dmg - _armor) - _res;  
            return CalDmg;
        }
        // Using potion method
        public static void UsePotion(Player player, string PotionName, ref int stat)
        {
            var potion = player.PlayerPotions.FirstOrDefault(w => w.name == PotionName);

            if(potion == null)
            {
                Console.WriteLine($"You do not have {PotionName.ToLower()}");
                return;
            }
            Console.WriteLine($"You scrabble through your bag and open a {PotionName} to drink");
            stat += 5;
            if(stat > player.MaxHp)
            {
                stat = player.MaxHp;
            }
            player.PlayerPotions.Remove(potion);
            Console.WriteLine($"You have use a {PotionName}.");
        }
        //method to make reading a bit easier
        public static void WriteBad(string sent,bool bad)
        {
            if (bad)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(sent);
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(sent);
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        //Combat Attack Method
        public static void CombatAttack(Player player,Enemy enemy,bool inCombat)
        {
            Console.WriteLine($"You swing at the {enemy.name} with all your might");
            int cal1 = dmgCal(player.Damage, enemy.armor, ((int)enemy.ElementalResistance));
            Console.WriteLine($"You hit the {enemy.name} for {cal1} damage");
            enemy.hp -= cal1;
            if (enemy.hp > 0)
            {
                Console.WriteLine($"{enemy.name} has {enemy.hp} health remaining");
                switch (enemy.role)
                {
                    case Class.Warrior:
                        Console.WriteLine($"The {enemy.name} rushes toward you and swings at you");
                        break;
                    case Class.Range:
                        Console.WriteLine($"The {enemy.name} pulls bow and shots at you");
                        break;
                    case Class.Mage:
                        Console.WriteLine($"The {enemy.name} cast a spell and fires at you");
                        break;
                    case Class.Tank:
                        Console.WriteLine($"The {enemy.name} with heavy steps, swings at you with his club");
                        break;
                }
                int cal2 = dmgCal(enemy.damage, player.armor, ((int)player.resistance));
                Console.WriteLine($"The {enemy.name} hits you for {cal2} damage");
                player.hp -= cal2;
                if (player.hp <= 0)
                {
                    WriteBad("You have died", true);
                    Intro.intro();
                }
                else
                {
                    Console.WriteLine($"You have {player.hp} health remaining");
                }
            }else if(enemy.hp <= 0)
            {
                
                player.PlayerWeapons.Add(enemy.DropWeapon);
                player.money += enemy.dropMoney;
                player.experience += enemy.exp;
                WriteBad($"-{enemy.name} Has died-", false);
                Console.WriteLine($"{enemy.name} has dropped {enemy.DropWeapon.name}");
                Console.WriteLine($"{enemy.name} has dropped {enemy.dropMoney} Crystal");
                Console.WriteLine($"{enemy.name} has gained {enemy.exp} Experience");
                player.LvlUp();
                enemy = null;
                inCombat = false;
                if (!inCombat)
                {
                    Intro.display(player, enemy);
                }

            }
        }
        //Run Away Method
        public static void RunAway(Player player, Enemy enemy)
        {
            if (player.speed > enemy.speed)
            {
                Console.WriteLine("You grab all your possessions and get the hell out of there");
                Intro.display(player, enemy);
            }
            else
            {
                Console.WriteLine($"{enemy.name} blocks you from running away");
            }
        }
        //Withdraw and deposit
        public static void Deposit(Player player,ref int BankMoney, bool deposit)
        {
            if (deposit)
            {
                Console.Write("Money to deposit: ");
                string ans1 = Console.ReadLine();
                if (Convert.ToInt32(ans1) > player.money)
                {
                    Console.WriteLine("You don't have enough money");
                }
                else
                {
                    BankMoney += Convert.ToInt32(ans1);
                    player.money -= Convert.ToInt32(ans1);
                    Console.WriteLine($"{player.name} just deposited {ans1}");
                }
            }
            else if (!deposit)
            {
                Console.Write("Money to Withdrawal: ");
                string ans1 = Console.ReadLine();
                if (Convert.ToInt32(ans1) > BankMoney)
                {
                    Console.WriteLine("You cant withdrawal");
                }
                else
                {
                    BankMoney -= Convert.ToInt32(ans1);
                    player.money += Convert.ToInt32(ans1);
                    Console.WriteLine($"{player.name} just withdrawal {ans1}");
                }
            }
        }
        //Upgrade weapon method
        public static void UpgradeWeapon(Player player,Weapon weapon)
        {
            if(player.money >= weapon.UpgradeCost)
            {
                player.money -= weapon.UpgradeCost;
                weapon.dmg += 2;
                weapon.price *= 2;
                weapon.durability += 50;
                weapon.UpgradeCost *= 2;
                Console.WriteLine($"{weapon.name} has been upgraded");
            }
            else
            {
                Console.WriteLine("You dont have enough money");
            }
        }
        //Upgrade armor method
        public static void UpgradeArmor(Player player,Armor armor)
        {
            player.money -= armor.UpgradeCost;
            armor.def += 2;
            armor.price *= 2;
            armor.durability += 50;
            armor.UpgradeCost *= 2;
            Console.WriteLine($"{armor.name} has been upgraded");
        }
    }
}  
