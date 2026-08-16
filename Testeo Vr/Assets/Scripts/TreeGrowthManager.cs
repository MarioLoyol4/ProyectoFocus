using UnityEngine;
using UnityEngine.UI; // Necesario para la UI antigua (Text)

public class TreeGrowthManager : MonoBehaviour
{
    [Header("Sensores y Guías")]
    public FollowValidator leftHandSensor;
    public FollowValidator rightHandSensor;
    public BreathingGuide leftGuide;  // Para poder pausarlas
    public BreathingGuide rightGuide; // Para poder pausarlas

    [Header("El Árbol / Cilindro")]
    public Transform treeCylinder;
    
    [Header("Configuración de Fases")]
    public int currentPhase = 0;
    public int maxPhases = 4;
    public float timePerPhase = 30f; 
    
    [Header("Tiempos de Espera")]
    public float initialCooldown = 3f;
    public float breakBetweenPhases = 3f;

    public Vector3[] phaseScales = new Vector3[] {
        new Vector3(1, 1, 1),      
        new Vector3(1.2f, 2f, 1.2f),   
        new Vector3(1.5f, 3f, 1.5f),   
        new Vector3(1.8f, 4f, 1.8f),   
        new Vector3(2f, 5f, 2f)      
    };

    [Header("UI de Desarrollador")]
    public Text devUI_Text; // Arrastra tu texto aquí

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip successSound;
    public AudioClip failSound;

    // Máquina de estados
    public enum GameState { InitialCooldown, Playing, PhaseBreak, Completed }
    public GameState currentState = GameState.InitialCooldown;

    private float progressTimer = 0f;
    private float graceTimer = 0f;
    private float gracePeriod = 1.0f;
    private float stateTimer = 0f;
    private bool wasGrowing = false;

    void Start()
    {
        stateTimer = initialCooldown;
        SetGuidesActive(false); // Congela las manos al inicio
    }

    void Update()
    {
        UpdateUI(); // Actualiza los textos de testing

        switch (currentState)
        {
            case GameState.InitialCooldown:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    currentState = GameState.Playing;
                    SetGuidesActive(true); // Arranca las manos
                }
                break;

            case GameState.Playing:
                HandlePlayingState();
                break;

            case GameState.PhaseBreak:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    currentState = GameState.Playing;
                    SetGuidesActive(true); // Reanuda las manos
                }
                break;
        }
    }

    void HandlePlayingState()
    {
        if (leftHandSensor.isCorrect && rightHandSensor.isCorrect)
        {
            wasGrowing = true;
            graceTimer = gracePeriod;
            progressTimer += Time.deltaTime;
            
            float t = progressTimer / timePerPhase;
            treeCylinder.localScale = Vector3.Lerp(phaseScales[currentPhase], phaseScales[currentPhase + 1], t);

            if (progressTimer >= timePerPhase)
            {
                currentPhase++;
                progressTimer = 0f;
                wasGrowing = false;
                
                if (successSound != null) audioSource.PlayOneShot(successSound);

                if (currentPhase >= maxPhases)
                {
                    currentState = GameState.Completed;
                    SetGuidesActive(false); // Fin de la app
                }
                else
                {
                    currentState = GameState.PhaseBreak;
                    stateTimer = breakBetweenPhases;
                    SetGuidesActive(false); // Congela para el descanso
                }
            }
        }
        else
        {
            if (wasGrowing && progressTimer > 0)
            {
                graceTimer -= Time.deltaTime;
                if (graceTimer <= 0)
                {
                    wasGrowing = false;
                    progressTimer = 0f;
                    if (failSound != null) audioSource.PlayOneShot(failSound);
                }
            }

            if (!wasGrowing)
            {
                treeCylinder.localScale = Vector3.Lerp(treeCylinder.localScale, phaseScales[currentPhase], Time.deltaTime * 2f);
            }
        }
    }

    void SetGuidesActive(bool active)
    {
        if (leftGuide != null) leftGuide.isActive = active;
        if (rightGuide != null) rightGuide.isActive = active;
    }

    void UpdateUI()
    {
        if (devUI_Text == null) return;

        if (currentState == GameState.InitialCooldown)
            devUI_Text.text = $"Iniciando experiencia en: {Mathf.Ceil(stateTimer)}s";
        else if (currentState == GameState.PhaseBreak)
            devUI_Text.text = $"¡Fase {currentPhase} completada!\nToma un respiro: {Mathf.Ceil(stateTimer)}s";
        else if (currentState == GameState.Completed)
            devUI_Text.text = "¡EXPERIENCIA COMPLETADA!\nÁrbol crecido al máximo.";
        else
            devUI_Text.text = $"Fase actual: {currentPhase + 1} / {maxPhases}\nTiempo en postura: {progressTimer:F1}s / {timePerPhase}s";
    }
}