using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000495 RID: 1173
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Plays an animation after previous animations has finished playing. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class PlayQueued : Action
	{
		// Token: 0x0600485C RID: 18524 RVA: 0x001C3ADC File Offset: 0x001C1CDC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600485D RID: 18525 RVA: 0x001C3B1C File Offset: 0x001C1D1C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			this.animation.PlayQueued(this.animationName.Value, this.queue, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x0600485E RID: 18526 RVA: 0x001C3B5C File Offset: 0x001C1D5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.s();
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x0600485F RID: 18527 RVA: 0x001C3B83 File Offset: 0x001C1D83
		public virtual void fat()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yoy();
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004861 RID: 18529 RVA: 0x001C3BAC File Offset: 0x001C1DAC
		public virtual void eio()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001690 RID: 5776
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001691 RID: 5777
		[Tooltip("The name of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString animationName;

		// Token: 0x04001692 RID: 5778
		[Tooltip("Specifies when the animation should start playing")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public QueueMode queue;

		// Token: 0x04001693 RID: 5779
		[Tooltip("The play mode of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public PlayMode playMode;

		// Token: 0x04001694 RID: 5780
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x04001695 RID: 5781
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
