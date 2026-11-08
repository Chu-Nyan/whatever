using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Whatever.UI
{
    public class PartyInventoryView : MonoBehaviour
    {
        public InventoryView PartyInven;
        public InventoryView[] MemberInvens;
        public TMP_Text[] MemberNames;
        [SerializeField]
        private Button _reloadBag;
        [SerializeField]
        private Button _savePreset;
        [SerializeField]
        private Button[] _presets;

        public event Action<int> PresetSlotClicked;
        public event Action PresetReloaded;
        public event Action PresetSaved;

        public void SetActiveMemberInven(bool value, int index)
        {
            MemberNames[index].gameObject.SetActive(value);
            MemberNames[index].gameObject.SetActive(value);
        }
    }
}
