using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotator : MonoBehaviour
{
    public new Renderer renderer;
    public playermovement playermovement;
    public float angle;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ManageRotation();
    }

    private void ManageRotation()
    {
        if (!playermovement.isGrounded())
            PlayerNotGrounded();
        else
            PlayerGrounded();
    }



    public void PlayerNotGrounded()
    {
        renderer.transform.localEulerAngles += Vector3.forward * Time.deltaTime * angle;
    }



    public void PlayerGrounded()
    {

    }


}
