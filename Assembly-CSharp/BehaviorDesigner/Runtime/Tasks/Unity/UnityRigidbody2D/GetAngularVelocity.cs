using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000354 RID: 852
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Stores the angular velocity of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAngularVelocity : Action
	{
		// Token: 0x06003CEE RID: 15598 RVA: 0x001A8308 File Offset: 0x001A6508
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x001A8348 File Offset: 0x001A6548
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.angularVelocity;
			return TaskStatus.Success;
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x001A837B File Offset: 0x001A657B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x001A8394 File Offset: 0x001A6594
		public virtual void mfi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x001A83D4 File Offset: 0x001A65D4
		public virtual TaskStatus juw()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xun());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.angularVelocity;
			return TaskStatus.Success;
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x001A8407 File Offset: 0x001A6607
		public virtual void csi()
		{
			this.targetGameObject = null;
			this.storeValue = 5054f;
		}

		// Token: 0x040011E0 RID: 4576
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011E1 RID: 4577
		[Tooltip("The angular velocity of the Rigidbody2D")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040011E2 RID: 4578
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011E3 RID: 4579
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
