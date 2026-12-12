using UnityEngine;

namespace fuckvim
{
    public static class novimshit
    {
        public static bool hidevim()
        {
            GameObject root = GameObject.Find("City_Pretty/12_11_VIM_Week");

            root.SetActive(false);
            return true;
        }
    }
}
