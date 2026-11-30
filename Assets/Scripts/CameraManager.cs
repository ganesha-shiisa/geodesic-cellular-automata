using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Camera[] cameras;
    [SerializeField] private int initialIndex = 0;

    private int currentIndex;

    public Camera ActiveCamera
    {
        get
        {
            if (cameras == null || cameras.Length == 0) return null;
            if (currentIndex < 0 || currentIndex >= cameras.Length) return null;
            return cameras[currentIndex];
        }
    }

    private void Start()
    {
        if (cameras == null || cameras.Length == 0)
        {
            Debug.LogWarning("CameraManager: カメラが設定されていません。");
            return;
        }

        SetActiveCamera(Mathf.Clamp(initialIndex, 0, cameras.Length - 1));
    }

    // UI Button の OnClick() から呼ぶ用（2台ならA→B→Aと循環、3台以上でもOK）
    public void CycleCamera()
    {
        if (cameras == null || cameras.Length == 0) return;

        int nextIndex = (currentIndex + 1) % cameras.Length;
        SetActiveCamera(nextIndex);
    }

    // 特定のカメラ番号を指定したい場合用
    public void SetActiveCamera(int index)
    {
        if (cameras == null || index < 0 || index >= cameras.Length) return;
        if (cameras[index] == null) return;

        currentIndex = index;

        for (int i = 0; i < cameras.Length; i++)
        {
            Camera cam = cameras[i];
            if (cam == null) continue;

            bool isActive = (i == currentIndex);
            cam.enabled = isActive;

            // カメラに付いている AudioListener も連動させる
            if (cam.TryGetComponent<AudioListener>(out var listener))
            {
                listener.enabled = isActive;
            }
        }
    }
}