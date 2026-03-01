using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002F6 RID: 758
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Gets the Angle between a GameObject's forward direction and a target. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAngleToTarget : Action
	{
		// Token: 0x060039C9 RID: 14793 RVA: 0x001A19F0 File Offset: 0x0019FBF0
		public virtual void ctr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x001A1A30 File Offset: 0x0019FC30
		public virtual TaskStatus dcy()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xph());
				return TaskStatus.Failure;
			}
			Vector3 vector;
			if (this.targetObject.Value != null)
			{
				vector = this.targetObject.Value.transform.InverseTransformPoint(this.targetPosition.Value);
			}
			else
			{
				vector = this.targetPosition.Value;
			}
			if (this.ignoreHeight.Value)
			{
				vector.y = this.targetTransform.position.y;
			}
			Vector3 vector2 = vector - this.targetTransform.position;
			this.storeValue.Value = Vector3.Angle(vector2, this.targetTransform.forward);
			return TaskStatus.Success;
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x001A1AEC File Offset: 0x0019FCEC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.targetObject = null;
			this.targetPosition = Vector3.zero;
			this.ignoreHeight = true;
			this.storeValue = 0f;
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x001A1B28 File Offset: 0x0019FD28
		public virtual TaskStatus chl()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpi());
				return TaskStatus.Failure;
			}
			Vector3 vector;
			if (this.targetObject.Value != null)
			{
				vector = this.targetObject.Value.transform.InverseTransformPoint(this.targetPosition.Value);
			}
			else
			{
				vector = this.targetPosition.Value;
			}
			if (this.ignoreHeight.Value)
			{
				vector.y = this.targetTransform.position.y;
			}
			Vector3 vector2 = vector - this.targetTransform.position;
			this.storeValue.Value = Vector3.Angle(vector2, this.targetTransform.forward);
			return TaskStatus.Success;
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x001A1BF8 File Offset: 0x0019FDF8
		public virtual void iwq()
		{
			this.targetGameObject = null;
			this.targetObject = null;
			this.targetPosition = Vector3.zero;
			this.ignoreHeight = true;
			this.storeValue = -9437f;
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x001A1C34 File Offset: 0x0019FE34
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

		// Token: 0x060039D0 RID: 14800 RVA: 0x001A1C74 File Offset: 0x0019FE74
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			Vector3 vector;
			if (this.targetObject.Value != null)
			{
				vector = this.targetObject.Value.transform.InverseTransformPoint(this.targetPosition.Value);
			}
			else
			{
				vector = this.targetPosition.Value;
			}
			if (this.ignoreHeight.Value)
			{
				vector.y = this.targetTransform.position.y;
			}
			Vector3 vector2 = vector - this.targetTransform.position;
			this.storeValue.Value = Vector3.Angle(vector2, this.targetTransform.forward);
			return TaskStatus.Success;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x001A1D30 File Offset: 0x0019FF30
		public virtual TaskStatus erm()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpj());
				return TaskStatus.Failure;
			}
			Vector3 vector;
			if (this.targetObject.Value != null)
			{
				vector = this.targetObject.Value.transform.InverseTransformPoint(this.targetPosition.Value);
			}
			else
			{
				vector = this.targetPosition.Value;
			}
			if (this.ignoreHeight.Value)
			{
				vector.y = this.targetTransform.position.y;
			}
			Vector3 vector2 = vector - this.targetTransform.position;
			this.storeValue.Value = Vector3.Angle(vector2, this.targetTransform.forward);
			return TaskStatus.Success;
		}

		// Token: 0x040010C0 RID: 4288
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010C1 RID: 4289
		[Tooltip("The target object to measure the angle to. If null the targetPosition will be used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetObject;

		// Token: 0x040010C2 RID: 4290
		[Tooltip("The world position to measure an angle to. If the targetObject is also not null, this value is used as an offset from that object's position.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 targetPosition;

		// Token: 0x040010C3 RID: 4291
		[Tooltip("Ignore height differences when calculating the angle?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool ignoreHeight = true;

		// Token: 0x040010C4 RID: 4292
		[Tooltip("The angle to the target")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040010C5 RID: 4293
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010C6 RID: 4294
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
