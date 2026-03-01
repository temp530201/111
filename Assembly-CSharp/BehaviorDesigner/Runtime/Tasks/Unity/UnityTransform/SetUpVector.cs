using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000312 RID: 786
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Sets the up vector of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetUpVector : Action
	{
		// Token: 0x06003AE3 RID: 15075 RVA: 0x001A4758 File Offset: 0x001A2958
		public virtual TaskStatus oog()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrl());
				return TaskStatus.Failure;
			}
			this.targetTransform.up = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x001A478B File Offset: 0x001A298B
		public virtual TaskStatus deg()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrm());
				return TaskStatus.Failure;
			}
			this.targetTransform.up = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x001A47BE File Offset: 0x001A29BE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x001A47D8 File Offset: 0x001A29D8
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

		// Token: 0x06003AE7 RID: 15079 RVA: 0x001A47BE File Offset: 0x001A29BE
		public virtual void dlo()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x001A4818 File Offset: 0x001A2A18
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.up = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x001A484C File Offset: 0x001A2A4C
		public virtual void kxp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001139 RID: 4409
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400113A RID: 4410
		[Tooltip("The position of the Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x0400113B RID: 4411
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x0400113C RID: 4412
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
