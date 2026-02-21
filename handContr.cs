using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class handContr : MonoBehaviour
{

    public Camera cam;
    GameObject ButtE; 
    GameObject box; 
    GameObject hand; 

    Transform boxTr;
    Transform handTr;

    Rigidbody boxRb;
    Rigidbody handRb;


    // Start is called before the first frame update
    void Start()
    {
        ButtE = GameObject.Find("ButtE");
        box = GameObject.Find("box");
        hand = GameObject.Find("hand");

        boxTr = box.GetComponent<Transform>();

        handTr = hand.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        ButtE.SetActive(false);
        Debug.DrawRay(cam.transform.position, cam.transform.forward * 4f, Color.red);
        RaycastHit touch; 
        if(Physics.Raycast(cam.transform.position, cam.transform.forward, out touch, 4)){
            if(touch.transform.gameObject.tag == "box"){
                ButtE.SetActive(true);
                if(Input.GetKeyDown("e")){
                    print("lellee");
                    if(box.GetComponent<Rigidbody>()){
                        Destroy(box.GetComponent<Rigidbody>());
                    }
                    boxTr.position = handTr.position;
                    boxTr.rotation = handTr.rotation;
                    boxTr.SetParent(handTr);
                }
            }
       
        } 
        if(Input.GetKeyDown("f"))
        {
            Debug.Log("бросил");

            boxTr.SetParent(null);
            boxRb = box.AddComponent<Rigidbody>();
            boxRb.AddForce(cam.transform.forward * 700f);
        }
    }
}
