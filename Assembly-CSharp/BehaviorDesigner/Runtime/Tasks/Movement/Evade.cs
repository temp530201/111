using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A3 RID: 1187
	[TaskDescription("Evade the target specified using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("cecc9277e75f9964e98d167be763695c", "992feefbe2d39f945b808bed5b4f0986")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Evade : NavMeshMovement
	{
		// Token: 0x060048F2 RID: 18674 RVA: 0x001C7200 File Offset: 0x001C5400
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_EvadeDistance = 10f;
			this.m_LookAheadDistance = 5f;
			this.m_TargetDistPrediction = 20f;
			this.m_TargetDistPredictionMult = 20f;
			this.m_Target = null;
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x001C725C File Offset: 0x001C545C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			base.OnStart();
			this.m_TargetPosition = this.m_Target.Value.transform.position;
			if (this.m_MaxInterations == 0)
			{
				Debug.LogWarning(a.ypo());
				this.m_MaxInterations = 1;
			}
			this.SetDestination(this.Target(0));
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x001C72B4 File Offset: 0x001C54B4
		private Vector3 kos(int iteration)
		{
			float magnitude = (this.m_Target.Value.transform.position - this.transform.position).magnitude;
			float magnitude2 = this.Velocity().magnitude;
			float num;
			if (magnitude2 <= magnitude / this.m_TargetDistPrediction.Value)
			{
				num = this.m_TargetDistPrediction.Value;
			}
			else
			{
				num = magnitude / magnitude2 * this.m_TargetDistPredictionMult.Value;
			}
			Vector3 targetPosition = this.m_TargetPosition;
			this.m_TargetPosition = this.m_Target.Value.transform.position;
			Vector3 vector = this.m_TargetPosition + (this.m_TargetPosition - targetPosition) * num;
			return this.transform.position + (this.transform.position - vector).normalized * this.m_LookAheadDistance.Value * (float)((this.m_MaxInterations - iteration) / this.m_MaxInterations);
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x001C73C8 File Offset: 0x001C55C8
		public virtual TaskStatus kro()
		{
			if (Vector3.Magnitude(this.transform.position - this.m_Target.Value.transform.position) > this.m_EvadeDistance.Value)
			{
				return TaskStatus.Success;
			}
			int num = 0;
			while (!this.SetDestination(this.Target(num)) && num < this.m_MaxInterations - 1)
			{
				num++;
			}
			return TaskStatus.Running;
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x001C7490 File Offset: 0x001C5690
		private Vector3 lde(int iteration)
		{
			float magnitude = (this.m_Target.Value.transform.position - this.transform.position).magnitude;
			float magnitude2 = this.Velocity().magnitude;
			float num;
			if (magnitude2 <= magnitude / this.m_TargetDistPrediction.Value)
			{
				num = this.m_TargetDistPrediction.Value;
			}
			else
			{
				num = magnitude / magnitude2 * this.m_TargetDistPredictionMult.Value;
			}
			Vector3 targetPosition = this.m_TargetPosition;
			this.m_TargetPosition = this.m_Target.Value.transform.position;
			Vector3 vector = this.m_TargetPosition + (this.m_TargetPosition - targetPosition) * num;
			return this.transform.position + (this.transform.position - vector).normalized * this.m_LookAheadDistance.Value * (float)((this.m_MaxInterations - iteration) / this.m_MaxInterations);
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x001C75A4 File Offset: 0x001C57A4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 Target(int iteration)
		{
			float magnitude = (this.m_Target.Value.transform.position - this.transform.position).magnitude;
			float magnitude2 = this.Velocity().magnitude;
			float num;
			if (magnitude2 <= magnitude / this.m_TargetDistPrediction.Value)
			{
				num = this.m_TargetDistPrediction.Value;
			}
			else
			{
				num = magnitude / magnitude2 * this.m_TargetDistPredictionMult.Value;
			}
			Vector3 targetPosition = this.m_TargetPosition;
			this.m_TargetPosition = this.m_Target.Value.transform.position;
			Vector3 vector = this.m_TargetPosition + (this.m_TargetPosition - targetPosition) * num;
			return this.transform.position + (this.transform.position - vector).normalized * this.m_LookAheadDistance.Value * (float)((this.m_MaxInterations - iteration) / this.m_MaxInterations);
		}

		// Token: 0x060048F9 RID: 18681 RVA: 0x001C76B8 File Offset: 0x001C58B8
		public virtual void fhw()
		{
			base.OnReset();
			this.m_EvadeDistance = -475f;
			this.m_LookAheadDistance = -3795f;
			this.m_TargetDistPrediction = 2452f;
			this.m_TargetDistPredictionMult = 7190f;
			this.m_Target = null;
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x001C7714 File Offset: 0x001C5914
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (Vector3.Magnitude(this.transform.position - this.m_Target.Value.transform.position) > this.m_EvadeDistance.Value)
			{
				return TaskStatus.Success;
			}
			int num = 0;
			while (!this.SetDestination(this.Target(num)) && num < this.m_MaxInterations - 1)
			{
				num++;
			}
			return TaskStatus.Running;
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x001C7780 File Offset: 0x001C5980
		private Vector3 mqp(int iteration)
		{
			float magnitude = (this.m_Target.Value.transform.position - this.transform.position).magnitude;
			float magnitude2 = this.Velocity().magnitude;
			float num;
			if (magnitude2 <= magnitude / this.m_TargetDistPrediction.Value)
			{
				num = this.m_TargetDistPrediction.Value;
			}
			else
			{
				num = magnitude / magnitude2 * this.m_TargetDistPredictionMult.Value;
			}
			Vector3 targetPosition = this.m_TargetPosition;
			this.m_TargetPosition = this.m_Target.Value.transform.position;
			Vector3 vector = this.m_TargetPosition + (this.m_TargetPosition - targetPosition) * num;
			return this.transform.position + (this.transform.position - vector).normalized * this.m_LookAheadDistance.Value * (float)((this.m_MaxInterations - iteration) / this.m_MaxInterations);
		}

		// Token: 0x040016E0 RID: 5856
		[Tooltip("The agent has evaded when the magnitude is greater than this value")]
		[FormerlySerializedAs("evadeDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_EvadeDistance = 10f;

		// Token: 0x040016E1 RID: 5857
		[Tooltip("The distance to look ahead when evading")]
		[FormerlySerializedAs("lookAheadDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_LookAheadDistance = 5f;

		// Token: 0x040016E2 RID: 5858
		[Tooltip("How far to predict the distance ahead of the target. Lower values indicate less distance should be predicated")]
		[FormerlySerializedAs("targetDistPrediction")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_TargetDistPrediction = 20f;

		// Token: 0x040016E3 RID: 5859
		[Tooltip("Multiplier for predicting the look ahead distance")]
		[FormerlySerializedAs("targetDistPredictionMult")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_TargetDistPredictionMult = 20f;

		// Token: 0x040016E4 RID: 5860
		[Tooltip("The GameObject that the agent is evading")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;

		// Token: 0x040016E5 RID: 5861
		[Tooltip("The maximum number of interations that the position should be set")]
		[FormerlySerializedAs("maxInterations")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int m_MaxInterations = 1;

		// Token: 0x040016E6 RID: 5862
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 m_TargetPosition;
	}
}
