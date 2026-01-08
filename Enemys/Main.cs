using Enemys;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.Marshalling;
using System.Xml;
using System.Xml.Linq;

namespace game
{
    class Game
    {
        static void Main(string[] args)
        {
            Intro intro = new Intro();
            intro.intro();
        }
    }
}