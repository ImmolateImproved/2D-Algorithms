using UnityEngine;

public class Rotations : MonoBehaviour
{
    public Vector3 eulerAngle;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var quaternion = Quaternion.Euler(eulerAngle);
            transform.right = quaternion * transform.right;
        }
    }
}
