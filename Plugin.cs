using BepInEx;

namespace fuckvim
{
    [BepInPlugin("mrtyalet.fuckvim", "fuckvim", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Update()
        {
            if (novimshit.hidevim() & novimshit.showsnow())
                enabled = false;
        }
    }
}
