using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000368 RID: 872
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Forces the Rigidbody2D to wake up. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class WakeUp : Conditional
	{
		// Token: 0x06003DB5 RID: 15797 RVA: 0x001AA090 File Offset: 0x001A8290
		public virtual void naa()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x001AA0D0 File Offset: 0x001A82D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x001AA0F8 File Offset: 0x001A82F8
		public virtual void mcm()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x001AA104 File Offset: 0x001A8304
		public virtual void bdx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x001AA0F8 File Offset: 0x001A82F8
		public virtual void oiq()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x001AA0F8 File Offset: 0x001A82F8
		public virtual void ojh()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x001AA0F8 File Offset: 0x001A82F8
		public virtual void dsa()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x001AA144 File Offset: 0x001A8344
		public virtual TaskStatus btt()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvx());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x001AA16C File Offset: 0x001A836C
		public virtual void nrt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DBF RID: 15807 RVA: 0x001AA1AC File Offset: 0x001A83AC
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

		// Token: 0x06003DC0 RID: 15808 RVA: 0x001AA1EC File Offset: 0x001A83EC
		public virtual TaskStatus ngh()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvy());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06003DC1 RID: 15809 RVA: 0x001AA214 File Offset: 0x001A8414
		public virtual void cpv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DC2 RID: 15810 RVA: 0x001AA0F8 File Offset: 0x001A82F8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0400122D RID: 4653
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400122E RID: 4654
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400122F RID: 4655
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
