using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000300 RID: 768
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the position of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetPosition : Action
	{
		// Token: 0x06003A29 RID: 14889 RVA: 0x001A2A68 File Offset: 0x001A0C68
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x001A2A68 File Offset: 0x001A0C68
		public virtual void nov()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x001A2A81 File Offset: 0x001A0C81
		public virtual TaskStatus beg()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqc());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x001A2A68 File Offset: 0x001A0C68
		public virtual void hbr()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x001A2AB4 File Offset: 0x001A0CB4
		public virtual TaskStatus ort()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x001A2AE7 File Offset: 0x001A0CE7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x001A2B1A File Offset: 0x001A0D1A
		public virtual TaskStatus byg()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqe());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x001A2A68 File Offset: 0x001A0C68
		public virtual void bfa()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x001A2B50 File Offset: 0x001A0D50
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

		// Token: 0x06003A33 RID: 14899 RVA: 0x001A2B90 File Offset: 0x001A0D90
		public virtual TaskStatus osw()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x001A2A68 File Offset: 0x001A0C68
		public virtual void hww()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040010EC RID: 4332
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010ED RID: 4333
		[Tooltip("Can the target GameObject be empty?")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010EE RID: 4334
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010EF RID: 4335
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
