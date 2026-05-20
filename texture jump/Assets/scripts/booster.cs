using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class booster : MonoBehaviour
{
    public float rotateSpeed;
    public float pulseSpeed;
    public float pulseAmount;

    private Vector3 startScale;





    // Start is called before the first frame update
    void Start()
    {
        startScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed *  Time.deltaTime);
        float pulse= 1f + Mathf.Sin(Time.time * pulseSpeed) *pulseAmount;
        transform.localScale = startScale * pulse;
    }
}
