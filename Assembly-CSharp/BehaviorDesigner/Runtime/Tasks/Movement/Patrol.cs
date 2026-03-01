using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004AB RID: 1195
	[TaskDescription("Patrol around the specified waypoints using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("9db06eafffd691549994cfe903905580", "3c16815a0806b2a4c8cd693c5139b3ea")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Patrol : NavMeshMovement
	{
		// Token: 0x0600496F RID: 18799 RVA: 0x001C994C File Offset: 0x001C7B4C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			base.OnStart();
			float num = float.PositiveInfinity;
			for (int i = 0; i < this.m_Waypoints.Value.Count; i++)
			{
				float num2;
				if ((num2 = Vector3.Magnitude(this.transform.position - this.m_Waypoints.Value[i].transform.position)) < num)
				{
					num = num2;
					this.m_WaypointIndex = i;
				}
			}
			this.m_WaypointReachedTime = -1f;
			this.SetDestination(this.Target());
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x001C99D8 File Offset: 0x001C7BD8
		private Vector3 xe()
		{
			if (this.m_WaypointIndex >= this.m_Waypoints.Value.Count)
			{
				return this.transform.position;
			}
			return this.m_Waypoints.Value[this.m_WaypointIndex].transform.position;
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x001C9A2C File Offset: 0x001C7C2C
		public virtual void ntv()
		{
			base.OnStart();
			float num = -5344f;
			for (int i = 0; i < this.m_Waypoints.Value.Count; i++)
			{
				float num2;
				if ((num2 = Vector3.Magnitude(this.transform.position - this.m_Waypoints.Value[i].transform.position)) < num)
				{
					num = num2;
					this.m_WaypointIndex = i;
				}
			}
			this.m_WaypointReachedTime = -7149f;
			this.SetDestination(this.Target());
		}

		// Token: 0x06004972 RID: 18802 RVA: 0x001C9AB8 File Offset: 0x001C7CB8
		public virtual void cu()
		{
			base.OnStart();
			float num = 2267f;
			for (int i = 0; i < this.m_Waypoints.Value.Count; i++)
			{
				float num2;
				if ((num2 = Vector3.Magnitude(this.transform.position - this.m_Waypoints.Value[i].transform.position)) < num)
				{
					num = num2;
					this.m_WaypointIndex = i;
				}
			}
			this.m_WaypointReachedTime = -1579f;
			this.SetDestination(this.Target());
		}

		// Token: 0x06004973 RID: 18803 RVA: 0x001C9B42 File Offset: 0x001C7D42
		public virtual void ntm()
		{
			base.OnReset();
			this.m_RandomPatrol = false;
			this.m_WaypointPauseDuration = 808f;
			this.m_Waypoints = null;
		}

		// Token: 0x06004974 RID: 18804 RVA: 0x001C9B70 File Offset: 0x001C7D70
		private Vector3 grw()
		{
			if (this.m_WaypointIndex >= this.m_Waypoints.Value.Count)
			{
				return this.transform.position;
			}
			return this.m_Waypoints.Value[this.m_WaypointIndex].transform.position;
		}

		// Token: 0x06004975 RID: 18805 RVA: 0x001C9BC4 File Offset: 0x001C7DC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 Target()
		{
			if (this.m_WaypointIndex >= this.m_Waypoints.Value.Count)
			{
				return this.transform.position;
			}
			return this.m_Waypoints.Value[this.m_WaypointIndex].transform.position;
		}

		// Token: 0x06004976 RID: 18806 RVA: 0x001C9C18 File Offset: 0x001C7E18
		public virtual void oco()
		{
			base.OnStart();
			float num = -5909f;
			for (int i = 0; i < this.m_Waypoints.Value.Count; i++)
			{
				float num2;
				if ((num2 = Vector3.Magnitude(this.transform.position - this.m_Waypoints.Value[i].transform.position)) < num)
				{
					num = num2;
					this.m_WaypointIndex = i;
				}
			}
			this.m_WaypointReachedTime = -9249f;
			this.SetDestination(this.Target());
		}

		// Token: 0x06004977 RID: 18807 RVA: 0x001C9CA2 File Offset: 0x001C7EA2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_RandomPatrol = false;
			this.m_WaypointPauseDuration = 0f;
			this.m_Waypoints = null;
		}

		// Token: 0x06004978 RID: 18808 RVA: 0x001C9CD0 File Offset: 0x001C7ED0
		public virtual void ced()
		{
			base.OnStart();
			float num = -1699f;
			for (int i = 0; i < this.m_Waypoints.Value.Count; i++)
			{
				float num2;
				if ((num2 = Vector3.Magnitude(this.transform.position - this.m_Waypoints.Value[i].transform.position)) < num)
				{
					num = num2;
					this.m_WaypointIndex = i;
				}
			}
			this.m_WaypointReachedTime = 205f;
			this.SetDestination(this.Target());
		}

		// Token: 0x0600497A RID: 18810 RVA: 0x001C9D62 File Offset: 0x001C7F62
		public virtual void crl()
		{
			base.OnReset();
			this.m_RandomPatrol = false;
			this.m_WaypointPauseDuration = 6042f;
			this.m_Waypoints = null;
		}

		// Token: 0x0600497B RID: 18811 RVA: 0x001C9D8D File Offset: 0x001C7F8D
		public virtual void obc()
		{
			base.OnReset();
			this.m_RandomPatrol = false;
			this.m_WaypointPauseDuration = -859f;
			this.m_Waypoints = null;
		}

		// Token: 0x0600497C RID: 18812 RVA: 0x001C9DB8 File Offset: 0x001C7FB8
		private Vector3 bhh()
		{
			if (this.m_WaypointIndex >= this.m_Waypoints.Value.Count)
			{
				return this.transform.position;
			}
			return this.m_Waypoints.Value[this.m_WaypointIndex].transform.position;
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x000049F8 File Offset: 0x00002BF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnDrawGizmos()
		{
		}

		// Token: 0x0600497E RID: 18814 RVA: 0x001C9E0C File Offset: 0x001C800C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.m_Waypoints.Value.Count == 0)
			{
				return TaskStatus.Failure;
			}
			if (this.HasArrived())
			{
				if (this.m_WaypointReachedTime == -1f)
				{
					this.m_WaypointReachedTime = Time.time;
				}
				if (this.m_WaypointReachedTime + this.m_WaypointPauseDuration.Value <= Time.time)
				{
					if (this.m_RandomPatrol.Value)
					{
						if (this.m_Waypoints.Value.Count == 1)
						{
							this.m_WaypointIndex = 0;
						}
						else
						{
							int num;
							for (num = this.m_WaypointIndex; num == this.m_WaypointIndex; num = global::UnityEngine.Random.Range(0, this.m_Waypoints.Value.Count))
							{
							}
							this.m_WaypointIndex = num;
						}
					}
					else
					{
						this.m_WaypointIndex = (this.m_WaypointIndex + 1) % this.m_Waypoints.Value.Count;
					}
					this.SetDestination(this.Target());
					this.m_WaypointReachedTime = -1f;
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x0400170D RID: 5901
		[Tooltip("Should the agent patrol the waypoints randomly?")]
		[FormerlySerializedAs("randomPatrol")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_RandomPatrol;

		// Token: 0x0400170E RID: 5902
		[Tooltip("The length of time that the agent should pause when arriving at a waypoint")]
		[FormerlySerializedAs("waypointPauseDuration")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_WaypointPauseDuration;

		// Token: 0x0400170F RID: 5903
		[Tooltip("The waypoints to move to")]
		[FormerlySerializedAs("waypoints")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList m_Waypoints;

		// Token: 0x04001710 RID: 5904
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int m_WaypointIndex;

		// Token: 0x04001711 RID: 5905
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float m_WaypointReachedTime;
	}
}
