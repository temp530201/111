using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnitySphereCollider
{
	// Token: 0x02000329 RID: 809
	[TaskCategory("Unity/SphereCollider")]
	[TaskDescription("Stores the radius of the SphereCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRadius : Action
	{
		// Token: 0x06003BAE RID: 15278 RVA: 0x001A60D8 File Offset: 0x001A42D8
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

		// Token: 0x06003BAF RID: 15279 RVA: 0x001A6118 File Offset: 0x001A4318
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x001A6131 File Offset: 0x001A4331
		public virtual void vp()
		{
			this.targetGameObject = null;
			this.storeValue = 788f;
		}

		// Token: 0x06003BB2 RID: 15282 RVA: 0x001A614C File Offset: 0x001A434C
		public virtual void ket()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x001A618C File Offset: 0x001A438C
		public virtual void krl()
		{
			this.targetGameObject = null;
			this.storeValue = -1568f;
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x001A61A5 File Offset: 0x001A43A5
		public virtual void dvj()
		{
			this.targetGameObject = null;
			this.storeValue = -3305f;
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x001A61BE File Offset: 0x001A43BE
		public virtual void lye()
		{
			this.targetGameObject = null;
			this.storeValue = 9736f;
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x001A61D7 File Offset: 0x001A43D7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xtr());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.sphereCollider.radius;
			return TaskStatus.Success;
		}

		// Token: 0x0400117A RID: 4474
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400117B RID: 4475
		[Tooltip("The radius of the SphereCollider")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x0400117C RID: 4476
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private SphereCollider sphereCollider;

		// Token: 0x0400117D RID: 4477
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
