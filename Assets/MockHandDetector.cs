using UnityEngine;

public class MockHandDetector : MonoBehaviour, IHandDetector
{
    private bool handVisible = false;

    public bool Detect(byte[] rgb, int width, int height)
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            handVisible = true;
            Debug.Log("[MockHandDetector] El ALGILANDI (H)");
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            handVisible = false;
            Debug.Log("[MockHandDetector] El KAYBOLDU (J)");
        }

        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Ended && t.tapCount == 2)
            {
                handVisible = !handVisible;
                Debug.Log("[MockHandDetector] El TOGGLE (Double Tap)");
            }
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0) && Input.GetMouseButtonDown(0))
        {
            handVisible = !handVisible;
            Debug.Log("[MockHandDetector] El TOGGLE (Mouse Double Click)");
        }
#endif

        return handVisible;
    }
}
