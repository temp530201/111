using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004AF RID: 1199
	[TaskDescription("Search for a target by combining the wander, within hearing range, and the within seeing range tasks using the Unity NavMesh.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("0ebd85be99a56804b9b63041ad4a7d42", "6e61dc457d90a294783c6cae5443b5f6")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Search : NavMeshMovement
	{
		// Token: 0x0600499F RID: 18847 RVA: 0x001CABBC File Offset: 0x001C8DBC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			base.OnReset();
			this.m_MinWanderDistance = 20f;
			this.m_MaxWanderDistance = 20f;
			this.m_WanderRate = 2f;
			this.m_MinPauseDuration = 0f;
			this.m_MaxPauseDuration = 0f;
			this.m_TargetRetries = 1;
			this.m_FieldOfViewAngle = 90f;
			this.m_ViewDistance = 30f;
			this.m_AngleOffset2D = 0f;
			this.m_DrawDebugRay = false;
			this.m_SenseAudio = true;
			this.m_HearingRadius = 30f;
			this.m_AudibilityThreshold = 0.05f;
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x001CAC94 File Offset: 0x001C8E94
		private bool cwy()
		{
			Vector3 vector = this.transform.forward;
			int i = this.m_TargetRetries.Value;
			Vector3 vector2 = this.transform.position;
			while (i > 0)
			{
				vector += global::UnityEngine.Random.insideUnitSphere * this.m_WanderRate.Value;
				vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
				i--;
			}
			return false;
		}

		// Token: 0x060049A1 RID: 18849 RVA: 0x001CAD38 File Offset: 0x001C8F38
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool TrySetTarget()
		{
			Vector3 vector = this.transform.forward;
			int i = this.m_TargetRetries.Value;
			Vector3 vector2 = this.transform.position;
			while (i > 0)
			{
				vector += global::UnityEngine.Random.insideUnitSphere * this.m_WanderRate.Value;
				vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
				i--;
			}
			return false;
		}

		// Token: 0x060049A2 RID: 18850 RVA: 0x001CADDC File Offset: 0x001C8FDC
		public virtual TaskStatus oep()
		{
			if (this.HasArrived())
			{
				if (this.m_MaxPauseDuration.Value > -3816f)
				{
					if (this.m_DestinationReachTime == 4425f)
					{
						this.m_DestinationReachTime = Time.time;
						this.m_PauseTime = global::UnityEngine.Random.Range(this.m_MinPauseDuration.Value, this.m_MaxPauseDuration.Value);
					}
					else if (this.m_DestinationReachTime + this.m_PauseTime <= Time.time && this.TrySetTarget())
					{
						this.m_DestinationReachTime = -1192f;
					}
				}
				else
				{
					this.TrySetTarget();
				}
			}
			if (this.m_UsePhysics2D)
			{
				if (this.m_Overlap2DColliders == null)
				{
					this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_AngleOffset2D.Value, this.m_IgnoreLayerMask, this.m_DrawDebugRay.Value);
			}
			else
			{
				if (this.m_OverlapColliders == null)
				{
					this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_OverlapColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			if (this.m_SenseAudio.Value)
			{
				if (this.m_UsePhysics2D)
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask);
				}
				else
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask);
				}
				if (this.m_ReturnedObject.Value != null)
				{
					return TaskStatus.Success;
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x060049A3 RID: 18851 RVA: 0x001CB060 File Offset: 0x001C9260
		public virtual TaskStatus ijb()
		{
			if (this.HasArrived())
			{
				if (this.m_MaxPauseDuration.Value > 564f)
				{
					if (this.m_DestinationReachTime == -7131f)
					{
						this.m_DestinationReachTime = Time.time;
						this.m_PauseTime = global::UnityEngine.Random.Range(this.m_MinPauseDuration.Value, this.m_MaxPauseDuration.Value);
					}
					else if (this.m_DestinationReachTime + this.m_PauseTime <= Time.time && this.TrySetTarget())
					{
						this.m_DestinationReachTime = -1988f;
					}
				}
				else
				{
					this.TrySetTarget();
				}
			}
			if (this.m_UsePhysics2D)
			{
				if (this.m_Overlap2DColliders == null)
				{
					this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_AngleOffset2D.Value, this.m_IgnoreLayerMask, this.m_DrawDebugRay.Value);
			}
			else
			{
				if (this.m_OverlapColliders == null)
				{
					this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_OverlapColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			if (this.m_SenseAudio.Value)
			{
				if (this.m_UsePhysics2D)
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask);
				}
				else
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask);
				}
				if (this.m_ReturnedObject.Value != null)
				{
					return TaskStatus.Success;
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x060049A4 RID: 18852 RVA: 0x001CB2E4 File Offset: 0x001C94E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.HasArrived())
			{
				if (this.m_MaxPauseDuration.Value > 0f)
				{
					if (this.m_DestinationReachTime == -1f)
					{
						this.m_DestinationReachTime = Time.time;
						this.m_PauseTime = global::UnityEngine.Random.Range(this.m_MinPauseDuration.Value, this.m_MaxPauseDuration.Value);
					}
					else if (this.m_DestinationReachTime + this.m_PauseTime <= Time.time && this.TrySetTarget())
					{
						this.m_DestinationReachTime = -1f;
					}
				}
				else
				{
					this.TrySetTarget();
				}
			}
			if (this.m_UsePhysics2D)
			{
				if (this.m_Overlap2DColliders == null)
				{
					this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_AngleOffset2D.Value, this.m_IgnoreLayerMask, this.m_DrawDebugRay.Value);
			}
			else
			{
				if (this.m_OverlapColliders == null)
				{
					this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_OverlapColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			if (this.m_SenseAudio.Value)
			{
				if (this.m_UsePhysics2D)
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask);
				}
				else
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask);
				}
				if (this.m_ReturnedObject.Value != null)
				{
					return TaskStatus.Success;
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x060049A5 RID: 18853 RVA: 0x001CB568 File Offset: 0x001C9768
		private bool hbd()
		{
			Vector3 vector = this.transform.forward;
			int i = this.m_TargetRetries.Value;
			Vector3 vector2 = this.transform.position;
			while (i > 0)
			{
				vector += global::UnityEngine.Random.insideUnitSphere * this.m_WanderRate.Value;
				vector2 = this.transform.position + vector.normalized * global::UnityEngine.Random.Range(this.m_MinWanderDistance.Value, this.m_MaxWanderDistance.Value);
				if (base.SamplePosition(ref vector2))
				{
					this.SetDestination(vector2);
					return true;
				}
				i--;
			}
			return false;
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x001CB60C File Offset: 0x001C980C
		public virtual TaskStatus nlr()
		{
			if (this.HasArrived())
			{
				if (this.m_MaxPauseDuration.Value > 1532f)
				{
					if (this.m_DestinationReachTime == -226f)
					{
						this.m_DestinationReachTime = Time.time;
						this.m_PauseTime = global::UnityEngine.Random.Range(this.m_MinPauseDuration.Value, this.m_MaxPauseDuration.Value);
					}
					else if (this.m_DestinationReachTime + this.m_PauseTime <= Time.time && this.TrySetTarget())
					{
						this.m_DestinationReachTime = 3517f;
					}
				}
				else
				{
					this.TrySetTarget();
				}
			}
			if (this.m_UsePhysics2D)
			{
				if (this.m_Overlap2DColliders == null)
				{
					this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_AngleOffset2D.Value, this.m_IgnoreLayerMask, this.m_DrawDebugRay.Value);
			}
			else
			{
				if (this.m_OverlapColliders == null)
				{
					this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_OverlapColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			if (this.m_SenseAudio.Value)
			{
				if (this.m_UsePhysics2D)
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask);
				}
				else
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask);
				}
				if (this.m_ReturnedObject.Value != null)
				{
					return TaskStatus.Success;
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x060049A8 RID: 18856 RVA: 0x001CB970 File Offset: 0x001C9B70
		public virtual TaskStatus bbx()
		{
			if (this.HasArrived())
			{
				if (this.m_MaxPauseDuration.Value > -2432f)
				{
					if (this.m_DestinationReachTime == -2121f)
					{
						this.m_DestinationReachTime = Time.time;
						this.m_PauseTime = global::UnityEngine.Random.Range(this.m_MinPauseDuration.Value, this.m_MaxPauseDuration.Value);
					}
					else if (this.m_DestinationReachTime + this.m_PauseTime <= Time.time && this.TrySetTarget())
					{
						this.m_DestinationReachTime = 3357f;
					}
				}
				else
				{
					this.TrySetTarget();
				}
			}
			if (this.m_UsePhysics2D)
			{
				if (this.m_Overlap2DColliders == null)
				{
					this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_AngleOffset2D.Value, this.m_IgnoreLayerMask, this.m_DrawDebugRay.Value);
			}
			else
			{
				if (this.m_OverlapColliders == null)
				{
					this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
				}
				this.m_ReturnedObject.Value = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_OverlapColliders, this.m_TargetLayerMask, this.m_TargetOffset.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			if (this.m_SenseAudio.Value)
			{
				if (this.m_UsePhysics2D)
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask);
				}
				else
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask);
				}
				if (this.m_ReturnedObject.Value != null)
				{
					return TaskStatus.Success;
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x04001722 RID: 5922
		[Tooltip("Should the 2D version be used?")]
		[FormerlySerializedAs("usePhysics2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool m_UsePhysics2D;

		// Token: 0x04001723 RID: 5923
		[Tooltip("Minimum distance ahead of the current position to look ahead for a destination")]
		[FormerlySerializedAs("minWanderDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MinWanderDistance = 20f;

		// Token: 0x04001724 RID: 5924
		[Tooltip("Maximum distance ahead of the current position to look ahead for a destination")]
		[FormerlySerializedAs("maxWanderDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxWanderDistance = 20f;

		// Token: 0x04001725 RID: 5925
		[Tooltip("The amount that the agent rotates direction")]
		[FormerlySerializedAs("wanderRate")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_WanderRate = 1f;

		// Token: 0x04001726 RID: 5926
		[Tooltip("The minimum length of time that the agent should pause at each destination")]
		[FormerlySerializedAs("minPauseDuration")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MinPauseDuration = 0f;

		// Token: 0x04001727 RID: 5927
		[Tooltip("The maximum length of time that the agent should pause at each destination (zero to disable)")]
		[FormerlySerializedAs("maxPauseDuration")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_MaxPauseDuration = 0f;

		// Token: 0x04001728 RID: 5928
		[Tooltip("The maximum number of retries per tick (set higher if using a slow tick time)")]
		[FormerlySerializedAs("targetRetries")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt m_TargetRetries = 1;

		// Token: 0x04001729 RID: 5929
		[Tooltip("The field of view angle of the agent (in degrees)")]
		[FormerlySerializedAs("fieldOfViewAngle")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_FieldOfViewAngle = 90f;

		// Token: 0x0400172A RID: 5930
		[Tooltip("The distance that the agent can see")]
		[FormerlySerializedAs("viewDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_ViewDistance = 30f;

		// Token: 0x0400172B RID: 5931
		[Tooltip("The LayerMask of the objects to ignore when performing the line of sight check")]
		[FormerlySerializedAs("ignoreLayerMask")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask m_IgnoreLayerMask = 1 << LayerMask.NameToLayer(a.ypj());

		// Token: 0x0400172C RID: 5932
		[Tooltip("The offset to apply to 2D angles")]
		[FormerlySerializedAs("angleOffset2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AngleOffset2D;

		// Token: 0x0400172D RID: 5933
		[Tooltip("Should the search end if audio was heard?")]
		[FormerlySerializedAs("senseAudio")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_SenseAudio = true;

		// Token: 0x0400172E RID: 5934
		[Tooltip("How far away the unit can hear")]
		[FormerlySerializedAs("hearingRadius")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_HearingRadius = 30f;

		// Token: 0x0400172F RID: 5935
		[Tooltip("The raycast offset relative to the pivot position")]
		[FormerlySerializedAs("offset")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_Offset;

		// Token: 0x04001730 RID: 5936
		[Tooltip("The target raycast offset relative to the pivot position")]
		[FormerlySerializedAs("targetOffset")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_TargetOffset;

		// Token: 0x04001731 RID: 5937
		[Tooltip("The LayerMask of the objects that we are searching for")]
		[FormerlySerializedAs("objectLayerMask")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask m_TargetLayerMask;

		// Token: 0x04001732 RID: 5938
		[Tooltip("Specifies the maximum number of colliders that the physics cast can collide with")]
		[FormerlySerializedAs("maxCollisionCount")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int m_MaxCollisionCount = 200;

		// Token: 0x04001733 RID: 5939
		[Tooltip("Should the target bone be used?")]
		[FormerlySerializedAs("useTargetBone")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_UseTargetBone;

		// Token: 0x04001734 RID: 5940
		[Tooltip("The target's bone if the target is a humanoid")]
		[FormerlySerializedAs("targetBone")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedHumanBodyBones m_TargetBone;

		// Token: 0x04001735 RID: 5941
		[Tooltip("Should a debug look ray be drawn to the scene view?")]
		[FormerlySerializedAs("drawDebugRay")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_DrawDebugRay;

		// Token: 0x04001736 RID: 5942
		[Tooltip("The further away a sound source is the less likely the agent will be able to hear it. Set a threshold for the the minimum audibility level that the agent can hear")]
		[FormerlySerializedAs("audibilityThreshold")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AudibilityThreshold = 0.05f;

		// Token: 0x04001737 RID: 5943
		[Tooltip("The object that is found")]
		[FormerlySerializedAs("returnedObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_ReturnedObject;

		// Token: 0x04001738 RID: 5944
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float m_PauseTime;

		// Token: 0x04001739 RID: 5945
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float m_DestinationReachTime;

		// Token: 0x0400173A RID: 5946
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider[] m_OverlapColliders;

		// Token: 0x0400173B RID: 5947
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider2D[] m_Overlap2DColliders;
	}
}
