using UnityEngine;

public class FeverMessage : MonoBehaviour
{

    [SerializeField] private float speed;
    [SerializeField] private float phaseOffset;
    [SerializeField] private float maxAngle;

    private void Update()
    {
        float wave = Mathf.Sin(Time.time * speed + phaseOffset);
        float angle = wave * maxAngle;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

}
