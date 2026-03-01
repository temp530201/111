using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider
{
	// Token: 0x0200043A RID: 1082
	[TaskCategory("Unity/CapsuleCollider")]
	[TaskDescription("Stores the direction of the CapsuleCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetDirection : Action
	{
		// Token: 0x060044BF RID: 17599 RVA: 0x001BA818 File Offset: 0x001B8A18
		public virtual TaskStatus npn()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygi());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.direction;
			return TaskStatus.Success;
		}

		// Token: 0x060044C0 RID: 17600 RVA: 0x001BA84B File Offset: 0x001B8A4B
		public virtual TaskStatus iua()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.direction;
			return TaskStatus.Success;
		}

		// Token: 0x060044C1 RID: 17601 RVA: 0x001BA87E File Offset: 0x001B8A7E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.direction;
			return TaskStatus.Success;
		}

		// Token: 0x060044C3 RID: 17603 RVA: 0x001BA8B1 File Offset: 0x001B8AB1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0;
		}

		// Token: 0x060044C4 RID: 17604 RVA: 0x001BA8C6 File Offset: 0x001B8AC6
		public virtual TaskStatus ojn()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygk());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.direction;
			return TaskStatus.Success;
		}

		// Token: 0x060044C5 RID: 17605 RVA: 0x001BA8FC File Offset: 0x001B8AFC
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

		// Token: 0x0400150C RID: 5388
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400150D RID: 5389
		[Tooltip("The direction of the CapsuleCollider")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeValue;

		// Token: 0x0400150E RID: 5390
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400150F RID: 5391
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
