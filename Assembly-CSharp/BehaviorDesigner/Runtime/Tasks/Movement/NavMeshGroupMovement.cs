using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A9 RID: 1193
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public abstract class NavMeshGroupMovement : GroupMovement
	{
		// Token: 0x06004938 RID: 18744 RVA: 0x001C9084 File Offset: 0x001C7284
		protected virtual bool mwd(int index, Vector3 target)
		{
			return this.m_NavMeshAgents[index].destination == target || this.m_NavMeshAgents[index].SetDestination(target);
		}

		// Token: 0x0600493A RID: 18746 RVA: 0x001C90D4 File Offset: 0x001C72D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.m_NavMeshAgents = new NavMeshAgent[this.m_Agents.Length];
			this.m_Transforms = new Transform[this.m_Agents.Length];
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				this.m_Transforms[i] = this.m_Agents[i].Value.transform;
				this.m_NavMeshAgents[i] = this.m_Agents[i].Value.GetComponent<NavMeshAgent>();
				this.m_NavMeshAgents[i].speed = this.m_Speed.Value;
				this.m_NavMeshAgents[i].angularSpeed = this.m_AngularSpeed.Value;
				this.m_NavMeshAgents[i].isStopped = false;
			}
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x001C9190 File Offset: 0x001C7390
		public virtual void bxc()
		{
			for (int i = 0; i < this.m_NavMeshAgents.Length; i++)
			{
				if (this.m_NavMeshAgents[i] != null)
				{
					this.m_NavMeshAgents[i].isStopped = true;
				}
			}
		}

		// Token: 0x0600493C RID: 18748 RVA: 0x001C91CE File Offset: 0x001C73CE
		public virtual void fgh()
		{
			this.m_Agents = null;
		}

		// Token: 0x0600493D RID: 18749 RVA: 0x001C91D7 File Offset: 0x001C73D7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override Vector3 Velocity(int index)
		{
			return this.m_NavMeshAgents[index].velocity;
		}

		// Token: 0x0600493E RID: 18750 RVA: 0x001C91E8 File Offset: 0x001C73E8
		public virtual void irt()
		{
			this.m_NavMeshAgents = new NavMeshAgent[this.m_Agents.Length];
			this.m_Transforms = new Transform[this.m_Agents.Length];
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				this.m_Transforms[i] = this.m_Agents[i].Value.transform;
				this.m_NavMeshAgents[i] = this.m_Agents[i].Value.GetComponent<NavMeshAgent>();
				this.m_NavMeshAgents[i].speed = this.m_Speed.Value;
				this.m_NavMeshAgents[i].angularSpeed = this.m_AngularSpeed.Value;
				this.m_NavMeshAgents[i].isStopped = false;
			}
		}

		// Token: 0x0600493F RID: 18751 RVA: 0x001C92A4 File Offset: 0x001C74A4
		public virtual void oon()
		{
			for (int i = 0; i < this.m_NavMeshAgents.Length; i++)
			{
				if (this.m_NavMeshAgents[i] != null)
				{
					this.m_NavMeshAgents[i].isStopped = true;
				}
			}
		}

		// Token: 0x06004940 RID: 18752 RVA: 0x001C91D7 File Offset: 0x001C73D7
		protected virtual Vector3 kbk(int index)
		{
			return this.m_NavMeshAgents[index].velocity;
		}

		// Token: 0x06004941 RID: 18753 RVA: 0x001C92E4 File Offset: 0x001C74E4
		public virtual void ghl()
		{
			this.m_NavMeshAgents = new NavMeshAgent[this.m_Agents.Length];
			this.m_Transforms = new Transform[this.m_Agents.Length];
			for (int i = 0; i < this.m_Agents.Length; i++)
			{
				this.m_Transforms[i] = this.m_Agents[i].Value.transform;
				this.m_NavMeshAgents[i] = this.m_Agents[i].Value.GetComponent<NavMeshAgent>();
				this.m_NavMeshAgents[i].speed = this.m_Speed.Value;
				this.m_NavMeshAgents[i].angularSpeed = this.m_AngularSpeed.Value;
				this.m_NavMeshAgents[i].isStopped = false;
			}
		}

		// Token: 0x06004942 RID: 18754 RVA: 0x001C93A0 File Offset: 0x001C75A0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			for (int i = 0; i < this.m_NavMeshAgents.Length; i++)
			{
				if (this.m_NavMeshAgents[i] != null)
				{
					this.m_NavMeshAgents[i].isStopped = true;
				}
			}
		}

		// Token: 0x06004943 RID: 18755 RVA: 0x001C9084 File Offset: 0x001C7284
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override bool SetDestination(int index, Vector3 target)
		{
			return this.m_NavMeshAgents[index].destination == target || this.m_NavMeshAgents[index].SetDestination(target);
		}

		// Token: 0x06004944 RID: 18756 RVA: 0x001C91CE File Offset: 0x001C73CE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_Agents = null;
		}

		// Token: 0x06004945 RID: 18757 RVA: 0x001C91CE File Offset: 0x001C73CE
		public virtual void nsn()
		{
			this.m_Agents = null;
		}

		// Token: 0x04001701 RID: 5889
		[Tooltip("All of the agents")]
		[FormerlySerializedAs("agents")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject[] m_Agents;

		// Token: 0x04001702 RID: 5890
		[Tooltip("The speed of the agents")]
		[FormerlySerializedAs("speed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_Speed = 10f;

		// Token: 0x04001703 RID: 5891
		[Tooltip("The angular speed of the agents")]
		[FormerlySerializedAs("angularSpeed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AngularSpeed = 120f;

		// Token: 0x04001704 RID: 5892
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent[] m_NavMeshAgents;

		// Token: 0x04001705 RID: 5893
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected Transform[] m_Transforms;
	}
}
