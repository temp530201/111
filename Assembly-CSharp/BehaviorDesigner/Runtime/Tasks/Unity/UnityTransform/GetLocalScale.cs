using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002FE RID: 766
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the local scale of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetLocalScale : Action
	{
		// Token: 0x06003A15 RID: 14869 RVA: 0x001A2808 File Offset: 0x001A0A08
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

		// Token: 0x06003A16 RID: 14870 RVA: 0x001A2848 File Offset: 0x001A0A48
		public virtual void ise()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A17 RID: 14871 RVA: 0x001A2848 File Offset: 0x001A0A48
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A18 RID: 14872 RVA: 0x001A2861 File Offset: 0x001A0A61
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x001A2894 File Offset: 0x001A0A94
		public virtual TaskStatus bkp()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpy());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x001A2848 File Offset: 0x001A0A48
		public virtual void hlc()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x001A2848 File Offset: 0x001A0A48
		public virtual void iua()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040010E4 RID: 4324
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010E5 RID: 4325
		[Tooltip("The local scale of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010E6 RID: 4326
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010E7 RID: 4327
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
