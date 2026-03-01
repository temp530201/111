using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A6 RID: 1190
	[TaskDescription("Follows the specified target using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("815ba0528c01fe940bd4d5b51bf80773", "b17f9c5419e855948badb45ca05a4fcd")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Follow : NavMeshMovement
	{
		// Token: 0x06004914 RID: 18708 RVA: 0x001C82F0 File Offset: 0x001C64F0
		public virtual void lhy()
		{
			base.OnStart();
			if (this.m_Target.Value == null)
			{
				return;
			}
			this.lastTargetPosition = this.m_Target.Value.transform.position + Vector3.one * (this.m_MoveDistance.Value + 5879f);
			this.hasMoved = false;
		}

		// Token: 0x06004915 RID: 18709 RVA: 0x001C835C File Offset: 0x001C655C
		public virtual TaskStatus ldy()
		{
			if (this.m_Target.Value == null)
			{
				return TaskStatus.Failure;
			}
			Vector3 position = this.m_Target.Value.transform.position;
			if ((position - this.lastTargetPosition).magnitude >= this.m_MoveDistance.Value)
			{
				this.SetDestination(position);
				this.lastTargetPosition = position;
				this.hasMoved = true;
			}
			else if (this.hasMoved && (position - this.transform.position).magnitude < this.m_MoveDistance.Value)
			{
				this.Stop();
				this.hasMoved = false;
				this.lastTargetPosition = position;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x001C8410 File Offset: 0x001C6610
		public virtual TaskStatus fjd()
		{
			if (this.m_Target.Value == null)
			{
				return TaskStatus.Failure;
			}
			Vector3 position = this.m_Target.Value.transform.position;
			if ((position - this.lastTargetPosition).magnitude >= this.m_MoveDistance.Value)
			{
				this.SetDestination(position);
				this.lastTargetPosition = position;
				this.hasMoved = true;
			}
			else if (this.hasMoved && (position - this.transform.position).magnitude < this.m_MoveDistance.Value)
			{
				this.Stop();
				this.hasMoved = false;
				this.lastTargetPosition = position;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004917 RID: 18711 RVA: 0x001C84C4 File Offset: 0x001C66C4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_Target = null;
			this.m_MoveDistance = 2f;
		}

		// Token: 0x06004918 RID: 18712 RVA: 0x001C84E4 File Offset: 0x001C66E4
		public virtual void mov()
		{
			base.OnStart();
			if (this.m_Target.Value == null)
			{
				return;
			}
			this.lastTargetPosition = this.m_Target.Value.transform.position + Vector3.one * (this.m_MoveDistance.Value + 3102f);
			this.hasMoved = false;
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x001C854D File Offset: 0x001C674D
		public virtual void mk()
		{
			base.OnReset();
			this.m_Target = null;
			this.m_MoveDistance = -7616f;
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x001C8584 File Offset: 0x001C6784
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.m_Target.Value == null)
			{
				return TaskStatus.Failure;
			}
			Vector3 position = this.m_Target.Value.transform.position;
			if ((position - this.lastTargetPosition).magnitude >= this.m_MoveDistance.Value)
			{
				this.SetDestination(position);
				this.lastTargetPosition = position;
				this.hasMoved = true;
			}
			else if (this.hasMoved && (position - this.transform.position).magnitude < this.m_MoveDistance.Value)
			{
				this.Stop();
				this.hasMoved = false;
				this.lastTargetPosition = position;
			}
			return TaskStatus.Running;
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x001C8638 File Offset: 0x001C6838
		public virtual TaskStatus lrb()
		{
			if (this.m_Target.Value == null)
			{
				return TaskStatus.Failure;
			}
			Vector3 position = this.m_Target.Value.transform.position;
			if ((position - this.lastTargetPosition).magnitude >= this.m_MoveDistance.Value)
			{
				this.SetDestination(position);
				this.lastTargetPosition = position;
				this.hasMoved = true;
			}
			else if (this.hasMoved && (position - this.transform.position).magnitude < this.m_MoveDistance.Value)
			{
				this.Stop();
				this.hasMoved = false;
				this.lastTargetPosition = position;
			}
			return TaskStatus.Running;
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x001C86EC File Offset: 0x001C68EC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			base.OnStart();
			if (this.m_Target.Value == null)
			{
				return;
			}
			this.lastTargetPosition = this.m_Target.Value.transform.position + Vector3.one * (this.m_MoveDistance.Value + 1f);
			this.hasMoved = false;
		}

		// Token: 0x040016F0 RID: 5872
		[Tooltip("The GameObject that the agent is following")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;

		// Token: 0x040016F1 RID: 5873
		[Tooltip("Start moving towards the target if the target is further than the specified distance")]
		[FormerlySerializedAs("moveDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MoveDistance = 2f;

		// Token: 0x040016F2 RID: 5874
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 lastTargetPosition;

		// Token: 0x040016F3 RID: 5875
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool hasMoved;
	}
}
