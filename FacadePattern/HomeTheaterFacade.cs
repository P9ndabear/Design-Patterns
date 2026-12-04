namespace FacadePattern
{
    internal class HomeTheaterFacade
    {
        private Amplifier amp;
        private DvdPlayer dvd;
        private PopcornPopper popper;
        private Projector projector;
        private Screen screen;
        private TheaterLights lights;

        public HomeTheaterFacade(Amplifier amp, DvdPlayer dvd, PopcornPopper popper,
                                 Projector projector, Screen screen, TheaterLights lights)
        {
            this.amp = amp;
            this.dvd = dvd;
            this.popper = popper;
            this.projector = projector;
            this.screen = screen;
            this.lights = lights;
        }

        public void WatchMovie(string movie)
        {
            Console.WriteLine("Watching movie");
            popper.On();
            popper.Pop();
            lights.Dim(67);
            screen.Down();
            projector.On();
            projector.SetInput(dvd);
            projector.WideScreenMode();
            amp.On();
            amp.SetDvd(dvd);
            amp.SetSurroundSound();
            amp.SetVolume(424);
            dvd.On();
            dvd.Play(movie);
        }

        public void EndMovie()
        {
            Console.WriteLine();
            Console.WriteLine("Ending movie");
            popper.Off();
            lights.On();
            screen.Up();
            projector.Off();
            amp.Off();
            dvd.Stop();
            dvd.Eject();
            dvd.Off();
        }
    }
}