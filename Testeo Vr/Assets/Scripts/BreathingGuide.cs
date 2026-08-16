using System.Collections;
using UnityEngine;

public class BreathingGuide : MonoBehaviour
{
    public bool isActive = false; // El Manager controlará esto

    [Header("Tiempos (En Segundos)")]
    public float moveDuration = 2f;
    public float rotateDuration = 0.5f;
    
    [Header("Distancia y Rotación")]
    public float height = 0.5f;
    public Vector3 palmUpRotation; 
    public Vector3 palmDownRotation;

    private Vector3 startPos;
    private Vector3 topPos;

    void Start()
    {
        startPos = transform.position;
        topPos = startPos + new Vector3(0, height, 0);
        transform.rotation = Quaternion.Euler(palmUpRotation);
        StartCoroutine(BreathingRoutine());
    }

    IEnumerator BreathingRoutine()
    {
        while (true)
        {
            yield return StartCoroutine(MoveOnly(topPos, moveDuration));
            yield return StartCoroutine(RotateOnly(palmDownRotation, rotateDuration));
            yield return StartCoroutine(MoveOnly(startPos, moveDuration));
            yield return StartCoroutine(RotateOnly(palmUpRotation, rotateDuration));
        }
    }

    IEnumerator MoveOnly(Vector3 targetPos, float duration)
    {
        Vector3 initialPos = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            if (!isActive) { yield return null; continue; } // CONGELA EL MOVIMIENTO

            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(initialPos, targetPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.position = targetPos;
    }

    IEnumerator RotateOnly(Vector3 targetRot, float duration)
    {
        Quaternion initialRot = transform.rotation;
        Quaternion finalRot = Quaternion.Euler(targetRot);
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            if (!isActive) { yield return null; continue; } // CONGELA LA ROTACIÓN

            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            transform.rotation = Quaternion.Slerp(initialRot, finalRot, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.rotation = finalRot;
    }
}