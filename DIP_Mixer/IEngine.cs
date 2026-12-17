using System;
using System.Collections.Generic;
using System.Text;

namespace DIP_Mixer
{
    public interface IEngine
    {
        public int Degem { get; set; }
        public int RPM { get; set; }
        public void On();
    }
}
