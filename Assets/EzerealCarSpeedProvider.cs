using UnityEngine;
using Ezereal;

public class EzerealCarSpeedProvider : MonoBehaviour, ISpeedProvider
{
    public EzerealCarController carController;

    public float GetSpeed()
    {
        if (carController == null)
            return 0f;

        return carController.currentSpeed;
    }
}
