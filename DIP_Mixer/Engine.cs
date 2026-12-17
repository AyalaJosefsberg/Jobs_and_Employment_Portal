using System;
using System.Collections.Generic;
using System.Text;

namespace DIP_Mixer
{
    public class Engine: IEngine
    {
        public int Degem { get; set; }
        public int RPM { get; set; }
        public Engine(int degem, int RPM)
        {
            Degem = degem;
            this.RPM = RPM;
        }
        public void On()
        {
            Console.WriteLine("The engine is running.");
        }
    }
}
