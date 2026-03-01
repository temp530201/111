using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnitySphereCollider
{
	// Token: 0x0200032B RID: 811
	[TaskCategory("Unity/SphereCollider")]
	[TaskDescription("Sets the radius of the SphereCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetRadius : Action
	{
		// Token: 0x06003BC1 RID: 15297 RVA: 0x001A634C File Offset: 0x001A454C
		public virtual void osp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x001A638C File Offset: 0x001A458C
		public virtual void pc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x001A63CC File Offset: 0x001A45CC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.radius = 0f;
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x001A63E8 File Offset: 0x001A45E8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x001A6428 File Offset: 0x001A4628
		public virtual void nfp()
		{
			this.targetGameObject = null;
			this.radius = -6448f;
		}

		// Token: 0x06003BC6 RID: 15302 RVA: 0x001A6441 File Offset: 0x001A4641
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xtr());
				return TaskStatus.Failure;
			}
			this.sphereCollider.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003BC7 RID: 15303 RVA: 0x001A6474 File Offset: 0x001A4674
		public virtual void kat()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003BC8 RID: 15304 RVA: 0x001A64B4 File Offset: 0x001A46B4
		public virtual void fzs()
		{
			this.targetGameObject = null;
			this.radius = 2451f;
		}

		// Token: 0x04001182 RID: 4482
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001183 RID: 4483
		[Tooltip("The radius of the SphereCollider")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat radius;

		// Token: 0x04001184 RID: 4484
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private SphereCollider sphereCollider;

		// Token: 0x04001185 RID: 4485
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
