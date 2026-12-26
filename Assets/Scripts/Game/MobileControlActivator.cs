using UnityEngine;
using YG;

public class MobileControlActivator : MonoBehaviour
{
    [SerializeField] private GameObject _mobileController;
    private void Awake()
    {
        if (YG2.envir.isMobile)
        {
            _mobileController.SetActive(true);
        }
        else
        {
            _mobileController.SetActive(false);
        }
    }
}
