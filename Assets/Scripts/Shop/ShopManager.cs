// Gunz — fresh Unity restart. Store screen logic (stub for M1, full at M2/M3).
// Separate Store screen: scrollable grid, tap to preview on male/female base,
// Equip saves the chosen outfit (PlayerPrefs) and loads it on start.
// All items free in this build — fan recreation, no real-money shop.
using UnityEngine;

namespace Gunz.Shop
{
    public class ShopManager : MonoBehaviour
    {
        private const string SaveKey = "gunz_equipped_set";

        public string EquippedSetId { get; private set; } = "clan_war";
        public string PreviewSetId { get; private set; } = "clan_war";
        public bool PreviewFemale { get; private set; } = true;

        void Start()
        {
            EquippedSetId = PlayerPrefs.GetString(SaveKey, "clan_war");
            PreviewSetId = EquippedSetId;
        }

        public void PreviewSet(string setId)
        {
            PreviewSetId = setId;
            // M2: swap outfit pieces on the preview fighter (male + female base).
        }

        public void TogglePreviewSex() { PreviewFemale = !PreviewFemale; }

        public void EquipPreviewed()
        {
            EquippedSetId = PreviewSetId;
            PlayerPrefs.SetString(SaveKey, EquippedSetId);
            PlayerPrefs.Save();
        }
    }
}
