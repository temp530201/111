using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004B0 RID: 1200
	[TaskDescription("Seek the target specified using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("3278c95539f686f47a519013713b31ac", "9f01c6fc9429bae4bacb3d426405ffe4")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Seek : NavMeshMovement
	{
		// Token: 0x060049A9 RID: 18857 RVA: 0x001CBBF1 File Offset: 0x001C9DF1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			base.OnStart();
			this.SetDestination(this.Target());
		}

		// Token: 0x060049AA RID: 18858 RVA: 0x001CBC06 File Offset: 0x001C9E06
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

		// Token: 0x060049AC RID: 18860 RVA: 0x001CBBF1 File Offset: 0x001C9DF1
		public virtual void kyc()
		{
			base.OnStart();
			this.SetDestination(this.Target());
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x001CBBF1 File Offset: 0x001C9DF1
		public virtual void lmq()
		{
			base.OnStart();
			this.SetDestination(this.Target());
		}

		// Token: 0x060049AE RID: 18862 RVA: 0x001CBC20 File Offset: 0x001C9E20
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 Target()
		{
			if (this.m_Target.Value != null)
			{
				return this.m_Target.Value.transform.position;
			}
			return this.m_TargetPosition.Value;
		}

		// Token: 0x060049AF RID: 18863 RVA: 0x001CBC06 File Offset: 0x001C9E06
		public virtual TaskStatus dkq()
		{
			if (this.HasArrived())
			{
				return TaskStatus.Success;
			}
			this.SetDestination(this.Target());
			return TaskStatus.Running;
		}

		// Token: 0x060049B0 RID: 18864 RVA: 0x001CBC20 File Offset: 0x001C9E20
		private Vector3 nuq()
		{
			if (this.m_Target.Value != null)
			{
				return this.m_Target.Value.transform.position;
			}
			return this.m_TargetPosition.Value;
		}

		// Token: 0x060049B1 RID: 18865 RVA: 0x001CBBF1 File Offset: 0x001C9DF1
		public virtual void hgi()
		{
			base.OnStart();
			this.SetDestination(this.Target());
		}

		// Token: 0x060049B2 RID: 18866 RVA: 0x001CBC06 File Offset: 0x001C9E06
		public virtual TaskStatus ctz()
		{
			if (this.HasArrived())
			{
				return TaskStatus.Success;
			}
			this.SetDestination(this.Target());
			return TaskStatus.Running;
		}

		// Token: 0x060049B3 RID: 18867 RVA: 0x001CBC06 File Offset: 0x001C9E06
		public virtual TaskStatus bxz()
		{
			if (this.HasArrived())
			{
				return TaskStatus.Success;
			}
			this.SetDestination(this.Target());
			return TaskStatus.Running;
		}

		// Token: 0x060049B4 RID: 18868 RVA: 0x001CBC06 File Offset: 0x001C9E06
		public virtual TaskStatus cqh()
		{
			if (this.HasArrived())
			{
				return TaskStatus.Success;
			}
			this.SetDestination(this.Target());
			return TaskStatus.Running;
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x001CBC56 File Offset: 0x001C9E56
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_Target = null;
			this.m_TargetPosition = Vector3.zero;
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x001CBBF1 File Offset: 0x001C9DF1
		public virtual void fbk()
		{
			base.OnStart();
			this.SetDestination(this.Target());
		}

		// Token: 0x0400173C RID: 5948
		[Tooltip("The GameObject that the agent is seeking")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;

		// Token: 0x0400173D RID: 5949
		[Tooltip("If target is null then use the target position")]
		[FormerlySerializedAs("targetPosition")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_TargetPosition;
	}
}
