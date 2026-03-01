using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnitySphereCollider
{
	// Token: 0x0200032A RID: 810
	[TaskCategory("Unity/SphereCollider")]
	[TaskDescription("Sets the center of the SphereCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCenter : Action
	{
		// Token: 0x06003BB7 RID: 15287 RVA: 0x001A620C File Offset: 0x001A440C
		public virtual void ooo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x001A624C File Offset: 0x001A444C
		public virtual TaskStatus mpc()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xtt());
				return TaskStatus.Failure;
			}
			this.sphereCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x001A627F File Offset: 0x001A447F
		public virtual void kez()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x001A6298 File Offset: 0x001A4498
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

		// Token: 0x06003BBC RID: 15292 RVA: 0x001A627F File Offset: 0x001A447F
		public virtual void bbj()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x001A62D8 File Offset: 0x001A44D8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xtr());
				return TaskStatus.Failure;
			}
			this.sphereCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x001A627F File Offset: 0x001A447F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x001A627F File Offset: 0x001A447F
		public virtual void lyd()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x001A630C File Offset: 0x001A450C
		public virtual void nna()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400117E RID: 4478
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400117F RID: 4479
		[Tooltip("The center of the SphereCollider")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 center;

		// Token: 0x04001180 RID: 4480
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private SphereCollider sphereCollider;

		// Token: 0x04001181 RID: 4481
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
