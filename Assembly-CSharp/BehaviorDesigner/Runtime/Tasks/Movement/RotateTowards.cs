using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004AE RID: 1198
	[TaskDescription("Rotates towards the specified rotation. The rotation can either be specified by a transform or rotation. If the transform is used then the rotation will not be used.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("04fb8138ea905c04ea39265f778fe1a4", "9bded0edc8b2a2f478fc28396fa41df2")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RotateTowards : Action
	{
		// Token: 0x06004998 RID: 18840 RVA: 0x001CA92C File Offset: 0x001C8B2C
		public virtual void ide()
		{
			this.m_UsePhysics2D = false;
			this.m_RotationEpsilon = 5002f;
			this.m_MaxLookAtRotationDelta = -8967f;
			this.m_OnlyY = false;
			this.m_Target = null;
			this.m_TargetRotation = Vector3.zero;
		}

		// Token: 0x06004999 RID: 18841 RVA: 0x001CA984 File Offset: 0x001C8B84
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Quaternion Target()
		{
			if (this.m_Target == null || this.m_Target.Value == null)
			{
				return Quaternion.Euler(this.m_TargetRotation.Value);
			}
			Vector3 vector = this.m_Target.Value.transform.position - this.transform.position;
			if (this.m_OnlyY.Value)
			{
				vector.y = 0f;
			}
			if (this.m_UsePhysics2D)
			{
				return Quaternion.AngleAxis(Mathf.Atan2(vector.y, vector.x) * 57.29578f, Vector3.forward);
			}
			return Quaternion.LookRotation(vector);
		}

		// Token: 0x0600499A RID: 18842 RVA: 0x001CAA2C File Offset: 0x001C8C2C
		public virtual TaskStatus lyu()
		{
			Quaternion quaternion = this.Target();
			if (Quaternion.Angle(this.transform.rotation, quaternion) < this.m_RotationEpsilon.Value)
			{
				return TaskStatus.Success;
			}
			this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.m_MaxLookAtRotationDelta.Value);
			return TaskStatus.Running;
		}

		// Token: 0x0600499C RID: 18844 RVA: 0x001CAAB0 File Offset: 0x001C8CB0
		public virtual void btc()
		{
			this.m_UsePhysics2D = false;
			this.m_RotationEpsilon = 7670f;
			this.m_MaxLookAtRotationDelta = -9809f;
			this.m_OnlyY = false;
			this.m_Target = null;
			this.m_TargetRotation = Vector3.zero;
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x001CAB08 File Offset: 0x001C8D08
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_UsePhysics2D = false;
			this.m_RotationEpsilon = 0.5f;
			this.m_MaxLookAtRotationDelta = 1f;
			this.m_OnlyY = false;
			this.m_Target = null;
			this.m_TargetRotation = Vector3.zero;
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x001CAB60 File Offset: 0x001C8D60
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Quaternion quaternion = this.Target();
			if (Quaternion.Angle(this.transform.rotation, quaternion) < this.m_RotationEpsilon.Value)
			{
				return TaskStatus.Success;
			}
			this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.m_MaxLookAtRotationDelta.Value);
			return TaskStatus.Running;
		}

		// Token: 0x0400171C RID: 5916
		[Tooltip("Should the 2D version be used?")]
		[FormerlySerializedAs("usePhysics2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool m_UsePhysics2D;

		// Token: 0x0400171D RID: 5917
		[Tooltip("The agent is done rotating when the angle is less than this value")]
		[FormerlySerializedAs("rotationEpsilon")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_RotationEpsilon = 0.5f;

		// Token: 0x0400171E RID: 5918
		[Tooltip("The maximum number of angles the agent can rotate in a single tick")]
		[FormerlySerializedAs("maxLookAtRotationDelta")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxLookAtRotationDelta = 1f;

		// Token: 0x0400171F RID: 5919
		[Tooltip("Should the rotation only affect the Y axis?")]
		[FormerlySerializedAs("onlyY")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_OnlyY;

		// Token: 0x04001720 RID: 5920
		[Tooltip("The GameObject that the agent is rotating towards")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;

		// Token: 0x04001721 RID: 5921
		[Tooltip("If target is null then use the target rotation")]
		[FormerlySerializedAs("targetRotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_TargetRotation;
	}
}
