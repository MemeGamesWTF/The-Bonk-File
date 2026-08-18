using System.Collections;
using UnityEngine;
using UnityEngine.XR;

public class BasePlayer : MonoBehaviour
{

    public GameObject bat;
    public GameObject top;
    public GameObject Side;
    public GameObject bam;

    public Animator SideAnimator;

    public AudioSource[] Bonk;
   // public Animator TopAnimator;

    public bool isHit = false;
   
    void Start()
    {

    }

    void Update()
    {
        if (!GameManager.Instance.GameState)
            return;

        CheckTapSide();

        //UPDATE LOGIC
    }

    private void CheckTapSide()
    {
        // Define your “middle” band as, say, the central 20% of screen width
        float centralBandWidth = 0;
        // — or, if you want it DPI?independent on different phones/tablets:
        // float dp = centralBandWidthDip * (Screen.dpi / 160f);

        // compute edges around the very center of the screen
        float leftEdge = (Screen.width - centralBandWidth) * 0.5f;
        float rightEdge = leftEdge + centralBandWidth;
        float midHeight = Screen.height * 0.5f;

        // Helper that takes an (x,y) and flips the bat accordingly
        void HandleRegion(float x, float y)
        {

            int clipIndex = Random.Range(0, Bonk.Length);
            AudioSource chosenBonk = Bonk[clipIndex];
            // LEFT
            if (x < leftEdge)
            {
                chosenBonk.Play();
                Side.SetActive(true);
                top.SetActive(false);
                isHit = true;
                SideAnimator.SetBool("IsHit", true);
                bam.SetActive(true);
                StartCoroutine(ResetSideHit());
                // flip around Y?axis
                bat.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                Debug.Log("Tapped LEFT – bat flipped 180°");
            }
            // RIGHT
            else if (x > rightEdge)
            {
                chosenBonk.Play();
                Side.SetActive(true);
                top.SetActive(false);
                isHit = true;
                SideAnimator.SetBool("IsHit", true);
                bam.SetActive(true);
                StartCoroutine(ResetSideHit());
                // face forward
                bat.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                Debug.Log("Tapped RIGHT – bat at 0°");
            }
            // MIDDLE (if you still want to detect top / bottom)
            else
            {
               /* if (y > midHeight)
                {
                    Side.SetActive(false);
                    top.SetActive(true);
                    isHit = true;
                  //  TopAnimator.SetBool("IsHit", true);
                  //  StartCoroutine(ResetSideHitTop());

                    Debug.Log("Tapped MIDDLE-TOP");
                }
                else
                {
                    Debug.Log("Tapped MIDDLE-BOTTOM");
                }*/
            }
        }

        // 1) Touch input (Mobile) – handle first to avoid duplicate mouse events
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                HandleRegion(touch.position.x, touch.position.y);
                return;
            }
        }

        // 2) Mouse / click input (Editor or Standalone)
        if (Input.GetMouseButtonDown(0))
        {
            HandleRegion(Input.mousePosition.x, Input.mousePosition.y);
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
               // isHit = false;
               /* SideAnimator.SetBool("IsHit", false);
                bam.SetActive(false);
                Debug.Log("Touch ended ? isHit = false");*/
            }
        }
        else
        {
            // Mouse?up (only if no touches)
            if (Input.GetMouseButtonUp(0))
            {
              //  isHit = false;
               /* SideAnimator.SetBool("IsHit", false);
                bam.SetActive(false);
                Debug.Log("Mouse released ? isHit = false");*/
            }
        }

        // StartCoroutine(ResetSideHit());
    }

   

    private IEnumerator ResetSideHit()
    {
        yield return new WaitForSeconds(0.3f);
        bam.SetActive(false);
       
        SideAnimator.SetBool("IsHit", false);
    }

    /* private IEnumerator ResetSideHitTop()
     {
         yield return new WaitForSeconds(0.5f);
         isHit = false;
         TopAnimator.SetBool("IsHit", false);
     }*/


   

    public void GameOver()
    {
        GameManager.Instance.GameOVer();
    }

    public void Reset()
    {

    }
}
