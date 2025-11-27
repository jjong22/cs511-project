using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class WindController : MonoBehaviour
{
    public float windStrength = 5f;
    public float windChangeSpeed = 0.5f;
    public float windVariation = 2f;

    private ParticleSystem ps;
    private ParticleSystem.ForceOverLifetimeModule forceModule;

    private void Start()
    {
        ps = GetComponent<ParticleSystem>();
        forceModule = ps.forceOverLifetime;
        forceModule.enabled = true;
    }

    private void Update()
    {
        // Y 방향만 Perlin Noise로 변하도록 설정
        float x = (Mathf.PerlinNoise(0f, Time.time * windChangeSpeed) - 0.5f) * windVariation;
        float y = (Mathf.PerlinNoise(0f, Time.time * windChangeSpeed) - 0.5f) * windVariation;

        // Y 방향만 적용
        Vector3 windDir = new Vector3(-x, y, 0f).normalized * windStrength;

        // Force over Lifetime 적용
        forceModule.x = new ParticleSystem.MinMaxCurve(windDir.x);
        forceModule.y = new ParticleSystem.MinMaxCurve(windDir.y);
        forceModule.z = new ParticleSystem.MinMaxCurve(0f);
    }
}
