using UnityEngine;

public class MoneyKeeper : MonoBehaviour
{
    [SerializeField] private int _value;

    public int Value => _value;
}
