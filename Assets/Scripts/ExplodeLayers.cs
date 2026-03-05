using System.Collections.Generic;
using UnityEngine;

public class ExplodeLayers : MonoBehaviour
{
    public List<Transform> layers = new List<Transform>();
    public float distance = 0.1f;
    public float speed = 5f;

    private bool isExploded = false;
    private Dictionary<Transform, Vector3> originalPositions = new Dictionary<Transform, Vector3>();
    public ParticleSystem particleExplode;

    void Start()
    {
        foreach (Transform layer in layers)
        {
            originalPositions[layer] = layer.localPosition;
        }
    }

    void Update()
    {
        AnimateLayers();

        if (Input.GetKeyDown(KeyCode.R))
        {
            ToggleExplode();
        }
    }

    public void ToggleExplode()
    {
        isExploded = !isExploded;
        if (isExploded && particleExplode != null)
        {
            particleExplode.Play();
        }
    }

    void AnimateLayers()
    {
        for (int i = 0; i < layers.Count; i++)
        {
            Transform layer = layers[i];

            Vector3 target;

            if (isExploded)
            {
                
                target = originalPositions[layer] + Vector3.up * distance * (i + 1);
                
            }
            else
            {
                target = originalPositions[layer];
            }

            layer.localPosition = Vector3.Lerp(
                layer.localPosition,
                target,
                Time.deltaTime * speed
            );
        }
    }
}
