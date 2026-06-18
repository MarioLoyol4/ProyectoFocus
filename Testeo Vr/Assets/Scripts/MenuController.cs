using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField] private OVRHand manoIzquierda;
    [SerializeField] private OVRHand manoDerecha;
    [SerializeField] private float tiempoMantenido = 2f;

    private float temporizador = 0;


    void Update()
    {
        bool fiable = manoIzquierda.IsTracked && manoDerecha.IsTracked && manoIzquierda.HandConfidence == OVRHand.TrackingConfidence.High && manoDerecha.HandConfidence == OVRHand.TrackingConfidence.High;

        bool pinchIzquierda = manoIzquierda.GetFingerIsPinching(OVRHand.HandFinger.Index);
        bool pinchDerecha = manoDerecha.GetFingerIsPinching(OVRHand.HandFinger.Index);

        if (fiable && pinchDerecha && pinchIzquierda)
        {
            temporizador+= Time.deltaTime;
            if (temporizador > tiempoMantenido)
            {
                SalirDeLaAplicacion();
            }
        } else
        {
            temporizador = 0;
        }
    }


    public void SalirDeLaAplicacion()
    {

        Debug.Log("Cerrando la aplicación VR...");

        // Esta línea cierra la aplicación compilada (en las gafas VR)
        Application.Quit();

        // Estas líneas detienen el modo "Play" si lo estás probando en el Editor de Unity
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

}