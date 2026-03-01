using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000313 RID: 787
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Moves the transform in the direction and distance of translation. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Translate : Action
	{
		// Token: 0x06003AEB RID: 15083 RVA: 0x001A488C File Offset: 0x001A2A8C
		public virtual void nmj()
		{
			this.targetGameObject = null;
			this.translation = Vector3.zero;
			this.relativeTo = Space.Self;
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x001A48AC File Offset: 0x001A2AAC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.Translate(this.translation.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003AED RID: 15085 RVA: 0x001A48E5 File Offset: 0x001A2AE5
		public virtual TaskStatus ifz()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrn());
				return TaskStatus.Failure;
			}
			this.targetTransform.Translate(this.translation.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003AEE RID: 15086 RVA: 0x001A488C File Offset: 0x001A2A8C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.translation = Vector3.zero;
			this.relativeTo = Space.Self;
		}

		// Token: 0x06003AEF RID: 15087 RVA: 0x001A491E File Offset: 0x001A2B1E
		public virtual TaskStatus mzt()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xro());
				return TaskStatus.Failure;
			}
			this.targetTransform.Translate(this.translation.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003AF1 RID: 15089 RVA: 0x001A4966 File Offset: 0x001A2B66
		public virtual TaskStatus iyl()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrp());
				return TaskStatus.Failure;
			}
			this.targetTransform.Translate(this.translation.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x06003AF2 RID: 15090 RVA: 0x001A49A0 File Offset: 0x001A2BA0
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

		// Token: 0x06003AF3 RID: 15091 RVA: 0x001A488C File Offset: 0x001A2A8C
		public virtual void exd()
		{
			this.targetGameObject = null;
			this.translation = Vector3.zero;
			this.relativeTo = Space.Self;
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x001A49E0 File Offset: 0x001A2BE0
		public virtual void dgh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400113D RID: 4413
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400113E RID: 4414
		[Tooltip("Move direction and distance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 translation;

		// Token: 0x0400113F RID: 4415
		[Tooltip("Specifies which axis the rotation is relative to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Space relativeTo = Space.Self;

		// Token: 0x04001140 RID: 4416
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x04001141 RID: 4417
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
