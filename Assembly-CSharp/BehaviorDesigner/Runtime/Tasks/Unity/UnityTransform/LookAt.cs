using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000305 RID: 773
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Rotates the transform so the forward vector points at worldPosition. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class LookAt : Action
	{
		// Token: 0x06003A62 RID: 14946 RVA: 0x001A3304 File Offset: 0x001A1504
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A63 RID: 14947 RVA: 0x001A3344 File Offset: 0x001A1544
		public virtual TaskStatus htu()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqq());
				return TaskStatus.Failure;
			}
			if (this.targetLookAt.Value != null)
			{
				this.targetTransform.LookAt(this.targetLookAt.Value.transform);
			}
			else
			{
				this.targetTransform.LookAt(this.worldPosition.Value, this.worldUp);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003A64 RID: 14948 RVA: 0x001A33B8 File Offset: 0x001A15B8
		public virtual void dqb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A66 RID: 14950 RVA: 0x001A33F8 File Offset: 0x001A15F8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			if (this.targetLookAt.Value != null)
			{
				this.targetTransform.LookAt(this.targetLookAt.Value.transform);
			}
			else
			{
				this.targetTransform.LookAt(this.worldPosition.Value, this.worldUp);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003A67 RID: 14951 RVA: 0x001A346C File Offset: 0x001A166C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.targetLookAt = null;
			this.worldPosition = Vector3.up;
			this.worldUp = Vector3.up;
		}

		// Token: 0x06003A68 RID: 14952 RVA: 0x001A3498 File Offset: 0x001A1698
		public virtual TaskStatus hfl()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqr());
				return TaskStatus.Failure;
			}
			if (this.targetLookAt.Value != null)
			{
				this.targetTransform.LookAt(this.targetLookAt.Value.transform);
			}
			else
			{
				this.targetTransform.LookAt(this.worldPosition.Value, this.worldUp);
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001100 RID: 4352
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001101 RID: 4353
		[Tooltip("The GameObject to look at. If null the world position will be used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetLookAt;

		// Token: 0x04001102 RID: 4354
		[Tooltip("Point to look at")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 worldPosition;

		// Token: 0x04001103 RID: 4355
		[Tooltip("Vector specifying the upward direction")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Vector3 worldUp;

		// Token: 0x04001104 RID: 4356
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x04001105 RID: 4357
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
