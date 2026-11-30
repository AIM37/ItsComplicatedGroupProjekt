using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    [Header("Lieferung Einstellungen")]
    [SerializeField] private float deliveryTime = 10f;
    [SerializeField] private Transform deliveryPoint;
    private readonly List<GameObject> pendingItems = new();

    [Header("Anzeige an der Haustür")]
    [SerializeField] private GameObject timerBackground;
    [SerializeField] private TMP_Text doorTimerText;
    [SerializeField] private GameObject checkmark;
    [SerializeField] private float checkmarkDuration = 2f;

    private Coroutine checkmarkCoroutine;

    private class ActiveDelivery
    {
        public GameObject itemPrefab;
        public float remainingTime;
    }

    private readonly List<ActiveDelivery> activeDeliveries = new List<ActiveDelivery>();

    private void Start()
    {
        timerBackground.SetActive(false);
        checkmark.SetActive(false);
    }

    public void Deliver(GameObject itemPrefab)
    {
        if (itemPrefab == null || deliveryPoint == null)
        {
            Debug.LogWarning("Item-Prefab oder Lieferpunkt fehlt!");
            return;
        }

        activeDeliveries.Add(new ActiveDelivery
        {
            itemPrefab = itemPrefab,
            remainingTime = deliveryTime
        });
    }

    private void Update()
    {
        if (activeDeliveries.Count == 0)
        {
            timerBackground.SetActive(false);
            return;
        }

        float maxRemaining = 0f;

        for (int i = activeDeliveries.Count - 1; i >= 0; i--)
        {
            activeDeliveries[i].remainingTime -= Time.deltaTime;

            if (activeDeliveries[i].remainingTime <= 0f)
            {
                pendingItems.Add(activeDeliveries[i].itemPrefab);
                activeDeliveries.RemoveAt(i);
            }
            else if (activeDeliveries[i].remainingTime > maxRemaining)
            {
                maxRemaining = activeDeliveries[i].remainingTime;
            }
        }

        if (activeDeliveries.Count > 0)
        {
            timerBackground.SetActive(true);
            checkmark.SetActive(false);

            int displaySeconds = Mathf.CeilToInt(maxRemaining);
            doorTimerText.text = displaySeconds.ToString();
        }
        else
        {
            timerBackground.SetActive(false);

            if (checkmarkCoroutine != null)
            {
                StopCoroutine(checkmarkCoroutine);
            }

            checkmarkCoroutine = StartCoroutine(ShowCheckmark());
        }
    }

    private IEnumerator ShowCheckmark()
    {
        checkmark.SetActive(true);

        yield return new WaitForSeconds(checkmarkDuration);

        checkmark.SetActive(false);

        foreach (GameObject item in pendingItems)
        {
            SpawnDeliveredItem(item);
        }

        pendingItems.Clear();

        checkmarkCoroutine = null;
    }


    private void SpawnDeliveredItem(GameObject itemPrefab)
    {
        GameObject spawned = Instantiate(
            itemPrefab,
            deliveryPoint.position,
            deliveryPoint.rotation
        );

        StartCoroutine(PopDeliveredItem(spawned.transform));
    }

    private IEnumerator PopDeliveredItem(Transform target)
    {
        if (target == null) yield break;

        Vector3 baseScale = target.localScale;
        Vector3 peakScale = baseScale * 1.4f;
        float halfDuration = 0.12f;

        float t = 0f;
        while (t < halfDuration)
        {
            if (target == null) yield break;
            t += Time.deltaTime;
            target.localScale = Vector3.Lerp(baseScale * 0.2f, peakScale, t / halfDuration);
            yield return null;
        }

        t = 0f;
        while (t < halfDuration)
        {
            if (target == null) yield break;
            t += Time.deltaTime;
            target.localScale = Vector3.Lerp(peakScale, baseScale, t / halfDuration);
            yield return null;
        }

        if (target != null)
        {
            target.localScale = baseScale;
        }
    }

    public float GetDeliveryTime()
    {
        return deliveryTime;
    }

    public bool HasActiveDeliveries()
    {
        return activeDeliveries.Count > 0;
    }
}
