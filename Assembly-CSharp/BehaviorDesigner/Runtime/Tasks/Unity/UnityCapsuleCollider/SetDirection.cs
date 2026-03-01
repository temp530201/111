using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider
{
	// Token: 0x0200043E RID: 1086
	[TaskCategory("Unity/CapsuleCollider")]
	[TaskDescription("Sets the direction of the CapsuleCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetDirection : Action
	{
		// Token: 0x060044E1 RID: 17633 RVA: 0x001BAD4B File Offset: 0x001B8F4B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygf());
				return TaskStatus.Failure;
			}
			this.capsuleCollider.direction = this.direction.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044E2 RID: 17634 RVA: 0x001BAD7E File Offset: 0x001B8F7E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.direction = 0;
		}

		// Token: 0x060044E4 RID: 17636 RVA: 0x001BAD7E File Offset: 0x001B8F7E
		public virtual void fji()
		{
			this.targetGameObject = null;
			this.direction = 0;
		}

		// Token: 0x060044E5 RID: 17637 RVA: 0x001BAD93 File Offset: 0x001B8F93
		public virtual TaskStatus evu()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygs());
				return TaskStatus.Failure;
			}
			this.capsuleCollider.direction = this.direction.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044E6 RID: 17638 RVA: 0x001BADC8 File Offset: 0x001B8FC8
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

		// Token: 0x0400151C RID: 5404
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400151D RID: 5405
		[Tooltip("The direction of the CapsuleCollider")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt direction;

		// Token: 0x0400151E RID: 5406
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CapsuleCollider capsuleCollider;

		// Token: 0x0400151F RID: 5407
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
