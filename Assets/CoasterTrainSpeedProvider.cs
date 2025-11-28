using UnityEngine;
using Rollercoaster;

public class CoasterTrainSpeedProvider : MonoBehaviour, ISpeedProvider
{
    public CoasterTrain coasterTrain;

    public float GetSpeed()
    {
        if (coasterTrain == null)
            return 0f;

        return Mathf.Abs(coasterTrain.velocity);
    }
}
