using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    Transform cam;
    Vector3 camStartPos;
    Vector2 distance;
    GameObject[] backgrounds;
    Material[] mat;
    float[] backSpeed;
    float farthestBack;

    [Range(0.01f, 0.05f)]
    public float parallaxSpeed;

    void Start()
    {
        cam = Camera.main.transform;
        camStartPos = cam.position;

        int backCount = transform.childCount;
        mat = new Material[backCount];
        backSpeed = new float[backCount];
        backgrounds = new GameObject[backCount];

        for (int i = 0; i < backCount; i++)
        {
            backgrounds[i] = transform.GetChild(i).gameObject;
            mat[i] = backgrounds[i].GetComponent<Renderer>().material;
        }

        BackSpeedCalculate(backCount);
    }

    void BackSpeedCalculate(int backCount)
    {
        for (int i = 0; i < backCount; i++)
        {
            float distanceFromCam = Mathf.Abs(backgrounds[i].transform.position.z - cam.position.z);
            if (distanceFromCam > farthestBack)
            {
                farthestBack = distanceFromCam;
            }
        }

        // Calcule la vitesse pour chaque layer
        for (int i = 0; i < backCount; i++)
        {
            float distanceFromCam = Mathf.Abs(backgrounds[i].transform.position.z - cam.position.z);
            backSpeed[i] = 1 - (distanceFromCam / farthestBack);
        }
    }

    private void FixedUpdate()
    {
        distance = new Vector2(cam.position.x - camStartPos.x, cam.position.y - camStartPos.y);
        transform.position = new Vector3(cam.position.x, cam.position.y, 0);

        for (int i = 0; i < backgrounds.Length; i++)
        {
            float speed = backSpeed[i] * parallaxSpeed;
            // Parallaxe en X et Y
            mat[i].SetTextureOffset("_MainTex", distance * speed);
        }
    }
}