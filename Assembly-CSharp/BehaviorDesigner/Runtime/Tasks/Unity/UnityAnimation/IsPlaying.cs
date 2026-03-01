using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000493 RID: 1171
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Returns Success if the animation is currently playing.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsPlaying : Conditional
	{
		// Token: 0x06004843 RID: 18499 RVA: 0x001C34DC File Offset: 0x001C16DC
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

		// Token: 0x06004844 RID: 18500 RVA: 0x001C351C File Offset: 0x001C171C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.s();
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x001C3538 File Offset: 0x001C1738
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				if (!this.animation.isPlaying)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			}
			else
			{
				if (!this.animation.IsPlaying(this.animationName.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			}
		}

		// Token: 0x06004846 RID: 18502 RVA: 0x001C35A0 File Offset: 0x001C17A0
		public virtual void nti()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004847 RID: 18503 RVA: 0x001C35E0 File Offset: 0x001C17E0
		public virtual void ooy()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yop();
		}

		// Token: 0x06004848 RID: 18504 RVA: 0x001C35FC File Offset: 0x001C17FC
		public virtual void iqz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004849 RID: 18505 RVA: 0x001C363C File Offset: 0x001C183C
		public virtual void kby()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600484A RID: 18506 RVA: 0x001C367C File Offset: 0x001C187C
		public virtual void nhi()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yoq();
		}

		// Token: 0x0600484B RID: 18507 RVA: 0x001C3698 File Offset: 0x001C1898
		public virtual void fhg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600484C RID: 18508 RVA: 0x001C36D8 File Offset: 0x001C18D8
		public virtual void dqy()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yor();
		}

		// Token: 0x0600484D RID: 18509 RVA: 0x001C36F1 File Offset: 0x001C18F1
		public virtual void oso()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yos();
		}

		// Token: 0x0600484F RID: 18511 RVA: 0x001C370C File Offset: 0x001C190C
		public virtual TaskStatus mvl()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yot());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				if (!this.animation.isPlaying)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			}
			else
			{
				if (!this.animation.IsPlaying(this.animationName.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			}
		}

		// Token: 0x04001687 RID: 5767
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001688 RID: 5768
		[Tooltip("The name of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString animationName;

		// Token: 0x04001689 RID: 5769
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x0400168A RID: 5770
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
