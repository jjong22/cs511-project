using UnityEngine;

public class WindZoneTrigger : MonoBehaviour
{
    public ParticleSystem particleEffect;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("in third zone");
       particleEffect.Play();  
    }
}
