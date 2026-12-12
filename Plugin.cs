using BepInEx;

namespace fuckvim
{
    [BepInPlugin("mrtyalet.fuckvim", "fuckvim", "1.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Update()
        {
            novimshit.hidevim();
            novimshit.showsnow();
        }
    }
}
