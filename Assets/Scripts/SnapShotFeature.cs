using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class SnapshotFeature : MonoBehaviour
{
    [Header("UI References")]
    public Button captureButton;
    public GameObject captureFeedback; // “Saved!” text or panel

    private string savePath;

    void Start()
    {
        // Ask for permission on Android
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite))
            Permission.RequestUserPermission(Permission.ExternalStorageWrite);
#endif

        // Choose save folder
#if UNITY_ANDROID
        savePath = Path.Combine("/storage/emulated/0/Pictures", "FaceFilterApp");
#else
        savePath = Path.Combine(Application.persistentDataPath, "Snapshots");
#endif

        if (!Directory.Exists(savePath))
            Directory.CreateDirectory(savePath);

        if (captureButton != null)
            captureButton.onClick.AddListener(() => StartCoroutine(CaptureAndSave()));
    }

    IEnumerator CaptureAndSave()
    {
        yield return new WaitForEndOfFrame(); // Wait until frame is done rendering

        // Make sure camera renders before capture
        yield return null;

        // Create Texture from screen
        Texture2D screenshot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenshot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenshot.Apply();

        string fileName = "AR_Snapshot_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
        string filePath = Path.Combine(savePath, fileName);

        File.WriteAllBytes(filePath, screenshot.EncodeToPNG());
        Destroy(screenshot);

        Debug.Log("✅ Screenshot saved to: " + filePath);

#if UNITY_ANDROID
        // Refresh gallery so image appears
        using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using (AndroidJavaClass mediaScanner = new AndroidJavaClass("android.media.MediaScannerConnection"))
            {
                mediaScanner.CallStatic("scanFile", activity, new string[] { filePath }, null, null);
            }
        }
#endif

        if (captureFeedback != null)
        {
            captureFeedback.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            captureFeedback.SetActive(false);
        }
    }
}
