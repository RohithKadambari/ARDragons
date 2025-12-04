using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DragonController : MonoBehaviour
{
    [SerializeField] private float DragonSpeed;
    private Rigidbody rigidbody;
    private FixedJoystick fixedJoystick;

    private void OnEnable()
    {
        fixedJoystick = GetComponent<FixedJoystick>();
        rigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float xval = fixedJoystick.Horizontal;
        float yval = fixedJoystick.Vertical;

        Vector3 movement = new Vector3(xval, 0, yval);

        rigidbody.velocity = movement * DragonSpeed;
        if (xval != 0 && yval != 0)
        {
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, Mathf.Atan2(xval, yval) * Mathf.Rad2Deg, transform.eulerAngles.z);
        }
    }
}
