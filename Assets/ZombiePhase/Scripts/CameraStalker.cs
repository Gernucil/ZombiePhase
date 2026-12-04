using UnityEngine;

public class CameraStalker : MonoBehaviour
{
    private Camera _camera;
    [SerializeField] private Transform player;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new(0, 10, -10); // Смещение камеры относительно игрока

    private Vector3 velocity = Vector3.zero;
    private void Start()
    {
        _camera = GetComponent<Camera>();        
    }

    private void LateUpdate() 
    {
        if (player == null) return;
        Vector3 targetPosition = new(player.position.x + offset.x, 
                                     offset.y, 
                                     player.position.z + offset.z);
        _camera.transform.position = Vector3.SmoothDamp(_camera.transform.position, targetPosition, ref velocity, smoothSpeed * Time.deltaTime);
    }   

    private void GetMouseClickPosition()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {

        }
    }
}
