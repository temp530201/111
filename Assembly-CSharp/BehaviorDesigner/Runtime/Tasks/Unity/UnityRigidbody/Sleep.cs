using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200038A RID: 906
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Forces the Rigidbody to sleep at least one frame. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Sleep : Conditional
	{
		// Token: 0x06003F08 RID: 16136 RVA: 0x001AD2F8 File Offset: 0x001AB4F8
		public virtual void gm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x001AD338 File Offset: 0x001AB538
		public virtual void fks()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x001AD341 File Offset: 0x001AB541
		public virtual TaskStatus onm()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxq());
				return TaskStatus.Failure;
			}
			this.rigidbody.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x001AD36C File Offset: 0x001AB56C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F0C RID: 16140 RVA: 0x001AD338 File Offset: 0x001AB538
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x001AD3AC File Offset: 0x001AB5AC
		public virtual void ceg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x001AD3EC File Offset: 0x001AB5EC
		public virtual void mk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x001AD42C File Offset: 0x001AB62C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x001AD454 File Offset: 0x001AB654
		public virtual TaskStatus dkd()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxr());
				return TaskStatus.Failure;
			}
			this.rigidbody.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x001AD338 File Offset: 0x001AB538
		public virtual void nug()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x001AD47C File Offset: 0x001AB67C
		public virtual TaskStatus nwv()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxs());
				return TaskStatus.Failure;
			}
			this.rigidbody.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x001AD4A4 File Offset: 0x001AB6A4
		public virtual TaskStatus okq()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxt());
				return TaskStatus.Failure;
			}
			this.rigidbody.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06003F14 RID: 16148 RVA: 0x001AD4CC File Offset: 0x001AB6CC
		public virtual void otg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x001AD338 File Offset: 0x001AB538
		public virtual void mgq()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F16 RID: 16150 RVA: 0x001AD338 File Offset: 0x001AB538
		public virtual void krb()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040012BC RID: 4796
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012BD RID: 4797
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012BE RID: 4798
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
