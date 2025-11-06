using UnityEngine;

[RequireComponent(typeof(PlatformShrinker))]
public class RimParticlesDriver : MonoBehaviour
{
    public ParticleSystem rimPS;
    public Gradient colorOverTime = new Gradient()
    {
        colorKeys = new GradientColorKey[]
        {
            new GradientColorKey(Color.white, 0f),
            new GradientColorKey(new Color(1f, 0.8f, 0.2f), 1f)
        },
        alphaKeys = new GradientAlphaKey[]
        {
            new GradientAlphaKey(0.3f, 0f),
            new GradientAlphaKey(0.0f, 1f)
        }
    };

    public AnimationCurve rateCurve = AnimationCurve.Linear(0, 15f, 1, 60f); // más partículas al final

    private PlatformShrinker shrinker;
    private ParticleSystem.MainModule main;
    private ParticleSystem.EmissionModule emission;

    void Awake()
    {
        shrinker = GetComponent<PlatformShrinker>();
        if (rimPS != null)
        {
            main = rimPS.main;
            emission = rimPS.emission;
        }
    }

    void Update()
    {
        if (rimPS == null || shrinker == null) return;

        // t 0..1 del encogimiento:
        // calculamos a partir de la escala X (como la plataforma usa escala X=Z=radio actual)
        float t = 1f - Mathf.InverseLerp(shrinker.startRadius, shrinker.endRadius, transform.localScale.x);

        // Subir/variar rate
        emission.rateOverTime = rateCurve.Evaluate(t);

        // Tintar color del sistema
        var col = colorOverTime.Evaluate(t);
        main.startColor = col;
    }
}
