using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004AC RID: 1196
	[TaskDescription("Pursue the target specified using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("e1387dd5098c1f7449253a17b3b39784", "c29eb3ccdfa67a744971276c325e44ea")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Pursue : NavMeshMovement
	{
		// Token: 0x0600497F RID: 18815 RVA: 0x001C9F00 File Offset: 0x001C8100
		private Vector3 bwa()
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
			Vector3 vector = this.targetPosition;
			this.targetPosition = this.m_Target.Value.transform.position;
			return this.targetPosition + (this.targetPosition - vector) * num;
		}

		// Token: 0x06004980 RID: 18816 RVA: 0x001C9FBF File Offset: 0x001C81BF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.HasArrived())
			{
				return TaskStatus.Success;
			}
			this.SetDestination(this.Target());
			return TaskStatus.Running;
		}

		// Token: 0x06004981 RID: 18817 RVA: 0x001C9FD9 File Offset: 0x001C81D9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			base.OnStart();
			this.targetPosition = this.m_Target.Value.transform.position;
			this.SetDestination(this.Target());
		}

		// Token: 0x06004982 RID: 18818 RVA: 0x001CA009 File Offset: 0x001C8209
		public virtual void nae()
		{
			base.OnReset();
			this.m_TargetDistPrediction = -9320f;
			this.m_TargetDistPredictionMult = -9551f;
			this.m_Target = null;
		}

		// Token: 0x06004984 RID: 18820 RVA: 0x001CA060 File Offset: 0x001C8260
		public virtual void ldt()
		{
			base.OnReset();
			this.m_TargetDistPrediction = 3351f;
			this.m_TargetDistPredictionMult = 1785f;
			this.m_Target = null;
		}

		// Token: 0x06004985 RID: 18821 RVA: 0x001CA08F File Offset: 0x001C828F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_TargetDistPrediction = 20f;
			this.m_TargetDistPredictionMult = 20f;
			this.m_Target = null;
		}

		// Token: 0x06004986 RID: 18822 RVA: 0x001CA0C0 File Offset: 0x001C82C0
		private Vector3 cpz()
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
			Vector3 vector = this.targetPosition;
			this.targetPosition = this.m_Target.Value.transform.position;
			return this.targetPosition + (this.targetPosition - vector) * num;
		}

		// Token: 0x06004987 RID: 18823 RVA: 0x001CA180 File Offset: 0x001C8380
		private Vector3 bya()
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
			Vector3 vector = this.targetPosition;
			this.targetPosition = this.m_Target.Value.transform.position;
			return this.targetPosition + (this.targetPosition - vector) * num;
		}

		// Token: 0x06004988 RID: 18824 RVA: 0x001CA240 File Offset: 0x001C8440
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 Target()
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
			Vector3 vector = this.targetPosition;
			this.targetPosition = this.m_Target.Value.transform.position;
			return this.targetPosition + (this.targetPosition - vector) * num;
		}

		// Token: 0x06004989 RID: 18825 RVA: 0x001C9FBF File Offset: 0x001C81BF
		public virtual TaskStatus ipg()
		{
			if (this.HasArrived())
			{
				return TaskStatus.Success;
			}
			this.SetDestination(this.Target());
			return TaskStatus.Running;
		}

		// Token: 0x0600498A RID: 18826 RVA: 0x001CA2FF File Offset: 0x001C84FF
		public virtual void fky()
		{
			base.OnReset();
			this.m_TargetDistPrediction = -6199f;
			this.m_TargetDistPredictionMult = 7822f;
			this.m_Target = null;
		}

		// Token: 0x0600498B RID: 18827 RVA: 0x001CA32E File Offset: 0x001C852E
		public virtual void deg()
		{
			base.OnReset();
			this.m_TargetDistPrediction = 74f;
			this.m_TargetDistPredictionMult = 6214f;
			this.m_Target = null;
		}

		// Token: 0x04001712 RID: 5906
		[Tooltip("How far to predict the distance ahead of the target. Lower values indicate less distance should be predicated")]
		[FormerlySerializedAs("targetDistPrediction")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_TargetDistPrediction = 20f;

		// Token: 0x04001713 RID: 5907
		[Tooltip("Multiplier for predicting the look ahead distance")]
		[FormerlySerializedAs("targetDistPredictionMult")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_TargetDistPredictionMult = 20f;

		// Token: 0x04001714 RID: 5908
		[Tooltip("The GameObject that the agent is pursuing")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;

		// Token: 0x04001715 RID: 5909
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 targetPosition;
	}
}
