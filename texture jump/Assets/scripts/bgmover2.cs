using UnityEngine;

public class bgmover2 : MonoBehaviour
{
    public Transform[] backgrounds;
    public Camera cam;

    private float tileWidth;
    private float tileHeight;

    public float overlap = 0.05f;

    void Start()
    {
        SpriteRenderer sr = backgrounds[0].GetComponent<SpriteRenderer>();

        tileWidth = sr.bounds.size.x;
        tileHeight = sr.bounds.size.y;
    }

    void Update()
    {
        Vector3 c = cam.transform.position;

        foreach (Transform t in backgrounds)
        {
            Vector3 p = t.position;

            float w = tileWidth - overlap;
            float h = tileHeight - overlap;

            if (c.x - p.x > w)
                p.x += w * 2f;
            else if (p.x - c.x > w)
                p.x -= w * 2f;

            if (c.y - p.y > h)
                p.y += h * 2f;
            else if (p.y - c.y > h)
                p.y -= h * 2f;

            t.position = p;
        }
    }
}