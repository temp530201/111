using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider
{
	// Token: 0x02000439 RID: 1081
	[TaskCategory("Unity/CapsuleCollider")]
	[TaskDescription("Stores the center of the CapsuleCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetCenter : Action
	{
		// Token: 0x060044B3 RID: 17587 RVA: 0x001BA6C0 File Offset: 0x001B88C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044B4 RID: 17588 RVA: 0x001BA700 File Offset: 0x001B8900
		public virtual TaskStatus ewx()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x060044B5 RID: 17589 RVA: 0x001BA733 File Offset: 0x001B8933
		public virtual void fhj()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060044B6 RID: 17590 RVA: 0x001BA733 File Offset: 0x001B8933
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060044B7 RID: 17591 RVA: 0x001BA733 File Offset: 0x001B8933
		public virtual void jjo()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060044B8 RID: 17592 RVA: 0x001BA74C File Offset: 0x001B894C
		public virtual TaskStatus nnc()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.yge());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x060044B9 RID: 17593 RVA: 0x001BA77F File Offset: 0x001B897F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x060044BA RID: 17594 RVA: 0x001BA7B2 File Offset: 0x001B89B2
		public virtual TaskStatus khw()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x060044BB RID: 17595 RVA: 0x001BA733 File Offset: 0x001B8933
		public virtual void nwr()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060044BC RID: 17596 RVA: 0x001BA7E5 File Offset: 0x001B89E5
		public virtual TaskStatus mgs()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygh());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x060044BD RID: 17597 RVA: 0x001BA733 File Offset: 0x001B8933
		public virtual void bdf()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04001508 RID: 5384
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001509 RID: 5385
		[Tooltip("The center of the CapsuleCollider")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x0400150A RID: 5386
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400150B RID: 5387
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
