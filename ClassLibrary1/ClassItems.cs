namespace Enemys
{
    public class Weapons
    {
        string name;
        int dmg;
        int mana;
        int price;

        public Weapons(string _name,int _dmg,int _mana,int price)
        {
            this.name = _name;
            this.dmg = _dmg;
            this.mana = _mana;
            this.price = price;
        }
    }

    public class armor
    {
        string name;
        int def;
        int mana;
        int price;

        public armor(string _name, int _def, int _mana, int price)
        {
            this.name = _name;
            this.def = _def;
            this.mana = _mana;
            this.price = price;
        }
    }
    public class item
    {
        string name;
        int hpGain;
        int manaGain;
        int price;

        public item(string _name, int _hpGain, int _manaGain, int price)
        {
            this.name = _name;
            this.hpGain = _hpGain;
            this.manaGain = _manaGain;
            this.price = price;
        }
    }
}
