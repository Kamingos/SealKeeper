using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.Presentation.AIMovement
{
    public sealed class AIMovementView : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent _agent;

        public bool MoveTo(float3 position)
        {
            var target = new Vector3(position.x, position.y, position.z);
            if (!_agent.isOnNavMesh) return false;
            if (!NavMesh.SamplePosition(target, out var hit, 2f, NavMesh.AllAreas)) return false;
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