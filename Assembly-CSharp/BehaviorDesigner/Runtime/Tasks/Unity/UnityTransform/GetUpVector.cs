using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000303 RID: 771
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the up vector of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetUpVector : Action
	{
		// Token: 0x06003A4B RID: 14923 RVA: 0x001A2F50 File Offset: 0x001A1150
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

		// Token: 0x06003A4C RID: 14924 RVA: 0x001A2F90 File Offset: 0x001A1190
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x001A2FAC File Offset: 0x001A11AC
		public virtual void bqb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x001A2FEC File Offset: 0x001A11EC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.up;
			return TaskStatus.Success;
		}

		// Token: 0x06003A4F RID: 14927 RVA: 0x001A3020 File Offset: 0x001A1220
		public virtual void jfz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x001A3060 File Offset: 0x001A1260
		public virtual TaskStatus qm()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqm());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.up;
			return TaskStatus.Success;
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x001A2F90 File Offset: 0x001A1190
		public virtual void gcb()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A53 RID: 14931 RVA: 0x001A3094 File Offset: 0x001A1294
		public virtual void dgk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040010F8 RID: 4344
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010F9 RID: 4345
		[Tooltip("The position of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010FA RID: 4346
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010FB RID: 4347
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
