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

        public static bool showsnow()
        {
            Transform root = GameObject.Find("City_Pretty/2026_Holiday_City/PostVIMWeekOn").transform;

            for (int i = 0; i < root.childCount; i++)
                root.GetChild(i).gameObject.SetActive(true);

            return true;
        }
    }
}
