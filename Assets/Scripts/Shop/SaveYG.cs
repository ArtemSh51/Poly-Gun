using System.Collections.Generic;

namespace YG
{
    public partial class SavesYG
    {
        public float SavedExperience;
        public int SavedLevel;
        public int SavedMoney;

        public List<bool> InteractableGunToggles = new List<bool>();
        public List<bool> InteractableSkinToggles = new List<bool>();
    }
}