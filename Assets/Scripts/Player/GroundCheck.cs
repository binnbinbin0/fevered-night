using UnityEngine;

public class GroundCheck : MonoBehaviour
{

    [SerializeField] private LayerMask platformLayerMask;
    [SerializeField] private float slopeCheckDistance;

    public bool isGrounded;



    // nahh fuck it dude
    // i hate this shit

    //public bool isOnSlope;
    //public Vector2 slopeNormalPerp;
    //private float slopeDownAngle;
    //private float slopeDownAngleOld;
    //private void SlopeCheck()
    //{
    //    SlopeCheckVertical();
    //}

    //private void SlopeCheckVertical()
    //{
    //    RaycastHit2D hit = Physics2D.Raycast(foot.position, Vector2.down, slopeCheckDistance, platformLayerMask);
        
    //    if (hit)
    //    {
    //        slopeNormalPerp = Vector2.Perpendicular(hit.normal).normalized;
    //        slopeDownAngle = Vector2.Angle(hit.normal, Vector2.up);


    //        if (slopeDownAngle != slopeDownAngleOld)
    //        {
    //            isOnSlope = true;
    //        }

    //        slopeDownAngleOld = slopeDownAngle;
    //    }
    //}


    // Triggers

    private void OnTriggerStay2D(Collider2D collider)
    {
        isGrounded = collider != null && (((1 << collider.gameObject.layer) & platformLayerMask) != 0);       

    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        isGrounded = false;
    }


}
