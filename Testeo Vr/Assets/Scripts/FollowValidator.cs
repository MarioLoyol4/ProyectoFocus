using UnityEngine;

public class FollowValidator : MonoBehaviour
{
    public float maxAngleDifference = 35f; 
    public string handTagToDetect = "PlayerLeftHand"; 
    
    // El cerebro leerá esta variable para saber si la mano está bien puesta
    public bool isCorrect = false; 

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(handTagToDetect)) 
        {
            float angleDifference = Quaternion.Angle(transform.rotation, other.transform.rotation);
            // Si el ángulo es menor al límite, isCorrect es true. Si no, es false.
            isCorrect = (angleDifference <= maxAngleDifference);
        }
    }

    // Si el jugador saca la mano de la caja, esCorrect se vuelve false automáticamente
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(handTagToDetect)) 
        {
            isCorrect = false;
        }
    }
}