using game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Enemys
{
    class Intro
    {
        //Intro
        public static void intro()
        {
            while (true)
            {
                Console.WriteLine("The story begins with a long daring adventure.");
                Console.WriteLine("Do you choose to start this daring adventure?");
                Console.WriteLine("Yes or No");
                string ans = Console.ReadLine();
                if (ans.ToLower() == "yes")
                {
                    Console.Clear();
                    Console.WriteLine("description of adventure*");
                    Console.WriteLine("You are now at the way point, good luck daring adventure");
                    Console.Write("Please sign your name here: ");
                    string name = Console.ReadLine();
                    Console.Clear();
                    Console.WriteLine("+================+");
                    Console.WriteLine($" Welcome, {name}");
                    Console.WriteLine("+================+");
                    Player player = new Player(name);
                    Enemy enemy = null;
                    display(player, enemy);
                }
                else if (ans.ToLower() == "no")
                {
                    Console.WriteLine("Then what are you doing in my Tavern...");
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine(">>Please type either yes or no<<\n");
                }
            }
        }
        //Display Ui
        public static void display(Player _player, Enemy enemy)
        {
            Console.WriteLine("+====================================+");
            Console.WriteLine("|(1) States                          |");
            Console.WriteLine("|(2) Bank                            |");
            Console.WriteLine("|(3) Shop                            |");
            Console.WriteLine("|(4) Inventory                       |");
            Console.WriteLine("|(5) Explore                         |");
            Console.WriteLine("+====================================+");
            string ans = Console.ReadLine();
            Console.Clear();
            switch (ans)
            {
                case "1":
                    statDisplay(_player, enemy);
                    break;
                case "2":
                    Money(_player, enemy);
                    break;
                case "3":
                    Shop.shop(_player, enemy);
                    break;
                case "4":
                    _player.inventory(_player,enemy);
                    break;
                case "5":
                    Methods.WriteBad("-Enemy encountered-",true);
                    enemy = Encounters.EncounterBasic();
                    Combat(_player, enemy);
                    break;
            }
        }
        //Status Display
        public static void statDisplay(Player _player, Enemy enemy)
        {
            while (true) 
            {
                _player.ShowStats();
                Console.WriteLine("(1) Back");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    display(_player, enemy);
                }
                else
                {
                    Console.WriteLine(">>Please select given options<<\n");
                }
            }            
        }
        //Bank to store money
        public static void Money(Player player, Enemy enemy)
        {
            int BankMoney = 0;
            while (true) 
            {
                Console.WriteLine("+===============================+");
                Console.WriteLine($"| {player.name} has {BankMoney} in the bank");
                Console.WriteLine($"| {player.name} has: {player.money} Crystal");
                Console.WriteLine($"| (D)Deposit");
                Console.WriteLine($"| (w)Withdrawal");
                Console.WriteLine("+===============================+");
                Console.WriteLine("(1) Back");
                string ans = Console.ReadLine();
                Console.Clear();
                if (ans == "1")
                {
                    display(player, enemy);
                }
                else if(ans.ToLower() == "d")
                {
                    Methods.Deposit(player,ref BankMoney, true);
                }
                else if (ans.ToLower() == "w")
                {
                    Methods.Deposit(player, ref BankMoney, false);
                }
                else
                {
                    Console.WriteLine(">>Please select given options<<\n");
                }
            }
        }
        //Combat display
        public static void CombatDisplay(Player player,Enemy enemy)
        {
            Console.WriteLine($"+==================+==============================+");
            Console.WriteLine($"|Select your attack|Health: {player.hp}");
            Console.WriteLine($"|1. Attack         |Mana:   {player.mana}");
            Console.WriteLine($"|2. Run away       |");
            Console.WriteLine($"|3. Show Inventory |");
            Console.WriteLine($"+==================+==============================+");
            Console.WriteLine($" {enemy.name}");
            Console.WriteLine($" {enemy.name} Health: {enemy.hp}");
            Console.WriteLine($" {enemy.name} Defense: {enemy.armor}");
        }
        //Combat generator
        public static void Combat(Player player,Enemy enemy)
        {
            bool inCombat = true;
            Console.WriteLine($" You are in combat with {enemy.name}");
            while (inCombat)
            {
                CombatDisplay(player, enemy);
                string ans = Console.ReadLine();
                Console.Clear();
                switch (ans)
                {
                    case "1":
                        Methods.CombatAttack(player, enemy, inCombat);
                        break;
                    case "2":
                        Methods.RunAway(player, enemy);
                        break;
                    case"3":
                        player.inventory(player, enemy);
                        break;
                }
            }
            display(player, enemy);
        }
    }
}