using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider
{
	// Token: 0x02000440 RID: 1088
	[TaskCategory("Unity/CapsuleCollider")]
	[TaskDescription("Sets the radius of the CapsuleCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetRadius : Action
	{
		// Token: 0x060044EC RID: 17644 RVA: 0x001BAEB0 File Offset: 0x001B90B0
		public virtual void kds()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x001BAEF0 File Offset: 0x001B90F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygf());
				return TaskStatus.Failure;
			}
			this.capsuleCollider.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x001BAF24 File Offset: 0x001B9124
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

		// Token: 0x060044F0 RID: 17648 RVA: 0x001BAF64 File Offset: 0x001B9164
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.radius = 0f;
		}

		// Token: 0x060044F1 RID: 17649 RVA: 0x001BAF7D File Offset: 0x001B917D
		public virtual void nuu()
		{
			this.targetGameObject = null;
			this.radius = -8926f;
		}

		// Token: 0x04001524 RID: 5412
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001525 RID: 5413
		[Tooltip("The radius of the CapsuleCollider")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat radius;

		// Token: 0x04001526 RID: 5414
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CapsuleCollider capsuleCollider;

		// Token: 0x04001527 RID: 5415
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
