using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002FC RID: 764
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the local position of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetLocalPosition : Action
	{
		// Token: 0x06003A01 RID: 14849 RVA: 0x001A255C File Offset: 0x001A075C
		public virtual void leq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A02 RID: 14850 RVA: 0x001A259C File Offset: 0x001A079C
		public virtual TaskStatus eml()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpu());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localPosition;
			return TaskStatus.Success;
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x001A25CF File Offset: 0x001A07CF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x001A25E8 File Offset: 0x001A07E8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localPosition;
			return TaskStatus.Success;
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x001A261B File Offset: 0x001A081B
		public virtual TaskStatus jpi()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpv());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localPosition;
			return TaskStatus.Success;
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x001A2650 File Offset: 0x001A0850
		public virtual void hfu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x001A25CF File Offset: 0x001A07CF
		public virtual void crg()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x001A25CF File Offset: 0x001A07CF
		public virtual void lqo()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x001A2690 File Offset: 0x001A0890
		public virtual TaskStatus mns()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localPosition;
			return TaskStatus.Success;
		}

		// Token: 0x06003A0A RID: 14858 RVA: 0x001A26C4 File Offset: 0x001A08C4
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

		// Token: 0x06003A0B RID: 14859 RVA: 0x001A2704 File Offset: 0x001A0904
		public virtual void ebj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040010DC RID: 4316
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010DD RID: 4317
		[Tooltip("The local position of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010DE RID: 4318
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010DF RID: 4319
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
