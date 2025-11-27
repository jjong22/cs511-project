using UnityEngine;

public class StopTrigger : MonoBehaviour
{
    public ParticleSystem particleEffect;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Stop Effect");
        particleEffect.Stop();
    }
}