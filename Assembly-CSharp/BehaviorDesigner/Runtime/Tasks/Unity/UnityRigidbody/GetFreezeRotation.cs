using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000373 RID: 883
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the freeze rotation value of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetFreezeRotation : Action
	{
		// Token: 0x06003E23 RID: 15907 RVA: 0x001AB187 File Offset: 0x001A9387
		public virtual TaskStatus fon()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.freezeRotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x001AB1BA File Offset: 0x001A93BA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.freezeRotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003E25 RID: 15909 RVA: 0x001AB1ED File Offset: 0x001A93ED
		public virtual void oej()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E26 RID: 15910 RVA: 0x001AB202 File Offset: 0x001A9402
		public virtual TaskStatus etl()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.freezeRotation;
			return TaskStatus.Success;
		}

		// Token: 0x06003E27 RID: 15911 RVA: 0x001AB238 File Offset: 0x001A9438
		public virtual void iyg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x001AB1ED File Offset: 0x001A93ED
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x001AB278 File Offset: 0x001A9478
		public virtual void iuo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x001AB2B8 File Offset: 0x001A94B8
		public virtual void evn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E2C RID: 15916 RVA: 0x001AB2F8 File Offset: 0x001A94F8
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

		// Token: 0x06003E2D RID: 15917 RVA: 0x001AB338 File Offset: 0x001A9538
		public virtual void cji()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001262 RID: 4706
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001263 RID: 4707
		[Tooltip("The freeze rotation value of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x04001264 RID: 4708
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001265 RID: 4709
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
