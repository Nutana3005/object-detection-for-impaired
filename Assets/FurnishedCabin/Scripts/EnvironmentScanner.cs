using UnityEngine;
using TMPro;
using System.Collections;

public class EnvironmentScanner : MonoBehaviour
{
    [Header("Scan Settings")]
    public float scanDuration = 5f;

    [Header("UI")]
    public TMP_Text scanText;

    private bool scanCompleted = false;

    void Start()
    {
        StartCoroutine(StartScanning());
    }

    IEnumerator StartScanning()
    {
        scanCompleted = false;

        if (scanText != null)
            scanText.text = "Scanning environment...";

        Debug.Log("Environment scanning started.");

        float timer = 0f;

        while (timer < scanDuration)
        {
            timer += Time.deltaTime;

            float remaining = scanDuration - timer;

            if (scanText != null)
            {
                scanText.text =
                    "Scanning environment...\n" +
                    "Processing spatial data: " +
                    remaining.ToString("F1") + " s";
            }

            yield return null;
        }

        scanCompleted = true;

        if (scanText != null)
            scanText.text = "3D environment ready";

        Debug.Log("Environment scanning completed.");
        Debug.Log("Simulated 3D environment reconstruction ready.");

        // Keep the message visible for 3 seconds
        yield return new WaitForSeconds(3f);

        if (scanText != null)
            scanText.text = "";
    }

    public bool IsScanCompleted()
    {
        return scanCompleted;
    }
}