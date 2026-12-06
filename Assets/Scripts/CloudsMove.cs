using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CloudsMove : MonoBehaviour
{
    [SerializeField] private UniversalAdditionalLightData lightData;
    [SerializeField] private float CloudSpeed;
    
    void Update()
    {
        lightData.lightCookieOffset = new Vector2((Time.time * CloudSpeed) % 40, lightData.lightCookieOffset.y);
    }
}
