using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000377 RID: 887
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the rotation of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRotation : Action
	{
		// Token: 0x06003E4F RID: 15951 RVA: 0x001AB874 File Offset: 0x001A9A74
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E50 RID: 15952 RVA: 0x001AB8B4 File Offset: 0x001A9AB4
		public virtual void llp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E51 RID: 15953 RVA: 0x001AB8F4 File Offset: 0x001A9AF4
		public virtual void gnu()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003E52 RID: 15954 RVA: 0x001AB90D File Offset: 0x001A9B0D
		public virtual TaskStatus bgl()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwn());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003E54 RID: 15956 RVA: 0x001AB8F4 File Offset: 0x001A9AF4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003E55 RID: 15957 RVA: 0x001AB8F4 File Offset: 0x001A9AF4
		public virtual void gwy()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x001AB940 File Offset: 0x001A9B40
		public virtual void kxf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E57 RID: 15959 RVA: 0x001AB980 File Offset: 0x001A9B80
		public virtual void dfv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x001AB8F4 File Offset: 0x001A9AF4
		public virtual void kr()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x06003E59 RID: 15961 RVA: 0x001AB9C0 File Offset: 0x001A9BC0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.rotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003E5A RID: 15962 RVA: 0x001AB8F4 File Offset: 0x001A9AF4
		public virtual void cqv()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x04001272 RID: 4722
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001273 RID: 4723
		[Tooltip("The rotation of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeValue;

		// Token: 0x04001274 RID: 4724
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001275 RID: 4725
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
