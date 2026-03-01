using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004AD RID: 1197
	[TaskDescription("Queue in a line using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("c671469908c78284c909ff1905020250", "454cd90f13f2a9a4f93ade9379f9b3c9")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Queue : NavMeshGroupMovement
	{
		// Token: 0x0600498C RID: 18828 RVA: 0x001CA360 File Offset: 0x001C8560
		public virtual void nrn()
		{
			base.OnReset();
			this.m_NeighborDistance = -2367f;
			this.m_SeparationDistance = 8168f;
			this.m_MaxQueueAheadDistance = -9420f;
			this.m_MaxQueueRadius = -1327f;
			this.m_SlowDownSpeed = 9998f;
		}

		// Token: 0x0600498E RID: 18830 RVA: 0x001CA428 File Offset: 0x001C8628
		public virtual TaskStatus ftn()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (this.AgentAhead(i))
				{
					this.SetDestination(i, this.m_Transforms[i].position + this.m_Transforms[i].forward * this.m_SlowDownSpeed.Value + this.DetermineSeparation(i));
				}
				else
				{
					this.SetDestination(i, this.m_Target.Value.transform.position);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x0600498F RID: 18831 RVA: 0x001CA4B4 File Offset: 0x001C86B4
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

		// Token: 0x06004990 RID: 18832 RVA: 0x001CA56C File Offset: 0x001C876C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_NeighborDistance = 10f;
			this.m_SeparationDistance = 2f;
			this.m_MaxQueueAheadDistance = 2f;
			this.m_MaxQueueRadius = 20f;
			this.m_SlowDownSpeed = 0.15f;
		}

		// Token: 0x06004991 RID: 18833 RVA: 0x001CA5D0 File Offset: 0x001C87D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool AgentAhead(int index)
		{
			Vector3 vector = this.Velocity(index) * this.m_MaxQueueAheadDistance.Value;
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (index != i && Vector3.SqrMagnitude(vector - this.m_Transforms[i].position) < this.m_MaxQueueRadius.Value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004992 RID: 18834 RVA: 0x001CA634 File Offset: 0x001C8834
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (this.AgentAhead(i))
				{
					this.SetDestination(i, this.m_Transforms[i].position + this.m_Transforms[i].forward * this.m_SlowDownSpeed.Value + this.DetermineSeparation(i));
				}
				else
				{
					this.SetDestination(i, this.m_Target.Value.transform.position);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004993 RID: 18835 RVA: 0x001CA6C0 File Offset: 0x001C88C0
		private bool llj(int index)
		{
			Vector3 vector = this.Velocity(index) * this.m_MaxQueueAheadDistance.Value;
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (index != i && Vector3.SqrMagnitude(vector - this.m_Transforms[i].position) < this.m_MaxQueueRadius.Value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x001CA724 File Offset: 0x001C8924
		public virtual TaskStatus jtc()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (this.AgentAhead(i))
				{
					this.SetDestination(i, this.m_Transforms[i].position + this.m_Transforms[i].forward * this.m_SlowDownSpeed.Value + this.DetermineSeparation(i));
				}
				else
				{
					this.SetDestination(i, this.m_Target.Value.transform.position);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004995 RID: 18837 RVA: 0x001CA7B0 File Offset: 0x001C89B0
		private bool lbo(int index)
		{
			Vector3 vector = this.Velocity(index) * this.m_MaxQueueAheadDistance.Value;
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (index != i && Vector3.SqrMagnitude(vector - this.m_Transforms[i].position) < this.m_MaxQueueRadius.Value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x001CA814 File Offset: 0x001C8A14
		public virtual TaskStatus mxz()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (this.AgentAhead(i))
				{
					this.SetDestination(i, this.m_Transforms[i].position + this.m_Transforms[i].forward * this.m_SlowDownSpeed.Value + this.DetermineSeparation(i));
				}
				else
				{
					this.SetDestination(i, this.m_Target.Value.transform.position);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x001CA8A0 File Offset: 0x001C8AA0
		public virtual TaskStatus kip()
		{
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				if (this.AgentAhead(i))
				{
					this.SetDestination(i, this.m_Transforms[i].position + this.m_Transforms[i].forward * this.m_SlowDownSpeed.Value + this.DetermineSeparation(i));
				}
				else
				{
					this.SetDestination(i, this.m_Target.Value.transform.position);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x04001716 RID: 5910
		[Tooltip("Agents less than this distance apart are neighbors")]
		[FormerlySerializedAs("neighborDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_NeighborDistance = 10f;

		// Token: 0x04001717 RID: 5911
		[Tooltip("The distance that the agents should be separated")]
		[FormerlySerializedAs("separationDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_SeparationDistance = 2f;

		// Token: 0x04001718 RID: 5912
		[Tooltip("The distance the the agent should look ahead to see if another agent is in the way")]
		[FormerlySerializedAs("maxQueueAheadDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxQueueAheadDistance = 2f;

		// Token: 0x04001719 RID: 5913
		[Tooltip("The radius that the agent should check to see if another agent is in the way")]
		[FormerlySerializedAs("maxQueueRadius")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxQueueRadius = 20f;

		// Token: 0x0400171A RID: 5914
		[Tooltip("The multiplier to slow down if an agent is in front of the current agent")]
		[FormerlySerializedAs("slowDownSpeed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_SlowDownSpeed = 0.15f;

		// Token: 0x0400171B RID: 5915
		[Tooltip("The target to seek towards")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;
	}
}
