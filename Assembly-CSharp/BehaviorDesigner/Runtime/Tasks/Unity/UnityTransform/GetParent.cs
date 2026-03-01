using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002FF RID: 767
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the parent of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetParent : Action
	{
		// Token: 0x06003A1D RID: 14877 RVA: 0x001A28C7 File Offset: 0x001A0AC7
		public virtual TaskStatus dtu()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpz());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.parent;
			return TaskStatus.Success;
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x001A28FA File Offset: 0x001A0AFA
		public virtual void nsl()
		{
			this.targetGameObject = null;
			this.storeValue = null;
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x001A28FA File Offset: 0x001A0AFA
		public virtual void fwf()
		{
			this.targetGameObject = null;
			this.storeValue = null;
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x001A290A File Offset: 0x001A0B0A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.parent;
			return TaskStatus.Success;
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x001A28FA File Offset: 0x001A0AFA
		public virtual void cuk()
		{
			this.targetGameObject = null;
			this.storeValue = null;
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x001A2940 File Offset: 0x001A0B40
		public virtual void lme()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x001A2980 File Offset: 0x001A0B80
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

		// Token: 0x06003A25 RID: 14885 RVA: 0x001A29C0 File Offset: 0x001A0BC0
		public virtual TaskStatus ktx()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqa());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.parent;
			return TaskStatus.Success;
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x001A28FA File Offset: 0x001A0AFA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = null;
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x001A29F3 File Offset: 0x001A0BF3
		public virtual TaskStatus cgo()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqb());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.parent;
			return TaskStatus.Success;
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x001A2A28 File Offset: 0x001A0C28
		public virtual void foo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040010E8 RID: 4328
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010E9 RID: 4329
		[Tooltip("The parent of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform storeValue;

		// Token: 0x040010EA RID: 4330
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010EB RID: 4331
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
