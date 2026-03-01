using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000367 RID: 871
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Forces the Rigidbody2D to sleep at least one frame. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Sleep : Conditional
	{
		// Token: 0x06003DAC RID: 15788 RVA: 0x001A9F8C File Offset: 0x001A818C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x001A9F8C File Offset: 0x001A818C
		public virtual void mrk()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x001A9F98 File Offset: 0x001A8198
		public virtual void bzm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x001A9FD8 File Offset: 0x001A81D8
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

		// Token: 0x06003DB1 RID: 15793 RVA: 0x001AA018 File Offset: 0x001A8218
		public virtual TaskStatus mlu()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvv());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003DB2 RID: 15794 RVA: 0x001AA040 File Offset: 0x001A8240
		public virtual TaskStatus fsk()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvw());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x001AA068 File Offset: 0x001A8268
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x001A9F8C File Offset: 0x001A818C
		public virtual void bzk()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0400122A RID: 4650
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400122B RID: 4651
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400122C RID: 4652
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
