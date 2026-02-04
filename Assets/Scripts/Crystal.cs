using UnityEngine;

public class Crystal : MonoBehaviour
{
    [SerializeField] private ParticleSystem collectionVfx;


    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Crystal hit");
        if (other.attachedRigidbody)
            PlayCollectionEffect();
    }
    

    // Play this when a trigger collision with the robot is detected
    private void PlayCollectionEffect() 
    {
        Instantiate(collectionVfx, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
