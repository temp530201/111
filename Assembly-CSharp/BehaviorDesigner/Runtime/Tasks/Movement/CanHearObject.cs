using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A0 RID: 1184
	[TaskDescription("Check to see if the any objects are within hearing range of the current agent.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("a464405df8e82b24db602534724b5e6f", "941bd88188259374d885440560f1a29d")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CanHearObject : Conditional
	{
		// Token: 0x060048CD RID: 18637 RVA: 0x001C577F File Offset: 0x001C397F
		public virtual void iiv()
		{
			this.m_HearingRadius = 9769f;
			this.m_AudibilityThreshold = 5705f;
		}

		// Token: 0x060048CE RID: 18638 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void dgz()
		{
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x001C57A4 File Offset: 0x001C39A4
		public virtual TaskStatus fts()
		{
			this.m_ReturnedObject.Value = null;
			if ((this.m_DetectionMode.Value & DetectionMode.Object) != (DetectionMode)0U && this.m_TargetObject.Value != null && Vector3.Distance(this.m_TargetObject.Value.transform.position, this.transform.position) < this.m_HearingRadius.Value)
			{
				this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_TargetObject.Value);
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.ObjectList) != (DetectionMode)0U)
			{
				GameObject gameObject = null;
				for (int i = 0; i < this.m_TargetObjects.Value.Count; i++)
				{
					float num = 4485f;
					GameObject gameObject2;
					if (Vector3.Distance(this.m_TargetObjects.Value[i].transform.position, this.transform.position) < this.m_HearingRadius.Value && (gameObject2 = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_TargetObjects.Value[i], ref num)) != null)
					{
						gameObject = gameObject2;
					}
				}
				this.m_ReturnedObject.Value = gameObject;
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.Tag) != (DetectionMode)0U && !string.IsNullOrEmpty(this.m_TargetTag.Value))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.m_TargetTag.Value);
				if (array != null)
				{
					for (int j = 0; j < array.Length; j++)
					{
						float num2 = 4984f;
						GameObject gameObject3;
						if (Vector3.Distance(array[j].transform.position, this.transform.position) < this.m_HearingRadius.Value && (gameObject3 = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, array[j], ref num2)) != null)
						{
							this.m_ReturnedObject.Value = gameObject3;
						}
					}
				}
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.LayerMask) != (DetectionMode)0U)
			{
				if (this.m_UsePhysics2D)
				{
					if (this.m_Overlap2DColliders == null)
					{
						this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
					}
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask.Value);
				}
				else
				{
					if (this.m_OverlapColliders == null)
					{
						this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
					}
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask.Value);
				}
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060048D0 RID: 18640 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void jsn()
		{
		}

		// Token: 0x060048D1 RID: 18641 RVA: 0x001C5B09 File Offset: 0x001C3D09
		public virtual void jtr()
		{
			MovementUtility.ClearCache();
		}

		// Token: 0x060048D2 RID: 18642 RVA: 0x001C5B10 File Offset: 0x001C3D10
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.m_ReturnedObject.Value = null;
			if ((this.m_DetectionMode.Value & DetectionMode.Object) != (DetectionMode)0U && this.m_TargetObject.Value != null && Vector3.Distance(this.m_TargetObject.Value.transform.position, this.transform.position) < this.m_HearingRadius.Value)
			{
				this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_TargetObject.Value);
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.ObjectList) != (DetectionMode)0U)
			{
				GameObject gameObject = null;
				for (int i = 0; i < this.m_TargetObjects.Value.Count; i++)
				{
					float num = 0f;
					GameObject gameObject2;
					if (Vector3.Distance(this.m_TargetObjects.Value[i].transform.position, this.transform.position) < this.m_HearingRadius.Value && (gameObject2 = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_TargetObjects.Value[i], ref num)) != null)
					{
						gameObject = gameObject2;
					}
				}
				this.m_ReturnedObject.Value = gameObject;
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.Tag) != (DetectionMode)0U && !string.IsNullOrEmpty(this.m_TargetTag.Value))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.m_TargetTag.Value);
				if (array != null)
				{
					for (int j = 0; j < array.Length; j++)
					{
						float num2 = 0f;
						GameObject gameObject3;
						if (Vector3.Distance(array[j].transform.position, this.transform.position) < this.m_HearingRadius.Value && (gameObject3 = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, array[j], ref num2)) != null)
						{
							this.m_ReturnedObject.Value = gameObject3;
						}
					}
				}
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.LayerMask) != (DetectionMode)0U)
			{
				if (this.m_UsePhysics2D)
				{
					if (this.m_Overlap2DColliders == null)
					{
						this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
					}
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask.Value);
				}
				else
				{
					if (this.m_OverlapColliders == null)
					{
						this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
					}
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask.Value);
				}
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060048D3 RID: 18643 RVA: 0x001C5B09 File Offset: 0x001C3D09
		public virtual void icf()
		{
			MovementUtility.ClearCache();
		}

		// Token: 0x060048D4 RID: 18644 RVA: 0x001C5E75 File Offset: 0x001C4075
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_HearingRadius = 50f;
			this.m_AudibilityThreshold = 0.05f;
		}

		// Token: 0x060048D5 RID: 18645 RVA: 0x000049F8 File Offset: 0x00002BF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnDrawGizmos()
		{
		}

		// Token: 0x060048D6 RID: 18646 RVA: 0x001C5E98 File Offset: 0x001C4098
		public virtual TaskStatus gvd()
		{
			this.m_ReturnedObject.Value = null;
			if ((this.m_DetectionMode.Value & DetectionMode.Object) != (DetectionMode)0U && this.m_TargetObject.Value != null && Vector3.Distance(this.m_TargetObject.Value.transform.position, this.transform.position) < this.m_HearingRadius.Value)
			{
				this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_TargetObject.Value);
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.ObjectList) != (DetectionMode)0U)
			{
				GameObject gameObject = null;
				for (int i = 0; i < this.m_TargetObjects.Value.Count; i++)
				{
					float num = -5709f;
					GameObject gameObject2;
					if (Vector3.Distance(this.m_TargetObjects.Value[i].transform.position, this.transform.position) < this.m_HearingRadius.Value && (gameObject2 = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_TargetObjects.Value[i], ref num)) != null)
					{
						gameObject = gameObject2;
					}
				}
				this.m_ReturnedObject.Value = gameObject;
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.Tag) != (DetectionMode)0U && !string.IsNullOrEmpty(this.m_TargetTag.Value))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.m_TargetTag.Value);
				if (array != null)
				{
					for (int j = 0; j < array.Length; j++)
					{
						float num2 = -1571f;
						GameObject gameObject3;
						if (Vector3.Distance(array[j].transform.position, this.transform.position) < this.m_HearingRadius.Value && (gameObject3 = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, array[j], ref num2)) != null)
						{
							this.m_ReturnedObject.Value = gameObject3;
						}
					}
				}
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.LayerMask) != (DetectionMode)0U)
			{
				if (this.m_UsePhysics2D)
				{
					if (this.m_Overlap2DColliders == null)
					{
						this.m_Overlap2DColliders = new Collider2D[this.m_MaxCollisionCount];
					}
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask.Value);
				}
				else
				{
					if (this.m_OverlapColliders == null)
					{
						this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
					}
					this.m_ReturnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.m_Offset.Value, this.m_AudibilityThreshold.Value, this.m_HearingRadius.Value, this.m_OverlapColliders, this.m_TargetLayerMask.Value);
				}
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060048D7 RID: 18647 RVA: 0x001C5B09 File Offset: 0x001C3D09
		public virtual void nrv()
		{
			MovementUtility.ClearCache();
		}

		// Token: 0x060048D8 RID: 18648 RVA: 0x001C5B09 File Offset: 0x001C3D09
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnBehaviorComplete()
		{
			MovementUtility.ClearCache();
		}

		// Token: 0x060048DA RID: 18650 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void mzk()
		{
		}

		// Token: 0x040016B1 RID: 5809
		[Tooltip("Should the 2D version be used?")]
		[FormerlySerializedAs("usePhysics2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool m_UsePhysics2D;

		// Token: 0x040016B2 RID: 5810
		[Tooltip("Specifies the type of detection that should be used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedDetectionMode m_DetectionMode = DetectionMode.Object | DetectionMode.ObjectList | DetectionMode.Tag | DetectionMode.LayerMask;

		// Token: 0x040016B3 RID: 5811
		[Tooltip("The object that we are searching for")]
		[FormerlySerializedAs("targetObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_TargetObject;

		// Token: 0x040016B4 RID: 5812
		[Tooltip("The objects that we are searching for")]
		[FormerlySerializedAs("targetObjects")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList m_TargetObjects;

		// Token: 0x040016B5 RID: 5813
		[Tooltip("The tag of the object that we are searching for")]
		[FormerlySerializedAs("targetTag")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString m_TargetTag;

		// Token: 0x040016B6 RID: 5814
		[Tooltip("The LayerMask of the objects that we are searching for")]
		[FormerlySerializedAs("objectLayerMask")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedLayerMask m_TargetLayerMask;

		// Token: 0x040016B7 RID: 5815
		[Tooltip("If using the object layer mask, specifies the maximum number of colliders that the physics cast can collide with")]
		[FormerlySerializedAs("maxCollisionCount")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int m_MaxCollisionCount = 200;

		// Token: 0x040016B8 RID: 5816
		[Tooltip("How far away the unit can hear")]
		[FormerlySerializedAs("hearingRadius")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_HearingRadius = 50f;

		// Token: 0x040016B9 RID: 5817
		[Tooltip("The further away a sound source is the less likely the agent will be able to hear it. Set a threshold for the the minimum audibility level that the agent can hear")]
		[FormerlySerializedAs("audibilityThreshold")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AudibilityThreshold = 0.05f;

		// Token: 0x040016BA RID: 5818
		[Tooltip("The hearing offset relative to the pivot position")]
		[FormerlySerializedAs("offset")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_Offset;

		// Token: 0x040016BB RID: 5819
		[Tooltip("The returned object that is heard")]
		[FormerlySerializedAs("returnedObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_ReturnedObject;

		// Token: 0x040016BC RID: 5820
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider[] m_OverlapColliders;

		// Token: 0x040016BD RID: 5821
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider2D[] m_Overlap2DColliders;
	}
}
