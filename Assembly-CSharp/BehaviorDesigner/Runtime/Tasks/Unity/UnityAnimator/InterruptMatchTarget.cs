using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000478 RID: 1144
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Interrupts the automatic target matching. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class InterruptMatchTarget : Action
	{
		// Token: 0x06004708 RID: 18184 RVA: 0x001C03B4 File Offset: 0x001BE5B4
		public virtual void lnj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004709 RID: 18185 RVA: 0x001C03F4 File Offset: 0x001BE5F4
		public virtual void drz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600470A RID: 18186 RVA: 0x001C0434 File Offset: 0x001BE634
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600470C RID: 18188 RVA: 0x001C0483 File Offset: 0x001BE683
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.completeMatch = true;
		}

		// Token: 0x0600470D RID: 18189 RVA: 0x001C0493 File Offset: 0x001BE693
		public virtual TaskStatus jhl()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylp());
				return TaskStatus.Failure;
			}
			this.animator.InterruptMatchTarget(this.completeMatch);
			return TaskStatus.Success;
		}

		// Token: 0x0600470E RID: 18190 RVA: 0x001C04C4 File Offset: 0x001BE6C4
		public virtual void cae()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600470F RID: 18191 RVA: 0x001C0504 File Offset: 0x001BE704
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.InterruptMatchTarget(this.completeMatch);
			return TaskStatus.Success;
		}

		// Token: 0x06004710 RID: 18192 RVA: 0x001C0532 File Offset: 0x001BE732
		public virtual TaskStatus jhi()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylq());
				return TaskStatus.Failure;
			}
			this.animator.InterruptMatchTarget(this.completeMatch);
			return TaskStatus.Success;
		}

		// Token: 0x06004711 RID: 18193 RVA: 0x001C0560 File Offset: 0x001BE760
		public virtual TaskStatus ivc()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylr());
				return TaskStatus.Failure;
			}
			this.animator.InterruptMatchTarget(this.completeMatch);
			return TaskStatus.Success;
		}

		// Token: 0x040015FF RID: 5631
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001600 RID: 5632
		[Tooltip("CompleteMatch will make the gameobject match the target completely at the next frame")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool completeMatch = true;

		// Token: 0x04001601 RID: 5633
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001602 RID: 5634
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
