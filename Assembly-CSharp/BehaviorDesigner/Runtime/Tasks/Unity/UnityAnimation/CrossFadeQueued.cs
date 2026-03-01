using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000491 RID: 1169
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Cross fades an animation after previous animations has finished playing. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CrossFadeQueued : Action
	{
		// Token: 0x0600482D RID: 18477 RVA: 0x001C3095 File Offset: 0x001C1295
		public virtual void etc()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yoi();
			this.fadeLength = 4623f;
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x0600482E RID: 18478 RVA: 0x001C30C8 File Offset: 0x001C12C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			this.animation.CrossFadeQueued(this.animationName.Value, this.fadeLength, this.queue, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x0600482F RID: 18479 RVA: 0x001C311C File Offset: 0x001C131C
		public virtual TaskStatus dzu()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yoj());
				return TaskStatus.Failure;
			}
			this.animation.CrossFadeQueued(this.animationName.Value, this.fadeLength, this.queue, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x06004830 RID: 18480 RVA: 0x001C3170 File Offset: 0x001C1370
		public virtual void lpj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x001C31B0 File Offset: 0x001C13B0
		public virtual void mex()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x001C31F0 File Offset: 0x001C13F0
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

		// Token: 0x06004834 RID: 18484 RVA: 0x001C3243 File Offset: 0x001C1443
		public virtual void nsz()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yok();
			this.fadeLength = -4850f;
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004835 RID: 18485 RVA: 0x001C3278 File Offset: 0x001C1478
		public virtual void dpv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004836 RID: 18486 RVA: 0x001C32B8 File Offset: 0x001C14B8
		public virtual void jsh()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yol();
			this.fadeLength = 4099f;
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x001C32EA File Offset: 0x001C14EA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.s();
			this.fadeLength = 0.3f;
			this.queue = QueueMode.CompleteOthers;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004838 RID: 18488 RVA: 0x001C331C File Offset: 0x001C151C
		public virtual TaskStatus nwc()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yom());
				return TaskStatus.Failure;
			}
			this.animation.CrossFadeQueued(this.animationName.Value, this.fadeLength, this.queue, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x0400167C RID: 5756
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400167D RID: 5757
		[Tooltip("The name of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString animationName;

		// Token: 0x0400167E RID: 5758
		[Tooltip("The amount of time it takes to blend")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float fadeLength = 0.3f;

		// Token: 0x0400167F RID: 5759
		[Tooltip("Specifies when the animation should start playing")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public QueueMode queue;

		// Token: 0x04001680 RID: 5760
		[Tooltip("The play mode of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public PlayMode playMode;

		// Token: 0x04001681 RID: 5761
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x04001682 RID: 5762
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
