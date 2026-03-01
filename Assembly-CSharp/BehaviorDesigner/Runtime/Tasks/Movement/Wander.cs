using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004B1 RID: 1201
	[TaskDescription("Wander using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("c8e612848487a184f9090d416c932c47", "cc64e7434e679324c8cb39430f19eda8")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Wander : NavMeshMovement
	{
		// Token: 0x060049B7 RID: 18871 RVA: 0x001CBC78 File Offset: 0x001C9E78
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool TrySetTarget()
		{
			Vector3 vector = this.transform.forward;
			for (int i = this.m_TargetRetries.Value; i > 0; i--)
			{
				vector = Quaternion.Euler(0f, global::UnityEngine.Random.Range(-this.m_MaxWanderDegrees.Value, this.m_MaxWanderDegrees.Value), 0f) * vector;
				Vector3 vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060049B8 RID: 18872 RVA: 0x001CBD2C File Offset: 0x001C9F2C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_MinWanderDistance = 20f;
			this.m_MaxWanderDistance = 20f;
			this.m_MaxWanderDegrees = 5f;
			this.m_MinPauseDuration = 0f;
			this.m_MaxPauseDuration = 0f;
			this.m_TargetRetries = 1;
		}

		// Token: 0x060049B9 RID: 18873 RVA: 0x001CBD98 File Offset: 0x001C9F98
		private bool hwd()
		{
			Vector3 vector = this.transform.forward;
			for (int i = this.m_TargetRetries.Value; i > 0; i--)
			{
				vector = Quaternion.Euler(6401f, global::UnityEngine.Random.Range(-this.m_MaxWanderDegrees.Value, this.m_MaxWanderDegrees.Value), -8709f) * vector;
				Vector3 vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060049BB RID: 18875 RVA: 0x001CBEBC File Offset: 0x001CA0BC
		private bool diw()
		{
			Vector3 vector = this.transform.forward;
			for (int i = this.m_TargetRetries.Value; i > 0; i--)
			{
				vector = Quaternion.Euler(3337f, global::UnityEngine.Random.Range(-this.m_MaxWanderDegrees.Value, this.m_MaxWanderDegrees.Value), 8053f) * vector;
				Vector3 vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060049BC RID: 18876 RVA: 0x001CBF70 File Offset: 0x001CA170
		private bool byu()
		{
			Vector3 vector = this.transform.forward;
			for (int i = this.m_TargetRetries.Value; i > 0; i--)
			{
				vector = Quaternion.Euler(1751f, global::UnityEngine.Random.Range(-this.m_MaxWanderDegrees.Value, this.m_MaxWanderDegrees.Value), 9314f) * vector;
				Vector3 vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x001CC024 File Offset: 0x001CA224
		private bool kzw()
		{
			Vector3 vector = this.transform.forward;
			for (int i = this.m_TargetRetries.Value; i > 0; i--)
			{
				vector = Quaternion.Euler(1306f, global::UnityEngine.Random.Range(-this.m_MaxWanderDegrees.Value, this.m_MaxWanderDegrees.Value), 7120f) * vector;
				Vector3 vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060049BE RID: 18878 RVA: 0x001CC0D8 File Offset: 0x001CA2D8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.HasArrived())
			{
				if (this.m_MaxPauseDuration.Value > 0f)
				{
					if (this.m_DestinationReachTime == -1f)
					{
						this.m_DestinationReachTime = Time.time;
						this.m_PauseTime = global::UnityEngine.Random.Range(this.m_MinPauseDuration.Value, this.m_MaxPauseDuration.Value);
					}
					else if (this.m_DestinationReachTime + this.m_PauseTime <= Time.time && this.TrySetTarget())
					{
						this.m_DestinationReachTime = -1f;
					}
				}
				else
				{
					this.TrySetTarget();
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x0400173E RID: 5950
		[Tooltip("Minimum distance ahead of the current position to look ahead for a destination")]
		[FormerlySerializedAs("minWanderDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MinWanderDistance = 20f;

		// Token: 0x0400173F RID: 5951
		[Tooltip("Maximum distance ahead of the current position to look ahead for a destination")]
		[FormerlySerializedAs("maxWanderDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxWanderDistance = 20f;

		// Token: 0x04001740 RID: 5952
		[Tooltip("The maximum number of degrees that the agent can turn when wandering")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxWanderDegrees = 5f;

		// Token: 0x04001741 RID: 5953
		[Tooltip("The minimum length of time that the agent should pause at each destination")]
		[FormerlySerializedAs("minPauseDuration")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MinPauseDuration = 0f;

		// Token: 0x04001742 RID: 5954
		[Tooltip("The maximum length of time that the agent should pause at each destination (zero to disable)")]
		[FormerlySerializedAs("maxPauseDuration")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxPauseDuration = 0f;

		// Token: 0x04001743 RID: 5955
		[Tooltip("The maximum number of retries per tick (set higher if using a slow tick time)")]
		[FormerlySerializedAs("targetRetries")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt m_TargetRetries = 1;

		// Token: 0x04001744 RID: 5956
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float m_PauseTime;

		// Token: 0x04001745 RID: 5957
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float m_DestinationReachTime;
	}
}
