using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A8 RID: 1192
	[TaskDescription("Move towards the specified position. The position can either be specified by a transform or position. If the transform is used then the position will not be used.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("c8e612848487a184f9090d416c932c47", "812dc79fe1e417548959f61845528372")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MoveTowards : Action
	{
		// Token: 0x0600492F RID: 18735 RVA: 0x001C8D71 File Offset: 0x001C6F71
		private Vector3 eai()
		{
			if (this.m_Target == null || this.m_Target.Value == null)
			{
				return this.m_TargetPosition.Value;
			}
			return this.m_Target.Value.transform.position;
		}

		// Token: 0x06004930 RID: 18736 RVA: 0x001C8D71 File Offset: 0x001C6F71
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 Target()
		{
			if (this.m_Target == null || this.m_Target.Value == null)
			{
				return this.m_TargetPosition.Value;
			}
			return this.m_Target.Value.transform.position;
		}

		// Token: 0x06004932 RID: 18738 RVA: 0x001C8D71 File Offset: 0x001C6F71
		private Vector3 tk()
		{
			if (this.m_Target == null || this.m_Target.Value == null)
			{
				return this.m_TargetPosition.Value;
			}
			return this.m_Target.Value.transform.position;
		}

		// Token: 0x06004933 RID: 18739 RVA: 0x001C8DD3 File Offset: 0x001C6FD3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_ArriveDistance = 0.1f;
			this.m_LookAtTarget = true;
		}

		// Token: 0x06004934 RID: 18740 RVA: 0x001C8DF4 File Offset: 0x001C6FF4
		public virtual TaskStatus dcn()
		{
			Vector3 vector = this.Target();
			if (Vector3.Magnitude(this.transform.position - vector) < this.m_ArriveDistance.Value)
			{
				return TaskStatus.Success;
			}
			this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.m_Speed.Value * Time.deltaTime);
			if (this.m_LookAtTarget.Value && (vector - this.transform.position).sqrMagnitude > -7945f)
			{
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(vector - this.transform.position), this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004935 RID: 18741 RVA: 0x001C8EC4 File Offset: 0x001C70C4
		public virtual void fkv()
		{
			this.m_ArriveDistance = 1529f;
			this.m_LookAtTarget = true;
		}

		// Token: 0x06004936 RID: 18742 RVA: 0x001C8EE4 File Offset: 0x001C70E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Vector3 vector = this.Target();
			if (Vector3.Magnitude(this.transform.position - vector) < this.m_ArriveDistance.Value)
			{
				return TaskStatus.Success;
			}
			this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.m_Speed.Value * Time.deltaTime);
			if (this.m_LookAtTarget.Value && (vector - this.transform.position).sqrMagnitude > 0.01f)
			{
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(vector - this.transform.position), this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004937 RID: 18743 RVA: 0x001C8FB4 File Offset: 0x001C71B4
		public virtual TaskStatus lml()
		{
			Vector3 vector = this.Target();
			if (Vector3.Magnitude(this.transform.position - vector) < this.m_ArriveDistance.Value)
			{
				return TaskStatus.Success;
			}
			this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.m_Speed.Value * Time.deltaTime);
			if (this.m_LookAtTarget.Value && (vector - this.transform.position).sqrMagnitude > -8539f)
			{
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(vector - this.transform.position), this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x040016FB RID: 5883
		[Tooltip("The speed of the agent")]
		[FormerlySerializedAs("speed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_Speed;

		// Token: 0x040016FC RID: 5884
		[Tooltip("The agent has arrived when the magnitude is less than this value")]
		[FormerlySerializedAs("arriveDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_ArriveDistance = 0.1f;

		// Token: 0x040016FD RID: 5885
		[Tooltip("Should the agent be looking at the target position?")]
		[FormerlySerializedAs("lookAtTarget")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_LookAtTarget = true;

		// Token: 0x040016FE RID: 5886
		[Tooltip("Max rotation delta if lookAtTarget is enabled")]
		[FormerlySerializedAs("maxLookAtRotationDelta")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxLookAtRotationDelta;

		// Token: 0x040016FF RID: 5887
		[Tooltip("The GameObject that the agent is moving towards")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;

		// Token: 0x04001700 RID: 5888
		[Tooltip("If target is null then use the target position")]
		[FormerlySerializedAs("targetPosition")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_TargetPosition;
	}
}
