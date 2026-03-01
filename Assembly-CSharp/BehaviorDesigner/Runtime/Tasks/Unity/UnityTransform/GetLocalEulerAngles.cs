using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002FB RID: 763
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the local euler angles of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetLocalEulerAngles : Action
	{
		// Token: 0x060039F9 RID: 14841 RVA: 0x001A23E8 File Offset: 0x001A05E8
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

		// Token: 0x060039FA RID: 14842 RVA: 0x001A2428 File Offset: 0x001A0628
		public virtual void hrc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x001A2468 File Offset: 0x001A0668
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x001A2481 File Offset: 0x001A0681
		public virtual TaskStatus bxl()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xps());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localEulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x001A24B4 File Offset: 0x001A06B4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localEulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x001A24E8 File Offset: 0x001A06E8
		public virtual void ooz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x001A2528 File Offset: 0x001A0728
		public virtual TaskStatus myw()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpt());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localEulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x040010D8 RID: 4312
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010D9 RID: 4313
		[Tooltip("The local euler angles of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010DA RID: 4314
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010DB RID: 4315
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
