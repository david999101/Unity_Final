using UnityEngine;
using UnityEngine.AI;

public class ClickToMove : MonoBehaviour
{
    private NavMeshAgent _navAgent;
    void Start()
    {
        _navAgent = GetComponent<NavMeshAgent>();
    }


    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, NavMesh.AllAreas))
            {
                Debug.Log("Hit " + hit.transform.name);
                _navAgent.SetDestination(hit.point);
            }
        }
    }
}
