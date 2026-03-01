using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnitySphereCollider
{
	// Token: 0x02000328 RID: 808
	[TaskCategory("Unity/SphereCollider")]
	[TaskDescription("Stores the center of the SphereCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetCenter : Action
	{
		// Token: 0x06003BA2 RID: 15266 RVA: 0x001A5F38 File Offset: 0x001A4138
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

		// Token: 0x06003BA4 RID: 15268 RVA: 0x001A5F78 File Offset: 0x001A4178
		public virtual void hbr()
		{
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x001A5F8A File Offset: 0x001A418A
		public virtual TaskStatus lsh()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xtp());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.sphereCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x001A5FBD File Offset: 0x001A41BD
		public virtual TaskStatus ezu()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xtq());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.sphereCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x001A5FF0 File Offset: 0x001A41F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xtr());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.sphereCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x001A6023 File Offset: 0x001A4223
		public virtual TaskStatus mxx()
		{
			if (this.sphereCollider == null)
			{
				Debug.LogWarning(a.xts());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.sphereCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x001A5F78 File Offset: 0x001A4178
		public virtual void ban()
		{
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003BAA RID: 15274 RVA: 0x001A6058 File Offset: 0x001A4258
		public virtual void ich()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003BAB RID: 15275 RVA: 0x001A5F78 File Offset: 0x001A4178
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003BAC RID: 15276 RVA: 0x001A5F78 File Offset: 0x001A4178
		public virtual void ivn()
		{
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003BAD RID: 15277 RVA: 0x001A6098 File Offset: 0x001A4298
		public virtual void lok()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001176 RID: 4470
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001177 RID: 4471
		[Tooltip("The center of the SphereCollider")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x04001178 RID: 4472
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private SphereCollider sphereCollider;

		// Token: 0x04001179 RID: 4473
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
