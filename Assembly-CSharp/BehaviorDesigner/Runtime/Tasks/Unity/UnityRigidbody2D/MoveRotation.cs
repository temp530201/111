using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x0200035F RID: 863
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Rotates the Rigidbody2D to the specified rotation. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MoveRotation : Action
	{
		// Token: 0x06003D56 RID: 15702 RVA: 0x001A9267 File Offset: 0x001A7467
		public virtual TaskStatus wz()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvh());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x001A929A File Offset: 0x001A749A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rotation = 0f;
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x001A92B3 File Offset: 0x001A74B3
		public virtual void dna()
		{
			this.targetGameObject = null;
			this.rotation = 9002f;
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x001A92CC File Offset: 0x001A74CC
		public virtual void bz()
		{
			this.targetGameObject = null;
			this.rotation = 9503f;
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x001A92E5 File Offset: 0x001A74E5
		public virtual TaskStatus kvq()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvi());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x001A9318 File Offset: 0x001A7518
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x001A934C File Offset: 0x001A754C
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

		// Token: 0x06003D5D RID: 15709 RVA: 0x001A938C File Offset: 0x001A758C
		public virtual void kyh()
		{
			this.targetGameObject = null;
			this.rotation = -8259f;
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x001A93A5 File Offset: 0x001A75A5
		public virtual TaskStatus lcw()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvj());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x001A93D8 File Offset: 0x001A75D8
		public virtual TaskStatus bbv()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvk());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D60 RID: 15712 RVA: 0x001A940B File Offset: 0x001A760B
		public virtual void cxn()
		{
			this.targetGameObject = null;
			this.rotation = 5100f;
		}

		// Token: 0x0400120A RID: 4618
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400120B RID: 4619
		[Tooltip("The new rotation of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat rotation;

		// Token: 0x0400120C RID: 4620
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400120D RID: 4621
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
