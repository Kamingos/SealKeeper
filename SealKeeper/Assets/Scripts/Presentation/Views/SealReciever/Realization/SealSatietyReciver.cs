using Assets.Scripts.Presentation.Views.SealReciever.Interfaces;
using R3;
using UnityEngine;

namespace Assets.Scripts.Presentation.Views.SealReciever.Realization
{
    /// <summary>Вешается на голову тюленя (на тот же объект, где коллайдер).</summary>
    public class SealSatietyReciver : MonoBehaviour, ISatietyReciever
    {
        // Создаём сразу, а не в Awake: Presenter может подписаться раньше, чем сработает Awake.
        private readonly Subject<Unit> _onFed = new();

        public Observable<Unit> OnFedEvent => _onFed;

        public void Execute()
        {
            Debug.Log($"[SealSatietyReciver]: {gameObject.name} fed");
            _onFed.OnNext(Unit.Default);
        }

        private void OnDestroy()
        {
            _onFed.Dispose();
        }
    }
}
