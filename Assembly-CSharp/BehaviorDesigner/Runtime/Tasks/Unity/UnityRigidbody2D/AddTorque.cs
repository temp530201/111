using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000352 RID: 850
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Applies a torque to the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AddTorque : Action
	{
		// Token: 0x06003CD6 RID: 15574 RVA: 0x001A7F40 File Offset: 0x001A6140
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

		// Token: 0x06003CD7 RID: 15575 RVA: 0x001A7F80 File Offset: 0x001A6180
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddTorque(this.torque.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x001A7FB3 File Offset: 0x001A61B3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.torque = 0f;
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x001A7FCC File Offset: 0x001A61CC
		public virtual TaskStatus gnd()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xui());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddTorque(this.torque.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x001A7FFF File Offset: 0x001A61FF
		public virtual TaskStatus hcl()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuj());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddTorque(this.torque.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x001A8032 File Offset: 0x001A6232
		public virtual void ltu()
		{
			this.targetGameObject = null;
			this.torque = -2396f;
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x001A804C File Offset: 0x001A624C
		public virtual void nye()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x001A808C File Offset: 0x001A628C
		public virtual TaskStatus hvg()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuk());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddTorque(this.torque.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x001A80BF File Offset: 0x001A62BF
		public virtual void iap()
		{
			this.targetGameObject = null;
			this.torque = 5674f;
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x001A80D8 File Offset: 0x001A62D8
		public virtual void ggz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x001A8118 File Offset: 0x001A6318
		public virtual void flr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x001A8158 File Offset: 0x001A6358
		public virtual void btg()
		{
			this.targetGameObject = null;
			this.torque = -1053f;
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x001A8171 File Offset: 0x001A6371
		public virtual void cqg()
		{
			this.targetGameObject = null;
			this.torque = -7707f;
		}

		// Token: 0x040011D8 RID: 4568
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011D9 RID: 4569
		[Tooltip("The amount of torque to apply")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat torque;

		// Token: 0x040011DA RID: 4570
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011DB RID: 4571
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
