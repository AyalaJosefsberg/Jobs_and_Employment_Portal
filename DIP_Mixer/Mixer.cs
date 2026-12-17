namespace DIP_Mixer
{
    public class Mixer
    {
        //ללא תלות
        public IEngine engine { get; set; }
        public Mixer(IEngine engine)
        {
            this.engine = engine;
        }
        public void MakeCake()
        {      
            engine.On();
        }

        //עם תלות
        //public Engine engine { get; set; }
        //public Mixer(Engine engine)
        //{
        //    this.engine= engine;
        //}
        //public void MakeCake()
        //{
        //    if (engine == null)
        //        engine=new Engine(13,45);
        //    engine.On();
        //}
    }
}
