using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class CameraSwitch : MonoBehaviour
{
    [SerializeField] GameObject firstCam;
    [SerializeField] GameObject secondCam;
    [SerializeField] Color triggerColor = Color.green;
    GameObject pointForward;

     int visual = 0;

    private void Start()
    {
        pointForward = transform.GetChild(0).gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            firstCam.SetActive(false);
            secondCam.SetActive(true);

            SwitchCams();

            Debug.Log("Switch");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Collider[] hitColliders = new Collider[1];

            hitColliders = Physics.OverlapSphere(other.transform.position, other.GetComponent<CapsuleCollider>().radius, 1 << 6);
            Collider hit = hitColliders[0];

                if (hit.gameObject != pointForward && visual == 1)
                {
                    firstCam.SetActive(false);
                    secondCam.SetActive(true);
                    SwitchCams();
                    Debug.Log("Exit");

                }
                else if(hit.gameObject == pointForward && visual == 0)
                {
                  firstCam.SetActive(false);
                  secondCam.SetActive(true);
                  SwitchCams();
                }
            
            
        }

        
    }

    private void SwitchCams()
    {
        GameObject tempCam;
        tempCam = firstCam;
        firstCam = secondCam;
        secondCam = tempCam;
        visual = (visual == 0) ? 1 : 0;
    }



#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        DrawGizmos();
    }

    protected void DrawGizmos()
    {
        BoxCollider _boxCollider = GetComponent<BoxCollider>();
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = triggerColor;
        Gizmos.DrawCube(_boxCollider.center, _boxCollider.size);
        Gizmos.matrix = Matrix4x4.identity;
    }

#endif

    /*[DrawGizmo(GizmoType.NonSelected)]
    static void DrawTriggerZone(CameraSwitch zoneSwitch,GizmoType gizmoType)
    {
        BoxCollider collider = zoneSwitch.GetComponent<BoxCollider>();
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(zoneSwitch.transform.position,collider.size);
    }*/


}
