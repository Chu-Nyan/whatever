using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Whatever.UI
{
    public class ItemInfoView : MonoBehaviour
    {
        [SerializeField]
        private RawImage _image;
        [SerializeField]
        private TMP_Text _name;
        [SerializeField]
        private TMP_Text _option;
        [SerializeField]
        private TMP_Text _desc;

        public void SetEmpty()
        {
            Set(null, string.Empty, string.Empty, string.Empty);
        }

        public void Set(Texture texture, string name, string option, string desc)
        {
            _image.texture = texture;
            _name.text = name;
            _option.text = option;
            _desc.text = desc;
        }
    }
}
