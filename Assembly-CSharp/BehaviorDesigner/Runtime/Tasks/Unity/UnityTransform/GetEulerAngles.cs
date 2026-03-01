using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002F9 RID: 761
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the euler angles of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetEulerAngles : Action
	{
		// Token: 0x060039E4 RID: 14820 RVA: 0x001A20CF File Offset: 0x001A02CF
		public virtual TaskStatus br()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpn());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.eulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x001A2102 File Offset: 0x001A0302
		public virtual TaskStatus mgc()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpo());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.eulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x001A2135 File Offset: 0x001A0335
		public virtual void dwu()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x001A2135 File Offset: 0x001A0335
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x001A214E File Offset: 0x001A034E
		public virtual TaskStatus czo()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpp());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.eulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x001A2181 File Offset: 0x001A0381
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.eulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x001A21B4 File Offset: 0x001A03B4
		public virtual void dke()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x001A21F4 File Offset: 0x001A03F4
		public virtual TaskStatus bab()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpq());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.eulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x001A2228 File Offset: 0x001A0428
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

		// Token: 0x040010D0 RID: 4304
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010D1 RID: 4305
		[Tooltip("The euler angles of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010D2 RID: 4306
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010D3 RID: 4307
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
