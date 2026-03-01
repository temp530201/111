using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004B2 RID: 1202
	[TaskDescription("Check to see if the any object specified by the object list or tag is within the distance specified of the current agent.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("62dc1c328b5c4eb45a90ec7a75cfb747", "0e2ffa7c5e610214eb6d5c71613bbdec")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class WithinDistance : Conditional
	{
		// Token: 0x060049BF RID: 18879 RVA: 0x001CC16E File Offset: 0x001CA36E
		public virtual void nzi()
		{
			this.m_SqrMagnitude = this.m_Magnitude.Value * this.m_Magnitude.Value;
		}

		// Token: 0x060049C0 RID: 18880 RVA: 0x001CC190 File Offset: 0x001CA390
		public virtual void hsb()
		{
			this.m_UsePhysics2D = false;
			this.m_TargetObject = null;
			this.m_TargetTag = string.Empty;
			this.m_TargetLayerMask = 0;
			this.m_Magnitude = -8128f;
			this.m_LineOfSight = true;
			this.m_IgnoreLayerMask = 1 << (LayerMask.NameToLayer(a.ypp()) & 14);
			this.m_Offset = Vector3.zero;
			this.m_TargetOffset = Vector3.zero;
		}

		// Token: 0x060049C1 RID: 18881 RVA: 0x001CC16E File Offset: 0x001CA36E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.m_SqrMagnitude = this.m_Magnitude.Value * this.m_Magnitude.Value;
		}

		// Token: 0x060049C2 RID: 18882 RVA: 0x001CC16E File Offset: 0x001CA36E
		public virtual void lqr()
		{
			this.m_SqrMagnitude = this.m_Magnitude.Value * this.m_Magnitude.Value;
		}

		// Token: 0x060049C3 RID: 18883 RVA: 0x001CC224 File Offset: 0x001CA424
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_UsePhysics2D = false;
			this.m_TargetObject = null;
			this.m_TargetTag = string.Empty;
			this.m_TargetLayerMask = 0;
			this.m_Magnitude = 5f;
			this.m_LineOfSight = true;
			this.m_IgnoreLayerMask = 1 << LayerMask.NameToLayer(a.ypj());
			this.m_Offset = Vector3.zero;
			this.m_TargetOffset = Vector3.zero;
		}

		// Token: 0x060049C4 RID: 18884 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void fep()
		{
		}

		// Token: 0x060049C6 RID: 18886 RVA: 0x001CC16E File Offset: 0x001CA36E
		public virtual void bbi()
		{
			this.m_SqrMagnitude = this.m_Magnitude.Value * this.m_Magnitude.Value;
		}

		// Token: 0x060049C7 RID: 18887 RVA: 0x001CC310 File Offset: 0x001CA510
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool IsWithinDistance(GameObject target)
		{
			if (Vector3.SqrMagnitude(target.transform.position - (this.transform.position + this.m_Offset.Value)) < this.m_SqrMagnitude)
			{
				if (!this.m_LineOfSight.Value)
				{
					return true;
				}
				Transform transform = MovementUtility.LineOfSight(this.transform, this.m_Offset.Value, target, this.m_TargetOffset.Value, this.m_UsePhysics2D, this.m_IgnoreLayerMask.value, this.m_DrawDebugRay.Value);
				if (transform != null && MovementUtility.IsAncestor(transform, target.transform))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060049C8 RID: 18888 RVA: 0x001CC3C0 File Offset: 0x001CA5C0
		public virtual void dfh()
		{
			this.m_UsePhysics2D = false;
			this.m_TargetObject = null;
			this.m_TargetTag = string.Empty;
			this.m_TargetLayerMask = 0;
			this.m_Magnitude = -8301f;
			this.m_LineOfSight = true;
			this.m_IgnoreLayerMask = 1 << (LayerMask.NameToLayer(a.ypq()) & -32);
			this.m_Offset = Vector3.zero;
			this.m_TargetOffset = Vector3.zero;
		}

		// Token: 0x060049C9 RID: 18889 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void oas()
		{
		}

		// Token: 0x060049CA RID: 18890 RVA: 0x001CC454 File Offset: 0x001CA654
		public virtual TaskStatus lnd()
		{
			this.m_ReturnedObject.Value = null;
			if ((this.m_DetectionMode.Value & DetectionMode.Object) != (DetectionMode)0U && this.m_TargetObject.Value != null && this.IsWithinDistance(this.m_TargetObject.Value))
			{
				this.m_ReturnedObject.Value = this.m_TargetObject.Value;
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.ObjectList) != (DetectionMode)0U)
			{
				for (int i = 0; i < this.m_TargetObjects.Value.Count; i++)
				{
					if (!(this.m_TargetObjects.Value[i] == null) && !(this.m_TargetObjects.Value[i] == this.gameObject) && this.IsWithinDistance(this.m_TargetObjects.Value[i]))
					{
						this.m_ReturnedObject.Value = this.m_TargetObjects.Value[i];
						break;
					}
				}
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.Tag) != (DetectionMode)0U && !string.IsNullOrEmpty(this.m_TargetTag.Value))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.m_TargetTag.Value);
				for (int j = 0; j < array.Length; j++)
				{
					if (!(array[j] == null) && !(array[j] == this.gameObject) && this.IsWithinDistance(array[j]))
					{
						this.m_ReturnedObject.Value = array[j];
						break;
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
					int num = Physics2D.OverlapCircleNonAlloc(this.transform.position, this.m_Magnitude.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask.Value);
					for (int k = 0; k < num; k++)
					{
						if (this.IsWithinDistance(this.m_Overlap2DColliders[k].gameObject))
						{
							this.m_ReturnedObject.Value = this.m_Overlap2DColliders[k].gameObject;
							break;
						}
					}
				}
				else
				{
					if (this.m_OverlapColliders == null)
					{
						this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
					}
					int num2 = Physics.OverlapSphereNonAlloc(this.transform.position, this.m_Magnitude.Value, this.m_OverlapColliders, this.m_TargetLayerMask.Value);
					for (int l = 0; l < num2; l++)
					{
						if (this.IsWithinDistance(this.m_OverlapColliders[l].gameObject))
						{
							this.m_ReturnedObject.Value = this.m_OverlapColliders[l].gameObject;
							break;
						}
					}
				}
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060049CB RID: 18891 RVA: 0x001CC768 File Offset: 0x001CA968
		public virtual void lrl()
		{
			this.m_UsePhysics2D = false;
			this.m_TargetObject = null;
			this.m_TargetTag = string.Empty;
			this.m_TargetLayerMask = 0;
			this.m_Magnitude = -3374f;
			this.m_LineOfSight = true;
			this.m_IgnoreLayerMask = 1 << (LayerMask.NameToLayer(a.ypr()) & 84);
			this.m_Offset = Vector3.zero;
			this.m_TargetOffset = Vector3.zero;
		}

		// Token: 0x060049CC RID: 18892 RVA: 0x000049F8 File Offset: 0x00002BF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnDrawGizmos()
		{
		}

		// Token: 0x060049CD RID: 18893 RVA: 0x001CC16E File Offset: 0x001CA36E
		public virtual void khj()
		{
			this.m_SqrMagnitude = this.m_Magnitude.Value * this.m_Magnitude.Value;
		}

		// Token: 0x060049CE RID: 18894 RVA: 0x001CC7FC File Offset: 0x001CA9FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.m_ReturnedObject.Value = null;
			if ((this.m_DetectionMode.Value & DetectionMode.Object) != (DetectionMode)0U && this.m_TargetObject.Value != null && this.IsWithinDistance(this.m_TargetObject.Value))
			{
				this.m_ReturnedObject.Value = this.m_TargetObject.Value;
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.ObjectList) != (DetectionMode)0U)
			{
				for (int i = 0; i < this.m_TargetObjects.Value.Count; i++)
				{
					if (!(this.m_TargetObjects.Value[i] == null) && !(this.m_TargetObjects.Value[i] == this.gameObject) && this.IsWithinDistance(this.m_TargetObjects.Value[i]))
					{
						this.m_ReturnedObject.Value = this.m_TargetObjects.Value[i];
						break;
					}
				}
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.Tag) != (DetectionMode)0U && !string.IsNullOrEmpty(this.m_TargetTag.Value))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.m_TargetTag.Value);
				for (int j = 0; j < array.Length; j++)
				{
					if (!(array[j] == null) && !(array[j] == this.gameObject) && this.IsWithinDistance(array[j]))
					{
						this.m_ReturnedObject.Value = array[j];
						break;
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
					int num = Physics2D.OverlapCircleNonAlloc(this.transform.position, this.m_Magnitude.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask.Value);
					for (int k = 0; k < num; k++)
					{
						if (this.IsWithinDistance(this.m_Overlap2DColliders[k].gameObject))
						{
							this.m_ReturnedObject.Value = this.m_Overlap2DColliders[k].gameObject;
							break;
						}
					}
				}
				else
				{
					if (this.m_OverlapColliders == null)
					{
						this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
					}
					int num2 = Physics.OverlapSphereNonAlloc(this.transform.position, this.m_Magnitude.Value, this.m_OverlapColliders, this.m_TargetLayerMask.Value);
					for (int l = 0; l < num2; l++)
					{
						if (this.IsWithinDistance(this.m_OverlapColliders[l].gameObject))
						{
							this.m_ReturnedObject.Value = this.m_OverlapColliders[l].gameObject;
							break;
						}
					}
				}
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04001746 RID: 5958
		[Tooltip("Should the 2D version be used?")]
		[FormerlySerializedAs("usePhysics2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool m_UsePhysics2D;

		// Token: 0x04001747 RID: 5959
		[Tooltip("Specifies the type of detection that should be used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedDetectionMode m_DetectionMode = DetectionMode.Object | DetectionMode.ObjectList | DetectionMode.Tag | DetectionMode.LayerMask;

		// Token: 0x04001748 RID: 5960
		[Tooltip("The object that we are searching for")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_TargetObject;

		// Token: 0x04001749 RID: 5961
		[Tooltip("The objects that we are searching for")]
		[FormerlySerializedAs("targetObjects")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList m_TargetObjects;

		// Token: 0x0400174A RID: 5962
		[Tooltip("The tag of the object that we are searching for")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString m_TargetTag;

		// Token: 0x0400174B RID: 5963
		[Tooltip("The LayerMask of the objects that we are searching for")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedLayerMask m_TargetLayerMask;

		// Token: 0x0400174C RID: 5964
		[Tooltip("If using the object layer mask, specifies the maximum number of colliders that the physics cast can collide with")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int m_MaxCollisionCount = 200;

		// Token: 0x0400174D RID: 5965
		[Tooltip("The distance that the object needs to be within")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_Magnitude = 5f;

		// Token: 0x0400174E RID: 5966
		[Tooltip("If true, the object must be within line of sight to be within distance. For example, if this option is enabled then an object behind a wall will not be within distance even though it may be physically close to the other object")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_LineOfSight;

		// Token: 0x0400174F RID: 5967
		[Tooltip("The LayerMask of the objects to ignore when performing the line of sight check")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask m_IgnoreLayerMask = 1 << LayerMask.NameToLayer(a.ypj());

		// Token: 0x04001750 RID: 5968
		[Tooltip("The raycast offset relative to the pivot position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_Offset;

		// Token: 0x04001751 RID: 5969
		[Tooltip("The target raycast offset relative to the pivot position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_TargetOffset;

		// Token: 0x04001752 RID: 5970
		[Tooltip("Should a debug look ray be drawn to the scene view?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_DrawDebugRay;

		// Token: 0x04001753 RID: 5971
		[Tooltip("The object variable that will be set when a object is found what the object is")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_ReturnedObject;

		// Token: 0x04001754 RID: 5972
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float m_SqrMagnitude;

		// Token: 0x04001755 RID: 5973
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider[] m_OverlapColliders;

		// Token: 0x04001756 RID: 5974
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider2D[] m_Overlap2DColliders;
	}
}
