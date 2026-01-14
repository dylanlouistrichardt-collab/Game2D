using game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enemys
{
    class Encounters
    {
        private static Random r = new Random(); //Randomizer 
        //Encounters General
        public static Enemy EncounterBasic()
        {

            List<Weapon> weapons = Weapon.GetWeapon();
            List<Enemy> enemies = new List<Enemy>()
            {
                new Enemy("Goblin",15,1.00f,2,0,0,r.Next(10,50),r.Next(15,50),Class.Warrior,weapons[r.Next(0,2)]),
                new Enemy("Goblin Wizard",10,0.90f,4,0,0,r.Next(15,50), r.Next(10, 50),Class.Mage,weapons[r.Next(0,2)]),
                new Enemy("Goblin Archer",15,1.20f,3,0,0,r.Next(15,50), r.Next(10, 50),Class.Range,weapons[r.Next(0, 2)]),
                new Enemy("Goblin Tank",20,0.80f,5,0,0,r.Next(30,50), r.Next(10, 50),Class.Tank,weapons[r.Next(0, 2)]),
                new Enemy("Bandit",15,1.50f,2,0,0,r.Next(20,50), r.Next(10, 50),Class.Warrior,weapons[r.Next(0, 2)])
            };
            int enemy = r.Next(enemies.Count);
            return enemies[enemy];
        }
        //Encounter bosses
        //Encounter Tools
    }
}
