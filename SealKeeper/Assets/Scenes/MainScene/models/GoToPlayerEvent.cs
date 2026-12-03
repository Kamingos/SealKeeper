using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/goToPlayerEvent")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "goToPlayerEvent", message: "w", category: "Events", id: "f8281bcbf132c86c2ad0e28d9410b0d8")]
public sealed partial class GoToPlayerEvent : EventChannel { }

