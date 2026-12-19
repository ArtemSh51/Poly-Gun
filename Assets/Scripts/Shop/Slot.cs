using UnityEngine;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    [SerializeField] private GameObject _object;
    [SerializeField] private Toggle _toggle;
    [SerializeField] private Blocker _blocker;

    public GameObject GameObject => _object;
    public Toggle Toggle => _toggle;
    public Blocker Blocker => _blocker;
}
