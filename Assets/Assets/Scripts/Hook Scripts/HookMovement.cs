using Unity.VisualScripting;
using UnityEngine;
using System.Numerics;
using UnityEngine.UIElements;
using Vector3 = UnityEngine.Vector3;
using Quaternion = UnityEngine.Quaternion;


public class HookMovement : MonoBehaviour
{

    // Rotation
    public float minZ = -55f, maxZ = 55f;
    public float rotateSpeed = 5f;

    private float rotateAngle;
    private bool rotateRight;
    private bool canRotate;

    public float moveSpeed = 3f;
    private float initialMoveSpeed;

    public float minY = -2.5f;
    private float initialY;

    private bool moveDown;

    private RopeRenderer ropeRenderer;
    private HookScript hookScript;

    void Awake()
    {
        ropeRenderer = GetComponent<RopeRenderer>();
        hookScript = GetComponentInChildren<HookScript>();
    }

    void Start()
    {
        initialY = transform.position.y;
        initialMoveSpeed = moveSpeed;

        canRotate = true;
    }

    void Update()
    {
        Rotate();
        GetInput();
        MoveRope();
    }

    void Rotate()
    {
        if (!canRotate) return;

        if (rotateRight)
        {
            rotateAngle += rotateSpeed * Time.deltaTime;
        }
        else
        {
            rotateAngle -= rotateSpeed * Time.deltaTime;
        }

        transform.rotation = Quaternion.AngleAxis(rotateAngle, Vector3.forward);

        if (rotateAngle >= maxZ)
        {
            rotateRight = false;
        }
        else if (rotateAngle <= minZ)
        {
            rotateRight = true;
        }
    }

    void GetInput()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (canRotate)
            {
                canRotate = false;
                moveDown = true;

                SoundManager.instance.RopeStretch(true);
            }
        }
    }

    void MoveRope()
    {
        if (canRotate) return;

        if (!canRotate)
        {
            Vector3 temp = transform.position;

            if (moveDown)
            {
                temp -= transform.up * Time.deltaTime * moveSpeed;
            }
            else
            {
                temp += transform.up * Time.deltaTime * moveSpeed;
            }

            transform.position = temp;

            if (temp.y <= minY)
            {
                moveDown = false;
            }

            if (temp.y >= initialY)
            {
                canRotate = true;

                ropeRenderer.RenderLine(temp, false);

                moveSpeed = initialMoveSpeed;

                hookScript.OnPullEnd();

                SoundManager.instance.RopeStretch(false);
            }

            ropeRenderer.RenderLine(temp, true);
        }
    }

    public void HookAttachedItem()
    {
        moveDown = false;
    }
}
