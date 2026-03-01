using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000302 RID: 770
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the rotation of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRotation : Action
	{
		// Token: 0x06003A42 RID: 14914 RVA: 0x001A2E1C File Offset: 0x001A101C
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

		// Token: 0x06003A43 RID: 14915 RVA: 0x001A2E5C File Offset: 0x001A105C
		public virtual void gfm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x001A2E9C File Offset: 0x001A109C
		public virtual void jqc()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x001A2EB5 File Offset: 0x001A10B5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x001A2E9C File Offset: 0x001A109C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x001A2EE8 File Offset: 0x001A10E8
		public virtual TaskStatus ona()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqk());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x001A2E9C File Offset: 0x001A109C
		public virtual void ifo()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x001A2F1B File Offset: 0x001A111B
		public virtual TaskStatus kob()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xql());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x040010F4 RID: 4340
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010F5 RID: 4341
		[Tooltip("The rotation of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeValue;

		// Token: 0x040010F6 RID: 4342
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010F7 RID: 4343
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
