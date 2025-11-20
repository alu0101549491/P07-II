using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class TV : MonoBehaviour
{
    private Material tvMaterial;
    private Material backupMaterial;
    private WebCamTexture camTexture;
    public int captureCounter = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;
        backupMaterial = new Material(tvMaterial);
        camTexture = new WebCamTexture();
        WebCamDevice[] devices = WebCamTexture.devices;
        if (devices.Length > 0)
        {
            camTexture = new WebCamTexture(devices[0].name);
            Debug.Log("Using webcam: " + devices[0].name);
        }
        else
        {
            Debug.LogWarning("No webcam found!");
        }

    }

    void Update()
    {
        if (Input.GetKey(KeyCode.S))
        {
            camTexture.Play();
            tvMaterial.mainTexture = camTexture;
        }
        if (Input.GetKey(KeyCode.P))
        {
            camTexture.Pause();
        }
        if (Input.GetKey(KeyCode.X))
        {
            string folderPath = Application.dataPath + "/Snapshots";
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string savePath = folderPath + "/snapshot_" + captureCounter + ".png";

            Texture2D snapshot = new Texture2D(camTexture.width, camTexture.height);
            snapshot.SetPixels(camTexture.GetPixels());
            snapshot.Apply();

            File.WriteAllBytes(savePath, snapshot.EncodeToPNG());
            Debug.Log("Snapshot saved to: " + savePath);

            captureCounter++;
        }
    }
}
