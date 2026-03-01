using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000310 RID: 784
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Sets the right vector of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetRightVector : Action
	{
		// Token: 0x06003AD0 RID: 15056 RVA: 0x001A44F0 File Offset: 0x001A26F0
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

		// Token: 0x06003AD2 RID: 15058 RVA: 0x001A4530 File Offset: 0x001A2730
		public virtual TaskStatus fkk()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrh());
				return TaskStatus.Failure;
			}
			this.targetTransform.right = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x001A4563 File Offset: 0x001A2763
		public virtual TaskStatus fvl()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xri());
				return TaskStatus.Failure;
			}
			this.targetTransform.right = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x001A4596 File Offset: 0x001A2796
		public virtual void cje()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x001A4596 File Offset: 0x001A2796
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003AD6 RID: 15062 RVA: 0x001A45AF File Offset: 0x001A27AF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.right = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x001A45E2 File Offset: 0x001A27E2
		public virtual TaskStatus gct()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrj());
				return TaskStatus.Failure;
			}
			this.targetTransform.right = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x001A4596 File Offset: 0x001A2796
		public virtual void csz()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x001A4596 File Offset: 0x001A2796
		public virtual void mts()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x001A4615 File Offset: 0x001A2815
		public virtual TaskStatus nnf()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrk());
				return TaskStatus.Failure;
			}
			this.targetTransform.right = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001131 RID: 4401
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001132 RID: 4402
		[Tooltip("The position of the Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x04001133 RID: 4403
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x04001134 RID: 4404
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
