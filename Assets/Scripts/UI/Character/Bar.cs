using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class Bar : MonoBehaviour
{
    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    public void ChangeBarValue(float value)
    {
        if (_image == null)
        {
            return;
        }

        _image.fillAmount = value;
    }
}
