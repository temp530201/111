using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002F7 RID: 759
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the transform child at the specified index. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetChild : Action
	{
		// Token: 0x060039D3 RID: 14803 RVA: 0x001A1DEC File Offset: 0x0019FFEC
		public virtual void tc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x001A1E2C File Offset: 0x001A002C
		public virtual void jmt()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.storeValue = null;
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x001A1E48 File Offset: 0x001A0048
		public virtual TaskStatus ncy()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpk());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.GetChild(this.index.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x001A1E88 File Offset: 0x001A0088
		public virtual void fuw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x001A1EC8 File Offset: 0x001A00C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.GetChild(this.index.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x001A1F08 File Offset: 0x001A0108
		public virtual void llq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x001A1F48 File Offset: 0x001A0148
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

		// Token: 0x060039DA RID: 14810 RVA: 0x001A1F88 File Offset: 0x001A0188
		public virtual TaskStatus nsd()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpl());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.GetChild(this.index.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x001A1E2C File Offset: 0x001A002C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.storeValue = null;
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x001A1FC6 File Offset: 0x001A01C6
		public virtual TaskStatus to()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpm());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.GetChild(this.index.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x001A2004 File Offset: 0x001A0204
		public virtual void hrn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040010C7 RID: 4295
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010C8 RID: 4296
		[Tooltip("The index of the child")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt index;

		// Token: 0x040010C9 RID: 4297
		[Tooltip("The child of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform storeValue;

		// Token: 0x040010CA RID: 4298
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010CB RID: 4299
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
