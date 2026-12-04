using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class MoverPC : MonoBehaviour
{
    [SerializeField] private Camera _camera;    
    //[SerializeField] private float _movementVelocity;
    //[SerializeField] private float _rotateSpeed;

    private NavMeshAgent _agent;
    [SerializeField] private float _distance;
    
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();        
    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Vector3 screenPositionClicked = Mouse.current.position.value;
            Ray ray = _camera.ScreenPointToRay(screenPositionClicked);
            if (Physics.Raycast(ray.origin, ray.direction * _distance, out RaycastHit hitInfo, _distance))
            {
                if (hitInfo.point != null)
                {
                    _agent.SetDestination(hitInfo.point);
                }
            }
        }
    }
}

