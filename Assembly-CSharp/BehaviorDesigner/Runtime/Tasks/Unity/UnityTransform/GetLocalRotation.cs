using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002FD RID: 765
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the local rotation of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetLocalRotation : Action
	{
		// Token: 0x06003A0D RID: 14861 RVA: 0x001A2744 File Offset: 0x001A0944
		public virtual void go()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x001A2760 File Offset: 0x001A0960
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

		// Token: 0x06003A0F RID: 14863 RVA: 0x001A2744 File Offset: 0x001A0944
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x001A27A0 File Offset: 0x001A09A0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localRotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x001A2744 File Offset: 0x001A0944
		public virtual void hin()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x001A27D3 File Offset: 0x001A09D3
		public virtual TaskStatus htr()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpx());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localRotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x001A2744 File Offset: 0x001A0944
		public virtual void lyh()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x040010E0 RID: 4320
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010E1 RID: 4321
		[Tooltip("The local rotation of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeValue;

		// Token: 0x040010E2 RID: 4322
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010E3 RID: 4323
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
