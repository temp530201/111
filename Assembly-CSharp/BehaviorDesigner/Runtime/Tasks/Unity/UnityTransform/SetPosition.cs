using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x0200030F RID: 783
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Sets the position of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetPosition : Action
	{
		// Token: 0x06003AC3 RID: 15043 RVA: 0x001A4330 File Offset: 0x001A2530
		public virtual void hdp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x001A4370 File Offset: 0x001A2570
		public virtual void nqq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x001A43B0 File Offset: 0x001A25B0
		public virtual void ffo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x001A43F0 File Offset: 0x001A25F0
		public virtual void kri()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x001A4409 File Offset: 0x001A2609
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.position = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x001A43F0 File Offset: 0x001A25F0
		public virtual void csv()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x001A443C File Offset: 0x001A263C
		public virtual TaskStatus hu()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrg());
				return TaskStatus.Failure;
			}
			this.targetTransform.position = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x001A4470 File Offset: 0x001A2670
		public virtual void gqp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x001A43F0 File Offset: 0x001A25F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x001A43F0 File Offset: 0x001A25F0
		public virtual void nao()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x001A43F0 File Offset: 0x001A25F0
		public virtual void elg()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x001A44B0 File Offset: 0x001A26B0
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

		// Token: 0x0400112D RID: 4397
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400112E RID: 4398
		[Tooltip("The position of the Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x0400112F RID: 4399
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x04001130 RID: 4400
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
