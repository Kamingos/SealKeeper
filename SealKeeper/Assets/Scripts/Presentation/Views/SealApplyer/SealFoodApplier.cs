using Assets.Scripts.Presentation.Views.SealReciever.Interfaces;
using UnityEngine;

namespace Assets.Scripts.Presentation.Views.SealApplyer
{
    /// <summary>
    /// Вешается на еду. Коллайдер Is Trigger + Rigidbody (можно Is Kinematic).
    /// Размер прибавки здесь не задаётся: его берёт из конфига доменный сервис.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SealFoodApplier : MonoBehaviour
    {
        [SerializeField] private bool _destroyAfterFeed = true;

        private bool _used;

        private void OnTriggerEnter(Collider other)
        {
            if (_used) return;

            if (other.TryGetComponent(out ISatietyReciever reciever))
            {
                _used = true;
                reciever.Execute();

                if (_destroyAfterFeed)
                    Destroy(gameObject); // позже можно заменить на возврат в пул
            }
        }
    }
}
