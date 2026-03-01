using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x0200048F RID: 1167
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Blends the animation. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Blend : Action
	{
		// Token: 0x06004818 RID: 18456 RVA: 0x001C2B39 File Offset: 0x001C0D39
		public virtual void isl()
		{
			this.targetGameObject = null;
			this.animationName = a.ynz();
			this.targetWeight = -8240f;
			this.fadeLength = 1780f;
		}

		// Token: 0x06004819 RID: 18457 RVA: 0x001C2B68 File Offset: 0x001C0D68
		public virtual void gxq()
		{
			this.targetGameObject = null;
			this.animationName = a.yoa();
			this.targetWeight = 9132f;
			this.fadeLength = -9174f;
		}

		// Token: 0x0600481A RID: 18458 RVA: 0x001C2B97 File Offset: 0x001C0D97
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName = a.s();
			this.targetWeight = 1f;
			this.fadeLength = 0.3f;
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x001C2BC6 File Offset: 0x001C0DC6
		public virtual TaskStatus due()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yob());
				return TaskStatus.Failure;
			}
			this.animation.Blend(this.animationName.Value, this.targetWeight, this.fadeLength);
			return TaskStatus.Success;
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x001C2C05 File Offset: 0x001C0E05
		public virtual TaskStatus emf()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yoc());
				return TaskStatus.Failure;
			}
			this.animation.Blend(this.animationName.Value, this.targetWeight, this.fadeLength);
			return TaskStatus.Success;
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x001C2C44 File Offset: 0x001C0E44
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			this.animation.Blend(this.animationName.Value, this.targetWeight, this.fadeLength);
			return TaskStatus.Success;
		}

		// Token: 0x0600481E RID: 18462 RVA: 0x001C2C83 File Offset: 0x001C0E83
		public virtual TaskStatus gog()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yoe());
				return TaskStatus.Failure;
			}
			this.animation.Blend(this.animationName.Value, this.targetWeight, this.fadeLength);
			return TaskStatus.Success;
		}

		// Token: 0x06004820 RID: 18464 RVA: 0x001C2CE0 File Offset: 0x001C0EE0
		public virtual TaskStatus gyb()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yof());
				return TaskStatus.Failure;
			}
			this.animation.Blend(this.animationName.Value, this.targetWeight, this.fadeLength);
			return TaskStatus.Success;
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x001C2D20 File Offset: 0x001C0F20
		public virtual void vs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x001C2D60 File Offset: 0x001C0F60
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

		// Token: 0x0400166F RID: 5743
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001670 RID: 5744
		[Tooltip("The name of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString animationName;

		// Token: 0x04001671 RID: 5745
		[Tooltip("The weight the animation should blend to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float targetWeight = 1f;

		// Token: 0x04001672 RID: 5746
		[Tooltip("The amount of time it takes to blend")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float fadeLength = 0.3f;

		// Token: 0x04001673 RID: 5747
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x04001674 RID: 5748
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
