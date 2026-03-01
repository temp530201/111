using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A4 RID: 1188
	[TaskDescription("Flee from the target specified using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("e5f0ffa5bd82433428ba4d2dd58d57d8", "e1a2340aca5184f4ba0f3e3163864b8e")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Flee : NavMeshMovement
	{
		// Token: 0x060048FC RID: 18684 RVA: 0x001C7891 File Offset: 0x001C5A91
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			base.OnStart();
			this.m_HasMoved = false;
			this.SetDestination(this.Target());
		}

		// Token: 0x060048FD RID: 18685 RVA: 0x001C7891 File Offset: 0x001C5A91
		public virtual void cuo()
		{
			base.OnStart();
			this.m_HasMoved = false;
			this.SetDestination(this.Target());
		}

		// Token: 0x060048FE RID: 18686 RVA: 0x001C78AD File Offset: 0x001C5AAD
		public virtual void jmg()
		{
			base.OnReset();
			this.m_FleedDistance = -2303f;
			this.m_LookAheadDistance = -8845f;
			this.m_Target = null;
		}

		// Token: 0x060048FF RID: 18687 RVA: 0x001C78DC File Offset: 0x001C5ADC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_FleedDistance = 20f;
			this.m_LookAheadDistance = 5f;
			this.m_Target = null;
		}

		// Token: 0x06004900 RID: 18688 RVA: 0x001C790C File Offset: 0x001C5B0C
		public virtual TaskStatus cy()
		{
			if (Vector3.Magnitude(this.transform.position - this.m_Target.Value.transform.position) > this.m_FleedDistance.Value)
			{
				return TaskStatus.Success;
			}
			if (this.HasArrived())
			{
				if (!this.m_HasMoved)
				{
					return TaskStatus.Failure;
				}
				if (!this.SetDestination(this.Target()))
				{
					return TaskStatus.Failure;
				}
				this.m_HasMoved = false;
			}
			else
			{
				float sqrMagnitude = this.Velocity().sqrMagnitude;
				if (this.m_HasMoved && sqrMagnitude <= 1390f)
				{
					return TaskStatus.Failure;
				}
				this.m_HasMoved = sqrMagnitude > -7521f;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004901 RID: 18689 RVA: 0x001C79B0 File Offset: 0x001C5BB0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (Vector3.Magnitude(this.transform.position - this.m_Target.Value.transform.position) > this.m_FleedDistance.Value)
			{
				return TaskStatus.Success;
			}
			if (this.HasArrived())
			{
				if (!this.m_HasMoved)
				{
					return TaskStatus.Failure;
				}
				if (!this.SetDestination(this.Target()))
				{
					return TaskStatus.Failure;
				}
				this.m_HasMoved = false;
			}
			else
			{
				float sqrMagnitude = this.Velocity().sqrMagnitude;
				if (this.m_HasMoved && sqrMagnitude <= 0f)
				{
					return TaskStatus.Failure;
				}
				this.m_HasMoved = sqrMagnitude > 0f;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004902 RID: 18690 RVA: 0x001C7A51 File Offset: 0x001C5C51
		protected virtual bool glu(Vector3 destination)
		{
			return base.SamplePosition(ref destination) && base.SetDestination(destination);
		}

		// Token: 0x06004903 RID: 18691 RVA: 0x001C7891 File Offset: 0x001C5A91
		public virtual void jhn()
		{
			base.OnStart();
			this.m_HasMoved = false;
			this.SetDestination(this.Target());
		}

		// Token: 0x06004904 RID: 18692 RVA: 0x001C7A51 File Offset: 0x001C5C51
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected override bool SetDestination(Vector3 destination)
		{
			return base.SamplePosition(ref destination) && base.SetDestination(destination);
		}

		// Token: 0x06004905 RID: 18693 RVA: 0x001C7A51 File Offset: 0x001C5C51
		protected virtual bool tt(Vector3 destination)
		{
			return base.SamplePosition(ref destination) && base.SetDestination(destination);
		}

		// Token: 0x06004906 RID: 18694 RVA: 0x001C7A51 File Offset: 0x001C5C51
		protected virtual bool jsz(Vector3 destination)
		{
			return base.SamplePosition(ref destination) && base.SetDestination(destination);
		}

		// Token: 0x06004907 RID: 18695 RVA: 0x001C7A51 File Offset: 0x001C5C51
		protected virtual bool hcn(Vector3 destination)
		{
			return base.SamplePosition(ref destination) && base.SetDestination(destination);
		}

		// Token: 0x06004908 RID: 18696 RVA: 0x001C7A68 File Offset: 0x001C5C68
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 Target()
		{
			return this.transform.position + (this.transform.position - this.m_Target.Value.transform.position).normalized * this.m_LookAheadDistance.Value;
		}

		// Token: 0x06004909 RID: 18697 RVA: 0x001C7AC2 File Offset: 0x001C5CC2
		public virtual void ofz()
		{
			base.OnReset();
			this.m_FleedDistance = -4515f;
			this.m_LookAheadDistance = 3645f;
			this.m_Target = null;
		}

		// Token: 0x040016E7 RID: 5863
		[Tooltip("The agent has fleed when the magnitude is greater than this value")]
		[FormerlySerializedAs("fleedDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_FleedDistance = 20f;

		// Token: 0x040016E8 RID: 5864
		[Tooltip("The distance to look ahead when fleeing")]
		[FormerlySerializedAs("lookAheadDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_LookAheadDistance = 5f;

		// Token: 0x040016E9 RID: 5865
		[Tooltip("The GameObject that the agent is fleeing from")]
		[FormerlySerializedAs("target")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_Target;

		// Token: 0x040016EA RID: 5866
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool m_HasMoved;
	}
}
