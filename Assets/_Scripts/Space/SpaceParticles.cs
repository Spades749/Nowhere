using UnityEngine;

public class SpaceParticles : MonoBehaviour
{
    [Header("Particle Settings")]
    [SerializeField] private GameObject dustParticlePrefab;
    [SerializeField] private int particleCount = 50;
    [SerializeField] private float particleSpawnRadius = 30f;
    [SerializeField] private Vector2 particleSpeedRange = new Vector2(0.1f, 0.5f);
    [SerializeField] private Vector2 particleSizeRange = new Vector2(0.1f, 0.3f);

    private Transform playerTransform;
    private ParticleSystem.Particle[] particles;
    private ParticleSystem particleSystem;

    private void Start()
    {
        CreateParticleSystem();

        var shipController = FindObjectOfType<ShipController>();
        if (shipController != null)
        {
            playerTransform = shipController.transform;
        }
    }

    private void CreateParticleSystem()
    {
        GameObject psObj = new GameObject("SpaceDustParticles");
        psObj.transform.SetParent(transform);
        psObj.transform.localPosition = Vector3.zero;

        particleSystem = psObj.AddComponent<ParticleSystem>();
        var main = particleSystem.main;
        main.loop = true;
        main.startLifetime = Mathf.Infinity;
        main.startSpeed = 0f;
        main.maxParticles = particleCount;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = particleSystem.emission;
        emission.rateOverTime = 0;

        var renderer = psObj.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = -100;

        particles = new ParticleSystem.Particle[particleCount];
        for (int i = 0; i < particleCount; i++)
        {
            particles[i].position = Random.insideUnitCircle * particleSpawnRadius;
            particles[i].startSize = Random.Range(particleSizeRange.x, particleSizeRange.y);
            particles[i].startColor = new Color(1f, 1f, 1f, Random.Range(0.3f, 0.8f));
            particles[i].remainingLifetime = Mathf.Infinity;
        }

        particleSystem.SetParticles(particles, particleCount);
    }

    private void Update()
    {
        if (playerTransform == null || particleSystem == null)
            return;

        for (int i = 0; i < particleCount; i++)
        {
            Vector3 offset = particles[i].position - playerTransform.position;

            if (offset.magnitude > particleSpawnRadius)
            {
                Vector2 randomPos = Random.insideUnitCircle.normalized * particleSpawnRadius;
                particles[i].position = playerTransform.position + new Vector3(randomPos.x, randomPos.y, 0);
            }
        }

        particleSystem.SetParticles(particles, particleCount);
    }
}