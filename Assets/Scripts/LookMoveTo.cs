using UnityEngine;
using TMPro; 

public class LookMoveTo : MonoBehaviour
{
    public GameObject ground;
    public Transform infoBubble;

  
    private TextMeshProUGUI infoText;

    void Start()
    {
        if (infoBubble != null)
        {
            infoText = infoBubble.Find("Text").GetComponent<TextMeshProUGUI>();
        }
    }

    void Update()
    {
        Transform camera = Camera.main.transform;
        Ray ray;
        RaycastHit[] hits;
        GameObject hitObject;

        ray = new Ray(camera.position, camera.rotation * Vector3.forward);
        hits = Physics.RaycastAll(ray);

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit hit = hits[i];
            hitObject = hit.collider.gameObject;

            if (hitObject == ground)
            {
                if (infoBubble != null)
                {
                    infoText.text = "X: " + hit.point.x.ToString("F2") +
                                    " Z: " + hit.point.z.ToString("F2");

                    infoBubble.LookAt(camera.position);
                    infoBubble.Rotate(0, 180f, 0);
                }
                transform.position = hit.point;
            }
        }
    }
}