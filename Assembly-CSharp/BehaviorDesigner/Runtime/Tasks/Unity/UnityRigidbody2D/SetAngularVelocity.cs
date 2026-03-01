using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000361 RID: 865
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Sets the angular velocity of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetAngularVelocity : Action
	{
		// Token: 0x06003D6A RID: 15722 RVA: 0x001A9588 File Offset: 0x001A7788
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

		// Token: 0x06003D6B RID: 15723 RVA: 0x001A95C8 File Offset: 0x001A77C8
		public virtual void eqi()
		{
			this.targetGameObject = null;
			this.angularVelocity = 3329f;
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x001A95E1 File Offset: 0x001A77E1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularVelocity = 0f;
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x001A95FA File Offset: 0x001A77FA
		public virtual void ktx()
		{
			this.targetGameObject = null;
			this.angularVelocity = 2534f;
		}

		// Token: 0x06003D6F RID: 15727 RVA: 0x001A9613 File Offset: 0x001A7813
		public virtual void bkd()
		{
			this.targetGameObject = null;
			this.angularVelocity = -44f;
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x001A962C File Offset: 0x001A782C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularVelocity = this.angularVelocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x001A965F File Offset: 0x001A785F
		public virtual TaskStatus nli()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvn());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularVelocity = this.angularVelocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x001A9692 File Offset: 0x001A7892
		public virtual TaskStatus imz()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvo());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularVelocity = this.angularVelocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x001A96C8 File Offset: 0x001A78C8
		public virtual void jcj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D74 RID: 15732 RVA: 0x001A9708 File Offset: 0x001A7908
		public virtual void icd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D75 RID: 15733 RVA: 0x001A9748 File Offset: 0x001A7948
		public virtual void bhv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001212 RID: 4626
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001213 RID: 4627
		[Tooltip("The angular velocity of the Rigidbody2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat angularVelocity;

		// Token: 0x04001214 RID: 4628
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001215 RID: 4629
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
