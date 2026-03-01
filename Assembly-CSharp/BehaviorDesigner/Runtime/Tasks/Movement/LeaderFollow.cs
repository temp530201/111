using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A7 RID: 1191
	[TaskDescription("Follow the leader using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("9ef93ef9a60e48449a642b1b3b2b577d", "ceded4836fa9bc24f964ec6fadccdc40")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class LeaderFollow : NavMeshGroupMovement
	{
		// Token: 0x0600491E RID: 18718 RVA: 0x001C8755 File Offset: 0x001C6955
		public bool hdi(int agentIndex)
		{
			return Vector3.Dot(this.m_LeaderTransform.forward, this.m_Transforms[agentIndex].forward) < -5528f;
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x001C877C File Offset: 0x001C697C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 LeaderBehindPosition()
		{
			return this.m_LeaderTransform.position + (-this.m_LeaderAgent.velocity).normalized * this.m_LeaderBehindDistance.Value;
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x001C87C4 File Offset: 0x001C69C4
		private Vector3 ddf()
		{
			return this.m_LeaderTransform.position + (-this.m_LeaderAgent.velocity).normalized * this.m_LeaderBehindDistance.Value;
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x001C880C File Offset: 0x001C6A0C
		public virtual TaskStatus juq()
		{
			Vector3 vector = this.LeaderBehindPosition();
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (this.LeaderLookingAtAgent(i) && Vector3.Magnitude(this.m_LeaderTransform.position - this.m_Transforms[i].position) < this.m_AheadDistance.Value)
				{
					this.SetDestination(i, this.m_Transforms[i].position + (this.m_Transforms[i].position - this.m_LeaderTransform.position).normalized * this.m_AheadDistance.Value);
				}
				else
				{
					this.SetDestination(i, vector + this.DetermineSeparation(i));
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004922 RID: 18722 RVA: 0x001C88DB File Offset: 0x001C6ADB
		public bool fng(int agentIndex)
		{
			return Vector3.Dot(this.m_LeaderTransform.forward, this.m_Transforms[agentIndex].forward) < 1782f;
		}

		// Token: 0x06004923 RID: 18723 RVA: 0x001C8904 File Offset: 0x001C6B04
		private Vector3 knf()
		{
			return this.m_LeaderTransform.position + (-this.m_LeaderAgent.velocity).normalized * this.m_LeaderBehindDistance.Value;
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x001C894C File Offset: 0x001C6B4C
		private Vector3 byu(int agentIndex)
		{
			Vector3 vector = Vector3.zero;
			int num = 0;
			Transform transform = this.m_Transforms[agentIndex];
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (agentIndex != i && Vector3.SqrMagnitude(this.m_Transforms[i].position - transform.position) < this.m_NeighborDistance.Value)
				{
					vector += this.m_Transforms[i].position - transform.position;
					num++;
				}
			}
			if (num == 0)
			{
				return Vector3.zero;
			}
			return (vector / (float)num * -7623f).normalized * this.m_SeparationDistance.Value;
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x001C8A57 File Offset: 0x001C6C57
		public bool bjz(int agentIndex)
		{
			return Vector3.Dot(this.m_LeaderTransform.forward, this.m_Transforms[agentIndex].forward) < -5412f;
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x001C8A7D File Offset: 0x001C6C7D
		public bool kev(int agentIndex)
		{
			return Vector3.Dot(this.m_LeaderTransform.forward, this.m_Transforms[agentIndex].forward) < 1166f;
		}

		// Token: 0x06004928 RID: 18728 RVA: 0x001C8AA3 File Offset: 0x001C6CA3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool LeaderLookingAtAgent(int agentIndex)
		{
			return Vector3.Dot(this.m_LeaderTransform.forward, this.m_Transforms[agentIndex].forward) < -0.5f;
		}

		// Token: 0x06004929 RID: 18729 RVA: 0x001C8ACC File Offset: 0x001C6CCC
		private Vector3 dsu()
		{
			return this.m_LeaderTransform.position + (-this.m_LeaderAgent.velocity).normalized * this.m_LeaderBehindDistance.Value;
		}

		// Token: 0x0600492A RID: 18730 RVA: 0x001C8B14 File Offset: 0x001C6D14
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 DetermineSeparation(int agentIndex)
		{
			Vector3 vector = Vector3.zero;
			int num = 0;
			Transform transform = this.m_Transforms[agentIndex];
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (agentIndex != i && Vector3.SqrMagnitude(this.m_Transforms[i].position - transform.position) < this.m_NeighborDistance.Value)
				{
					vector += this.m_Transforms[i].position - transform.position;
					num++;
				}
			}
			if (num == 0)
			{
				return Vector3.zero;
			}
			return (vector / (float)num * -1f).normalized * this.m_SeparationDistance.Value;
		}

		// Token: 0x0600492B RID: 18731 RVA: 0x001C8BCC File Offset: 0x001C6DCC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Vector3 vector = this.LeaderBehindPosition();
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (this.LeaderLookingAtAgent(i) && Vector3.Magnitude(this.m_LeaderTransform.position - this.m_Transforms[i].position) < this.m_AheadDistance.Value)
				{
					this.SetDestination(i, this.m_Transforms[i].position + (this.m_Transforms[i].position - this.m_LeaderTransform.position).normalized * this.m_AheadDistance.Value);
				}
				else
				{
					this.SetDestination(i, vector + this.DetermineSeparation(i));
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x0600492C RID: 18732 RVA: 0x001C8C9C File Offset: 0x001C6E9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_NeighborDistance = 10f;
			this.m_LeaderBehindDistance = 2f;
			this.m_SeparationDistance = 2f;
			this.m_AheadDistance = 2f;
			this.m_Leader = null;
		}

		// Token: 0x0600492D RID: 18733 RVA: 0x001C8CF8 File Offset: 0x001C6EF8
		private Vector3 dxc()
		{
			return this.m_LeaderTransform.position + (-this.m_LeaderAgent.velocity).normalized * this.m_LeaderBehindDistance.Value;
		}

		// Token: 0x0600492E RID: 18734 RVA: 0x001C8D3D File Offset: 0x001C6F3D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.m_LeaderTransform = this.m_Leader.Value.transform;
			this.m_LeaderAgent = this.m_Leader.Value.GetComponent<NavMeshAgent>();
			base.OnStart();
		}

		// Token: 0x040016F4 RID: 5876
		[Tooltip("Agents less than this distance apart are neighbors")]
		[FormerlySerializedAs("neighborDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_NeighborDistance = 10f;

		// Token: 0x040016F5 RID: 5877
		[Tooltip("How far behind the leader the agents should follow the leader")]
		[FormerlySerializedAs("leaderBehindDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_LeaderBehindDistance = 2f;

		// Token: 0x040016F6 RID: 5878
		[Tooltip("The distance that the agents should be separated")]
		[FormerlySerializedAs("separationDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_SeparationDistance = 2f;

		// Token: 0x040016F7 RID: 5879
		[Tooltip("The agent is getting too close to the front of the leader if they are within the aheadDistance")]
		[FormerlySerializedAs("aheadDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AheadDistance = 2f;

		// Token: 0x040016F8 RID: 5880
		[Tooltip("The leader to follow")]
		[FormerlySerializedAs("leader")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Leader;

		// Token: 0x040016F9 RID: 5881
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected Transform m_LeaderTransform;

		// Token: 0x040016FA RID: 5882
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected NavMeshAgent m_LeaderAgent;
	}
}
