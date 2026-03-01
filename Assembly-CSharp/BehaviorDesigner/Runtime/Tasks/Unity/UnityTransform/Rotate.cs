using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000306 RID: 774
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Applies a rotation. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Rotate : Action
	{
		// Token: 0x06003A69 RID: 14953 RVA: 0x001A350C File Offset: 0x001A170C
		public virtual TaskStatus hdf()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqs());
				return TaskStatus.Failure;
			}
			this.targetTransform.Rotate(this.eulerAngles.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x001A3548 File Offset: 0x001A1748
		public virtual void jhk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x001A3597 File Offset: 0x001A1797
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.eulerAngles = Vector3.zero;
			this.relativeTo = Space.Self;
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x001A35B7 File Offset: 0x001A17B7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.Rotate(this.eulerAngles.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003A6E RID: 14958 RVA: 0x001A35F0 File Offset: 0x001A17F0
		public virtual void gjb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A6F RID: 14959 RVA: 0x001A3630 File Offset: 0x001A1830
		public virtual void nxa()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A70 RID: 14960 RVA: 0x001A3670 File Offset: 0x001A1870
		public virtual TaskStatus cgx()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqt());
				return TaskStatus.Failure;
			}
			this.targetTransform.Rotate(this.eulerAngles.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x001A36A9 File Offset: 0x001A18A9
		public virtual TaskStatus mol()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqu());
				return TaskStatus.Failure;
			}
			this.targetTransform.Rotate(this.eulerAngles.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x001A36E4 File Offset: 0x001A18E4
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

		// Token: 0x04001106 RID: 4358
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001107 RID: 4359
		[Tooltip("Amount to rotate")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 eulerAngles;

		// Token: 0x04001108 RID: 4360
		[Tooltip("Specifies which axis the rotation is relative to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Space relativeTo = Space.Self;

		// Token: 0x04001109 RID: 4361
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x0400110A RID: 4362
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
