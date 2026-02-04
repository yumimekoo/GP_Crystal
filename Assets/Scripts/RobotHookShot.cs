using UnityEngine;

public class RobotHookShot : MonoBehaviour
{
    [SerializeField] private new HookShotRenderer renderer;
    [SerializeField] private InputHandler input;

    [Header("Raycast Refs")]
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask hookableLayers; // layer um zu verhindern die crystals etc. gehookt werden 
    [SerializeField] private float raycastDistance = 200f; // distance für den cast 

    [Header("Spring")] 
    [SerializeField] private float spring = 120f;
    [SerializeField] private float damper = 10f;
    [SerializeField] private SpringJoint joint;

    private void Awake()
    {
        if (!cam) cam = Camera.main;
        
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedBody = null;
        joint.spring = 0f;
        joint.damper = damper;
    }
    
    private void OnEnable()
    {
        input.HookShotPressed += StartHookShot;
        input.HookShotReleased += EndHookShot;
    }

    private void OnDisable()
    {
        input.HookShotPressed -= StartHookShot;
        input.HookShotReleased -= EndHookShot;
    }
    
    private void StartHookShot()
    {
        Debug.Log("Hookshot at" + input.MousePosition);
        Ray ray = cam.ScreenPointToRay(input.MousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance, hookableLayers, QueryTriggerInteraction.Ignore))
        {
            Debug.Log("Hit");
            joint.connectedAnchor = hit.point;
            
            //float currentDistance = Vector3.Distance(transform.position, hit.point);
            //joint.maxDistance = currentDistance * 0.6f; // nicht distance sondern ab wann spring joint nicht mehr ist 
            //joint.minDistance = 0f;
            
            joint.spring = spring;
            joint.damper = damper;
            
            // visualize debug this, brauch ich nicht hab ich eben gesehen
            renderer.DrawLineTo(hit.point);
        }
    }

    private void EndHookShot()
    {
        joint.spring = 0f;
        renderer.Hide();
    }

}