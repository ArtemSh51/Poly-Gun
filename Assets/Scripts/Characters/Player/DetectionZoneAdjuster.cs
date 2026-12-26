using UnityEngine;

public class DetectionZoneAdjuster : MonoBehaviour
{
    private const float Coefficient = 2;

    [SerializeField] private SpiritDetector _spiritDetector;
    [SerializeField] private SpriteRenderer _circle;

    private void Awake()
    {
        float diameter = _spiritDetector.Radius * Coefficient;

        _circle.transform.localScale = new Vector2(diameter, diameter);
    }
}
