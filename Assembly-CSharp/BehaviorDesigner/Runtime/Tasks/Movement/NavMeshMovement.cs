using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004AA RID: 1194
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public abstract class NavMeshMovement : Movement
	{
		// Token: 0x06004947 RID: 18759 RVA: 0x001C943B File Offset: 0x001C763B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.m_NavMeshAgent = base.GetComponent<NavMeshAgent>();
		}

		// Token: 0x06004948 RID: 18760 RVA: 0x001C9449 File Offset: 0x001C7649
		public virtual void lsf()
		{
			this.Stop();
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x001C9451 File Offset: 0x001C7651
		public virtual void jzr()
		{
			this.m_Speed = -4725f;
			this.m_AngularSpeed = 6085f;
			this.m_ArriveDistance = -3751f;
			this.m_StopOnTaskEnd = true;
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x001C9449 File Offset: 0x001C7649
		public virtual void mad()
		{
			this.Stop();
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x001C948F File Offset: 0x001C768F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override Vector3 Velocity()
		{
			return this.m_NavMeshAgent.velocity;
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x001C949C File Offset: 0x001C769C
		protected virtual bool otz(Vector3 destination)
		{
			this.m_NavMeshAgent.isStopped = false;
			return this.m_NavMeshAgent.SetDestination(destination);
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x001C949C File Offset: 0x001C769C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override bool SetDestination(Vector3 destination)
		{
			this.m_NavMeshAgent.isStopped = false;
			return this.m_NavMeshAgent.SetDestination(destination);
		}

		// Token: 0x0600494E RID: 18766 RVA: 0x001C94B6 File Offset: 0x001C76B6
		protected virtual bool dms()
		{
			return this.m_NavMeshAgent.hasPath && this.m_NavMeshAgent.remainingDistance > this.m_ArriveDistance.Value;
		}

		// Token: 0x0600494F RID: 18767 RVA: 0x001C943B File Offset: 0x001C763B
		public virtual void hqv()
		{
			this.m_NavMeshAgent = base.GetComponent<NavMeshAgent>();
		}

		// Token: 0x06004950 RID: 18768 RVA: 0x001C943B File Offset: 0x001C763B
		public virtual void fno()
		{
			this.m_NavMeshAgent = base.GetComponent<NavMeshAgent>();
		}

		// Token: 0x06004951 RID: 18769 RVA: 0x001C94DF File Offset: 0x001C76DF
		protected virtual void mpk()
		{
			this.UpdateRotation(this.m_StartUpdateRotation);
			if (this.m_NavMeshAgent.hasPath)
			{
				this.m_NavMeshAgent.isStopped = true;
			}
		}

		// Token: 0x06004952 RID: 18770 RVA: 0x001C94B6 File Offset: 0x001C76B6
		protected virtual bool fva()
		{
			return this.m_NavMeshAgent.hasPath && this.m_NavMeshAgent.remainingDistance > this.m_ArriveDistance.Value;
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x001C9506 File Offset: 0x001C7706
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_Speed = 10f;
			this.m_AngularSpeed = 120f;
			this.m_ArriveDistance = 1f;
			this.m_StopOnTaskEnd = true;
		}

		// Token: 0x06004954 RID: 18772 RVA: 0x001C9544 File Offset: 0x001C7744
		public virtual void hh()
		{
			this.m_NavMeshAgent.speed = this.m_Speed.Value;
			this.m_NavMeshAgent.angularSpeed = this.m_AngularSpeed.Value;
			this.m_NavMeshAgent.isStopped = false;
			this.m_StartUpdateRotation = this.m_NavMeshAgent.updateRotation;
			this.UpdateRotation(this.m_UpdateRotation.Value);
		}

		// Token: 0x06004955 RID: 18773 RVA: 0x001C949C File Offset: 0x001C769C
		protected virtual bool ijp(Vector3 destination)
		{
			this.m_NavMeshAgent.isStopped = false;
			return this.m_NavMeshAgent.SetDestination(destination);
		}

		// Token: 0x06004956 RID: 18774 RVA: 0x001C95AC File Offset: 0x001C77AC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected bool SamplePosition(ref Vector3 position)
		{
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(position, out navMeshHit, this.m_NavMeshAgent.height * 2f, -1))
			{
				position = navMeshHit.position;
				return true;
			}
			return false;
		}

		// Token: 0x06004957 RID: 18775 RVA: 0x001C9449 File Offset: 0x001C7649
		public virtual void ewl()
		{
			this.Stop();
		}

		// Token: 0x06004958 RID: 18776 RVA: 0x001C95EC File Offset: 0x001C77EC
		protected virtual bool lsc()
		{
			float num;
			if (this.m_NavMeshAgent.pathPending)
			{
				num = -9890f;
			}
			else
			{
				num = this.m_NavMeshAgent.remainingDistance;
			}
			return num <= this.m_ArriveDistance.Value;
		}

		// Token: 0x06004959 RID: 18777 RVA: 0x001C962C File Offset: 0x001C782C
		protected bool lfq(ref Vector3 position)
		{
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(position, out navMeshHit, this.m_NavMeshAgent.height * -6371f, -1))
			{
				position = navMeshHit.position;
				return true;
			}
			return false;
		}

		// Token: 0x0600495A RID: 18778 RVA: 0x001C943B File Offset: 0x001C763B
		public virtual void jsv()
		{
			this.m_NavMeshAgent = base.GetComponent<NavMeshAgent>();
		}

		// Token: 0x0600495B RID: 18779 RVA: 0x001C966C File Offset: 0x001C786C
		protected bool iwz(ref Vector3 position)
		{
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(position, out navMeshHit, this.m_NavMeshAgent.height * 8987f, -1))
			{
				position = navMeshHit.position;
				return true;
			}
			return false;
		}

		// Token: 0x0600495C RID: 18780 RVA: 0x001C96AC File Offset: 0x001C78AC
		protected virtual bool dwv()
		{
			float num;
			if (this.m_NavMeshAgent.pathPending)
			{
				num = -6125f;
			}
			else
			{
				num = this.m_NavMeshAgent.remainingDistance;
			}
			return num <= this.m_ArriveDistance.Value;
		}

		// Token: 0x0600495D RID: 18781 RVA: 0x001C949C File Offset: 0x001C769C
		protected virtual bool bop(Vector3 destination)
		{
			this.m_NavMeshAgent.isStopped = false;
			return this.m_NavMeshAgent.SetDestination(destination);
		}

		// Token: 0x0600495E RID: 18782 RVA: 0x001C94DF File Offset: 0x001C76DF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override void Stop()
		{
			this.UpdateRotation(this.m_StartUpdateRotation);
			if (this.m_NavMeshAgent.hasPath)
			{
				this.m_NavMeshAgent.isStopped = true;
			}
		}

		// Token: 0x0600495F RID: 18783 RVA: 0x001C94DF File Offset: 0x001C76DF
		protected virtual void oeu()
		{
			this.UpdateRotation(this.m_StartUpdateRotation);
			if (this.m_NavMeshAgent.hasPath)
			{
				this.m_NavMeshAgent.isStopped = true;
			}
		}

		// Token: 0x06004960 RID: 18784 RVA: 0x001C96EC File Offset: 0x001C78EC
		public virtual void get()
		{
			this.m_NavMeshAgent.speed = this.m_Speed.Value;
			this.m_NavMeshAgent.angularSpeed = this.m_AngularSpeed.Value;
			this.m_NavMeshAgent.isStopped = false;
			this.m_StartUpdateRotation = this.m_NavMeshAgent.updateRotation;
			this.UpdateRotation(this.m_UpdateRotation.Value);
		}

		// Token: 0x06004961 RID: 18785 RVA: 0x001C9449 File Offset: 0x001C7649
		public virtual void gqi()
		{
			this.Stop();
		}

		// Token: 0x06004962 RID: 18786 RVA: 0x001C949C File Offset: 0x001C769C
		protected virtual bool kiw(Vector3 destination)
		{
			this.m_NavMeshAgent.isStopped = false;
			return this.m_NavMeshAgent.SetDestination(destination);
		}

		// Token: 0x06004963 RID: 18787 RVA: 0x001C9449 File Offset: 0x001C7649
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnBehaviorComplete()
		{
			this.Stop();
		}

		// Token: 0x06004964 RID: 18788 RVA: 0x001C9754 File Offset: 0x001C7954
		protected virtual bool ofs()
		{
			float num;
			if (this.m_NavMeshAgent.pathPending)
			{
				num = -5414f;
			}
			else
			{
				num = this.m_NavMeshAgent.remainingDistance;
			}
			return num <= this.m_ArriveDistance.Value;
		}

		// Token: 0x06004965 RID: 18789 RVA: 0x001C9793 File Offset: 0x001C7993
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			if (this.m_StopOnTaskEnd.Value)
			{
				this.Stop();
				return;
			}
			this.UpdateRotation(this.m_StartUpdateRotation);
		}

		// Token: 0x06004966 RID: 18790 RVA: 0x001C94B6 File Offset: 0x001C76B6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override bool HasPath()
		{
			return this.m_NavMeshAgent.hasPath && this.m_NavMeshAgent.remainingDistance > this.m_ArriveDistance.Value;
		}

		// Token: 0x06004967 RID: 18791 RVA: 0x001C97B8 File Offset: 0x001C79B8
		public virtual void mhr()
		{
			this.m_NavMeshAgent.speed = this.m_Speed.Value;
			this.m_NavMeshAgent.angularSpeed = this.m_AngularSpeed.Value;
			this.m_NavMeshAgent.isStopped = false;
			this.m_StartUpdateRotation = this.m_NavMeshAgent.updateRotation;
			this.UpdateRotation(this.m_UpdateRotation.Value);
		}

		// Token: 0x06004968 RID: 18792 RVA: 0x001C9820 File Offset: 0x001C7A20
		public virtual void nlk()
		{
			this.m_NavMeshAgent.speed = this.m_Speed.Value;
			this.m_NavMeshAgent.angularSpeed = this.m_AngularSpeed.Value;
			this.m_NavMeshAgent.isStopped = false;
			this.m_StartUpdateRotation = this.m_NavMeshAgent.updateRotation;
			this.UpdateRotation(this.m_UpdateRotation.Value);
		}

		// Token: 0x06004969 RID: 18793 RVA: 0x001C9793 File Offset: 0x001C7993
		public virtual void dlr()
		{
			if (this.m_StopOnTaskEnd.Value)
			{
				this.Stop();
				return;
			}
			this.UpdateRotation(this.m_StartUpdateRotation);
		}

		// Token: 0x0600496A RID: 18794 RVA: 0x001C94B6 File Offset: 0x001C76B6
		protected virtual bool dkz()
		{
			return this.m_NavMeshAgent.hasPath && this.m_NavMeshAgent.remainingDistance > this.m_ArriveDistance.Value;
		}

		// Token: 0x0600496B RID: 18795 RVA: 0x001C9888 File Offset: 0x001C7A88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override bool HasArrived()
		{
			float num;
			if (this.m_NavMeshAgent.pathPending)
			{
				num = float.PositiveInfinity;
			}
			else
			{
				num = this.m_NavMeshAgent.remainingDistance;
			}
			return num <= this.m_ArriveDistance.Value;
		}

		// Token: 0x0600496C RID: 18796 RVA: 0x001C98C8 File Offset: 0x001C7AC8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.m_NavMeshAgent.speed = this.m_Speed.Value;
			this.m_NavMeshAgent.angularSpeed = this.m_AngularSpeed.Value;
			this.m_NavMeshAgent.isStopped = false;
			this.m_StartUpdateRotation = this.m_NavMeshAgent.updateRotation;
			this.UpdateRotation(this.m_UpdateRotation.Value);
		}

		// Token: 0x0600496D RID: 18797 RVA: 0x001C943B File Offset: 0x001C763B
		public virtual void cji()
		{
			this.m_NavMeshAgent = base.GetComponent<NavMeshAgent>();
		}

		// Token: 0x0600496E RID: 18798 RVA: 0x001C992F File Offset: 0x001C7B2F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override void UpdateRotation(bool update)
		{
			this.m_NavMeshAgent.updateRotation = update;
			this.m_NavMeshAgent.updateUpAxis = update;
		}

		// Token: 0x04001706 RID: 5894
		[Tooltip("The speed of the agent")]
		[FormerlySerializedAs("speed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_Speed = 10f;

		// Token: 0x04001707 RID: 5895
		[Tooltip("The angular speed of the agent")]
		[FormerlySerializedAs("angularSpeed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AngularSpeed = 120f;

		// Token: 0x04001708 RID: 5896
		[Tooltip("The agent has arrived when the destination is less than the specified amount. This distance should be greater than or equal to the NavMeshAgent StoppingDistance.")]
		[FormerlySerializedAs("arriveDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_ArriveDistance = 0.2f;

		// Token: 0x04001709 RID: 5897
		[Tooltip("Should the NavMeshAgent be stopped when the task ends?")]
		[FormerlySerializedAs("stopOnTaskEnd")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_StopOnTaskEnd = true;

		// Token: 0x0400170A RID: 5898
		[Tooltip("Should the NavMeshAgent rotation be updated when the task ends?")]
		[FormerlySerializedAs("updateRotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_UpdateRotation = true;

		// Token: 0x0400170B RID: 5899
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected NavMeshAgent m_NavMeshAgent;

		// Token: 0x0400170C RID: 5900
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool m_StartUpdateRotation;
	}
}
