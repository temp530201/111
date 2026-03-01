using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A2 RID: 1186
	[TaskDescription("Find a place to hide and move to it using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("c91b8fe3d68a9114dafd557a82d821d8", "67e27331b399ae14f9eb7a6debc1802d")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Cover : NavMeshMovement
	{
		// Token: 0x060048E6 RID: 18662 RVA: 0x001C6B58 File Offset: 0x001C4D58
		public virtual void mqe()
		{
			base.OnStart();
			this.m_MaxCoverDistance = -3305f;
			this.m_MaxRaycasts = -25;
			this.m_RayStep = -7890f;
			this.m_CoverOffset = -9839f;
			this.m_LookAtCoverPoint = false;
			this.m_RotationEpsilon = 8221f;
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x001C6C30 File Offset: 0x001C4E30
		public virtual TaskStatus ezh()
		{
			if (!this.m_FoundCover)
			{
				return TaskStatus.Failure;
			}
			if (this.HasArrived())
			{
				Quaternion quaternion = Quaternion.LookRotation(this.m_CoverPoint - this.transform.position);
				if (!this.m_LookAtCoverPoint.Value || Quaternion.Angle(this.transform.rotation, quaternion) < this.m_RotationEpsilon.Value)
				{
					return TaskStatus.Success;
				}
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x001C6CC0 File Offset: 0x001C4EC0
		public virtual TaskStatus mtr()
		{
			if (!this.m_FoundCover)
			{
				return TaskStatus.Failure;
			}
			if (this.HasArrived())
			{
				Quaternion quaternion = Quaternion.LookRotation(this.m_CoverPoint - this.transform.position);
				if (!this.m_LookAtCoverPoint.Value || Quaternion.Angle(this.transform.rotation, quaternion) < this.m_RotationEpsilon.Value)
				{
					return TaskStatus.Success;
				}
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x001C6D50 File Offset: 0x001C4F50
		public virtual TaskStatus joe()
		{
			if (!this.m_FoundCover)
			{
				return TaskStatus.Failure;
			}
			if (this.HasArrived())
			{
				Quaternion quaternion = Quaternion.LookRotation(this.m_CoverPoint - this.transform.position);
				if (!this.m_LookAtCoverPoint.Value || Quaternion.Angle(this.transform.rotation, quaternion) < this.m_RotationEpsilon.Value)
				{
					return TaskStatus.Success;
				}
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x001C6DE0 File Offset: 0x001C4FE0
		public virtual void cni()
		{
			base.OnStart();
			this.m_MaxCoverDistance = 7349f;
			this.m_MaxRaycasts = 67;
			this.m_RayStep = -7062f;
			this.m_CoverOffset = 7539f;
			this.m_LookAtCoverPoint = false;
			this.m_RotationEpsilon = -9188f;
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x001C6E4C File Offset: 0x001C504C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			int i = 0;
			Vector3 vector = this.transform.forward;
			float num = 0f;
			this.m_FoundCover = false;
			while (i < this.m_MaxRaycasts.Value)
			{
				RaycastHit raycastHit;
				if (Physics.Raycast(new Ray(this.transform.position, vector), out raycastHit, this.m_MaxCoverDistance.Value, this.m_AvailableLayerCovers.value) && raycastHit.collider.Raycast(new Ray(raycastHit.point - raycastHit.normal * this.m_MaxCoverDistance.Value, raycastHit.normal), out raycastHit, float.PositiveInfinity))
				{
					this.m_CoverPoint = raycastHit.point;
					this.m_CoverTarget = raycastHit.point + raycastHit.normal * this.m_CoverOffset.Value;
					this.m_FoundCover = true;
					break;
				}
				num += this.m_RayStep.Value;
				vector = Quaternion.Euler(0f, this.transform.eulerAngles.y + num, 0f) * Vector3.forward;
				i++;
			}
			if (this.m_FoundCover)
			{
				this.SetDestination(this.m_CoverTarget);
			}
			base.OnStart();
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x001C6F9C File Offset: 0x001C519C
		public virtual TaskStatus bfj()
		{
			if (!this.m_FoundCover)
			{
				return TaskStatus.Failure;
			}
			if (this.HasArrived())
			{
				Quaternion quaternion = Quaternion.LookRotation(this.m_CoverPoint - this.transform.position);
				if (!this.m_LookAtCoverPoint.Value || Quaternion.Angle(this.transform.rotation, quaternion) < this.m_RotationEpsilon.Value)
				{
					return TaskStatus.Success;
				}
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x001C702C File Offset: 0x001C522C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnStart();
			this.m_MaxCoverDistance = 1000f;
			this.m_MaxRaycasts = 100;
			this.m_RayStep = 1f;
			this.m_CoverOffset = 2f;
			this.m_LookAtCoverPoint = false;
			this.m_RotationEpsilon = 0.5f;
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x001C7098 File Offset: 0x001C5298
		public virtual void dcm()
		{
			base.OnStart();
			this.m_MaxCoverDistance = 3556f;
			this.m_MaxRaycasts = 64;
			this.m_RayStep = 9178f;
			this.m_CoverOffset = 2712f;
			this.m_LookAtCoverPoint = false;
			this.m_RotationEpsilon = 6420f;
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x001C7104 File Offset: 0x001C5304
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.m_FoundCover)
			{
				return TaskStatus.Failure;
			}
			if (this.HasArrived())
			{
				Quaternion quaternion = Quaternion.LookRotation(this.m_CoverPoint - this.transform.position);
				if (!this.m_LookAtCoverPoint.Value || Quaternion.Angle(this.transform.rotation, quaternion) < this.m_RotationEpsilon.Value)
				{
					return TaskStatus.Success;
				}
				this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.m_MaxLookAtRotationDelta.Value);
			}
			return TaskStatus.Running;
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x001C7194 File Offset: 0x001C5394
		public virtual void jfe()
		{
			base.OnStart();
			this.m_MaxCoverDistance = 7289f;
			this.m_MaxRaycasts = -54;
			this.m_RayStep = 4879f;
			this.m_CoverOffset = 1678f;
			this.m_LookAtCoverPoint = false;
			this.m_RotationEpsilon = -320f;
		}

		// Token: 0x040016D5 RID: 5845
		[Tooltip("The distance to search for cover")]
		[FormerlySerializedAs("maxCoverDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxCoverDistance = 1000f;

		// Token: 0x040016D6 RID: 5846
		[Tooltip("The layermask of the available cover positions")]
		[FormerlySerializedAs("availableLayerCovers")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask m_AvailableLayerCovers;

		// Token: 0x040016D7 RID: 5847
		[Tooltip("The maximum number of raycasts that should be fired before the agent gives up looking for an agent to find cover behind")]
		[FormerlySerializedAs("maxRaycasts")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt m_MaxRaycasts = 100;

		// Token: 0x040016D8 RID: 5848
		[Tooltip("How large the step should be between raycasts")]
		[FormerlySerializedAs("rayStep")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_RayStep = 1f;

		// Token: 0x040016D9 RID: 5849
		[Tooltip("Once a cover point has been found, multiply this offset by the normal to prevent the agent from hugging the wall")]
		[FormerlySerializedAs("coverOffset")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_CoverOffset = 2f;

		// Token: 0x040016DA RID: 5850
		[Tooltip("Should the agent look at the cover point after it has arrived?")]
		[FormerlySerializedAs("lookAtCoverPoint")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_LookAtCoverPoint = false;

		// Token: 0x040016DB RID: 5851
		[Tooltip("The agent is done rotating to the cover point when the square magnitude is less than this value")]
		[FormerlySerializedAs("rotationEpsilon")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_RotationEpsilon = 0.5f;

		// Token: 0x040016DC RID: 5852
		[Tooltip("Max rotation delta if lookAtCoverPoint")]
		[FormerlySerializedAs("maxLookAtRotationDelta")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxLookAtRotationDelta;

		// Token: 0x040016DD RID: 5853
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 m_CoverPoint;

		// Token: 0x040016DE RID: 5854
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Vector3 m_CoverTarget;

		// Token: 0x040016DF RID: 5855
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool m_FoundCover;
	}
}
