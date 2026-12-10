namespace Desktoptale
{
    public class GlobalSettings
    {
        public bool ClickThroughMode { get; set; } = false;
        public bool EnableInteractionButton { get; set; } = true;
        public int DistractionLevel { get; set; } = 0;
        public int DistractionScale { get; set; } = 2;
        public string DistractionWindow { get; set; }
        public int TargetFramerate { get; set; } = -1;
    }
}