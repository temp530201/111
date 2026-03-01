using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000307 RID: 775
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Applies a rotation. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RotateAround : Action
	{
		// Token: 0x06003A73 RID: 14963 RVA: 0x001A3724 File Offset: 0x001A1924
		public virtual void sn()
		{
			this.targetGameObject = null;
			this.point = Vector3.zero;
			this.axis = Vector3.zero;
			this.angle = -3625f;
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x001A3760 File Offset: 0x001A1960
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

		// Token: 0x06003A75 RID: 14965 RVA: 0x001A37A0 File Offset: 0x001A19A0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.point = Vector3.zero;
			this.axis = Vector3.zero;
			this.angle = 0f;
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x001A37DC File Offset: 0x001A19DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.RotateAround(this.point.Value, this.axis.Value, this.angle.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x001A3830 File Offset: 0x001A1A30
		public virtual void cpq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x001A3870 File Offset: 0x001A1A70
		public virtual TaskStatus hjy()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqv());
				return TaskStatus.Failure;
			}
			this.targetTransform.RotateAround(this.point.Value, this.axis.Value, this.angle.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x001A38C4 File Offset: 0x001A1AC4
		public virtual TaskStatus keo()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqw());
				return TaskStatus.Failure;
			}
			this.targetTransform.RotateAround(this.point.Value, this.axis.Value, this.angle.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x001A3918 File Offset: 0x001A1B18
		public virtual void hgl()
		{
			this.targetGameObject = null;
			this.point = Vector3.zero;
			this.axis = Vector3.zero;
			this.angle = 6542f;
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x001A3951 File Offset: 0x001A1B51
		public virtual void dy()
		{
			this.targetGameObject = null;
			this.point = Vector3.zero;
			this.axis = Vector3.zero;
			this.angle = 5898f;
		}

		// Token: 0x0400110B RID: 4363
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400110C RID: 4364
		[Tooltip("Point to rotate around")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 point;

		// Token: 0x0400110D RID: 4365
		[Tooltip("Axis to rotate around")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 axis;

		// Token: 0x0400110E RID: 4366
		[Tooltip("Amount to rotate")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat angle;

		// Token: 0x0400110F RID: 4367
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x04001110 RID: 4368
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
