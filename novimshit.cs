using UnityEngine;

namespace fuckvim
{
    public static class novimshit
    {
        public static bool hidevim()
        {
            Transform root = GameObject.Find("City_Pretty/12_11_VIM_Week").transform;

            foreach (Transform child in root)
            {
                if (child.name != "SnowGlobe_Experience")
                    child.gameObject.SetActive(false);
            }

            return true;
        }

        public static bool showsnow()
        {
            var city = GameObject.Find("City_Pretty").transform;
            foreach (Transform c in city.Find("2026_Holiday_City/PostVIMWeekOn"))
                c.gameObject.SetActive(true);

            var stage = city.Find("12_11_VIM_Week/SnowGlobe_Experience/SnowGlobe_Stage");
            stage.Find("VIMWeek").gameObject.SetActive(false);

            var post = stage.Find("PostVIMWeekOn");
            post.gameObject.SetActive(true);
            ((Behaviour)post.GetComponent("TitleDataActivation")).enabled = false;
            post.Find("SnowGlobe_Stage_GlassCracked").gameObject.SetActive(true);

            return true;
        }
    }
}
