using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.Presentation.Views.AIMovement
{
    public sealed class AIMovementView : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent _agent;

        public bool MoveTo(Vector3 position)
        {
            if (!_agent.isOnNavMesh) return false;
            if (!NavMesh.SamplePosition(position, out var hit, 2f, NavMesh.AllAreas)) return false;
            return _agent.SetDestination(hit.position);
        }

        public bool HasReachedDestination()
        {
            if (_agent.pathPending) return false;
            if (!_agent.hasPath) return true;
            return _agent.remainingDistance <= _agent.stoppingDistance + 0.05f;
        }
    }
}