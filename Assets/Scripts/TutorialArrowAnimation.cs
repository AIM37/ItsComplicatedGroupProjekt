using UnityEngine;

public class TutorialArrowAnimation : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.1f;
    [SerializeField] private float speed = 3f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * amplitude;

        transform.localPosition = startPosition 
            + new Vector3(0f, offset, 0f);
    }
}
