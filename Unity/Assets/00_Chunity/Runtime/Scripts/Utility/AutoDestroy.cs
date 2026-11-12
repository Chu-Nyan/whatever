using UnityEngine;

namespace Chunity.Utility
{
    [DefaultExecutionOrder(-999)]
    public class AutoDestroy : MonoBehaviour
    {
        public void Awake()
        {
            Destroy(gameObject);
        }
    }
}
