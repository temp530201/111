using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000350 RID: 848
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Applies a force to the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AddForce : Action
	{
		// Token: 0x06003CBE RID: 15550 RVA: 0x001A7B40 File Offset: 0x001A5D40
		public virtual TaskStatus bl()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xua());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForce(this.force.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x001A7B74 File Offset: 0x001A5D74
		public virtual void ghv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x001A7BB4 File Offset: 0x001A5DB4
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

		// Token: 0x06003CC1 RID: 15553 RVA: 0x001A7BF4 File Offset: 0x001A5DF4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForce(this.force.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CC2 RID: 15554 RVA: 0x001A7C27 File Offset: 0x001A5E27
		public virtual TaskStatus bms()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuc());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForce(this.force.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CC3 RID: 15555 RVA: 0x001A7C5A File Offset: 0x001A5E5A
		public virtual void kii()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
		}

		// Token: 0x06003CC4 RID: 15556 RVA: 0x001A7C74 File Offset: 0x001A5E74
		public virtual void bno()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x001A7CB4 File Offset: 0x001A5EB4
		public virtual TaskStatus gun()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xud());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForce(this.force.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CC6 RID: 15558 RVA: 0x001A7C5A File Offset: 0x001A5E5A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x001A7CE8 File Offset: 0x001A5EE8
		public virtual void kfs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x001A7C5A File Offset: 0x001A5E5A
		public virtual void dea()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x001A7D28 File Offset: 0x001A5F28
		public virtual TaskStatus hox()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xue());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForce(this.force.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x001A7C5A File Offset: 0x001A5E5A
		public virtual void cns()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x001A7C5A File Offset: 0x001A5E5A
		public virtual void deg()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
		}

		// Token: 0x040011CF RID: 4559
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011D0 RID: 4560
		[Tooltip("The amount of force to apply")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 force;

		// Token: 0x040011D1 RID: 4561
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011D2 RID: 4562
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
