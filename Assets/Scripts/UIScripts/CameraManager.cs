using System.Collections;
using UnityEngine;

//Funktioniert nicht, weil irgendjemand unseren Raum in eine Ui verwandelt hat
public class CameraManager : MonoBehaviour
{
    public IEnumerator Shake(float duration, float strenght)
    {
        Vector3 originalPosition = transform.localPosition;
        float currentDuration = 0f;

        while (currentDuration < duration)
        {
            Vector2 offset = Random.insideUnitCircle * strenght;
            transform.localPosition = originalPosition + new Vector3(offset.x, offset.y, 0);

            currentDuration += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
    }
}
