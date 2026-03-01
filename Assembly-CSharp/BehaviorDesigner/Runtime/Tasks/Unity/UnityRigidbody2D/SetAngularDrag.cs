using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000360 RID: 864
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Sets the angular drag of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetAngularDrag : Action
	{
		// Token: 0x06003D61 RID: 15713 RVA: 0x001A9424 File Offset: 0x001A7624
		public virtual void eyx()
		{
			this.targetGameObject = null;
			this.angularDrag = -6805f;
		}

		// Token: 0x06003D62 RID: 15714 RVA: 0x001A943D File Offset: 0x001A763D
		public virtual TaskStatus cwm()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvl());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularDrag = this.angularDrag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D64 RID: 15716 RVA: 0x001A9470 File Offset: 0x001A7670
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

		// Token: 0x06003D65 RID: 15717 RVA: 0x001A94B0 File Offset: 0x001A76B0
		public virtual void bjg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x001A94F0 File Offset: 0x001A76F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularDrag = 0f;
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x001A9509 File Offset: 0x001A7709
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularDrag = this.angularDrag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x001A953C File Offset: 0x001A773C
		public virtual void lmx()
		{
			this.targetGameObject = null;
			this.angularDrag = -6055f;
		}

		// Token: 0x06003D69 RID: 15721 RVA: 0x001A9555 File Offset: 0x001A7755
		public virtual TaskStatus eri()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvm());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.angularDrag = this.angularDrag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0400120E RID: 4622
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400120F RID: 4623
		[Tooltip("The angular drag of the Rigidbody2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat angularDrag;

		// Token: 0x04001210 RID: 4624
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001211 RID: 4625
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
