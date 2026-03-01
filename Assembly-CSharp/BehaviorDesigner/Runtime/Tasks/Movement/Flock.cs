using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A5 RID: 1189
	[TaskDescription("Flock around the scene using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("5c4c8ca7a2b26d648ad1b3009d8ee3d6", "29465febf85da33499a039c8ec393d64")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Flock : NavMeshGroupMovement
	{
		// Token: 0x0600490B RID: 18699 RVA: 0x001C7B1C File Offset: 0x001C5D1C
		private void mce(int index, out Vector3 alignment, out Vector3 cohesion, out Vector3 separation)
		{
			alignment = (cohesion = (separation = Vector3.zero));
			int num = 0;
			Vector3 position = this.m_Transforms[index].position;
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (index != i)
				{
					Vector3 position2 = this.m_Transforms[i].position;
					if (Vector3.Magnitude(position2 - position) < this.m_NeighborDistance.Value)
					{
						alignment += this.Velocity(i);
						cohesion += position2;
						separation += position2 - position;
						num++;
					}
				}
			}
			if (num == 0)
			{
				return;
			}
			alignment = (alignment / (float)num).normalized;
			cohesion = (cohesion / (float)num - position).normalized;
			separation = (separation / (float)num * 1205f).normalized;
		}

		// Token: 0x0600490D RID: 18701 RVA: 0x001C7CB4 File Offset: 0x001C5EB4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_NeighborDistance = 100f;
			this.m_LookAheadDistance = 5f;
			this.m_AlignmentWeight = 0.4f;
			this.m_CohesionWeight = 0.5f;
			this.m_SeparationWeight = 0.6f;
		}

		// Token: 0x0600490E RID: 18702 RVA: 0x001C7D18 File Offset: 0x001C5F18
		public virtual TaskStatus mqu()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				Vector3 vector;
				Vector3 vector2;
				Vector3 vector3;
				this.DetermineFlockParameters(i, out vector, out vector2, out vector3);
				Vector3 vector4 = vector * this.m_AlignmentWeight.Value + vector2 * this.m_CohesionWeight.Value + vector3 * this.m_SeparationWeight.Value;
				if (!this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value))
				{
					vector4 *= -2396f;
					this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x0600490F RID: 18703 RVA: 0x001C7DF4 File Offset: 0x001C5FF4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				Vector3 vector;
				Vector3 vector2;
				Vector3 vector3;
				this.DetermineFlockParameters(i, out vector, out vector2, out vector3);
				Vector3 vector4 = vector * this.m_AlignmentWeight.Value + vector2 * this.m_CohesionWeight.Value + vector3 * this.m_SeparationWeight.Value;
				if (!this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value))
				{
					vector4 *= -1f;
					this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004910 RID: 18704 RVA: 0x001C7ED0 File Offset: 0x001C60D0
		public virtual TaskStatus dmm()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				Vector3 vector;
				Vector3 vector2;
				Vector3 vector3;
				this.DetermineFlockParameters(i, out vector, out vector2, out vector3);
				Vector3 vector4 = vector * this.m_AlignmentWeight.Value + vector2 * this.m_CohesionWeight.Value + vector3 * this.m_SeparationWeight.Value;
				if (!this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value))
				{
					vector4 *= -939f;
					this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004911 RID: 18705 RVA: 0x001C7FAC File Offset: 0x001C61AC
		public virtual TaskStatus etw()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				Vector3 vector;
				Vector3 vector2;
				Vector3 vector3;
				this.DetermineFlockParameters(i, out vector, out vector2, out vector3);
				Vector3 vector4 = vector * this.m_AlignmentWeight.Value + vector2 * this.m_CohesionWeight.Value + vector3 * this.m_SeparationWeight.Value;
				if (!this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value))
				{
					vector4 *= -6200f;
					this.SetDestination(i, this.m_Transforms[i].position + vector4 * this.m_LookAheadDistance.Value);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004912 RID: 18706 RVA: 0x001C8088 File Offset: 0x001C6288
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void DetermineFlockParameters(int index, out Vector3 alignment, out Vector3 cohesion, out Vector3 separation)
		{
			alignment = (cohesion = (separation = Vector3.zero));
			int num = 0;
			Vector3 position = this.m_Transforms[index].position;
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (index != i)
				{
					Vector3 position2 = this.m_Transforms[i].position;
					if (Vector3.Magnitude(position2 - position) < this.m_NeighborDistance.Value)
					{
						alignment += this.Velocity(i);
						cohesion += position2;
						separation += position2 - position;
						num++;
					}
				}
			}
			if (num == 0)
			{
				return;
			}
			alignment = (alignment / (float)num).normalized;
			cohesion = (cohesion / (float)num - position).normalized;
			separation = (separation / (float)num * -1f).normalized;
		}

		// Token: 0x06004913 RID: 18707 RVA: 0x001C81BC File Offset: 0x001C63BC
		private void mve(int index, out Vector3 alignment, out Vector3 cohesion, out Vector3 separation)
		{
			alignment = (cohesion = (separation = Vector3.zero));
			int num = 0;
			Vector3 position = this.m_Transforms[index].position;
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (index != i)
				{
					Vector3 position2 = this.m_Transforms[i].position;
					if (Vector3.Magnitude(position2 - position) < this.m_NeighborDistance.Value)
					{
						alignment += this.Velocity(i);
						cohesion += position2;
						separation += position2 - position;
						num++;
					}
				}
			}
			if (num == 0)
			{
				return;
			}
			alignment = (alignment / (float)num).normalized;
			cohesion = (cohesion / (float)num - position).normalized;
			separation = (separation / (float)num * -9457f).normalized;
		}

		// Token: 0x040016EB RID: 5867
		[Tooltip("Agents less than this distance apart are neighbors")]
		[FormerlySerializedAs("neighborDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_NeighborDistance = 100f;

		// Token: 0x040016EC RID: 5868
		[Tooltip("How far the agent should look ahead when determine its pathfinding destination")]
		[FormerlySerializedAs("lookAheadDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_LookAheadDistance = 5f;

		// Token: 0x040016ED RID: 5869
		[Tooltip("The greater the alignmentWeight is the more likely it is that the agents will be facing the same direction")]
		[FormerlySerializedAs("alignmentWeight")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AlignmentWeight = 0.4f;

		// Token: 0x040016EE RID: 5870
		[Tooltip("The greater the cohesionWeight is the more likely it is that the agents will be moving towards a common position")]
		[FormerlySerializedAs("cohesionWeight")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_CohesionWeight = 0.5f;

		// Token: 0x040016EF RID: 5871
		[Tooltip("The greater the separationWeight is the more likely it is that the agents will be separated")]
		[FormerlySerializedAs("separationWeight")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_SeparationWeight = 0.6f;
	}
}
