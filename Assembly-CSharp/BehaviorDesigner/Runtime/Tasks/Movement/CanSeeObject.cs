using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x020004A1 RID: 1185
	[TaskDescription("Check to see if the any objects are within sight of the agent.")]
	[TaskCategory("Movement")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
	[TaskIcon("c3873913d6f08e44d8f24b80257edf45", "7f2d1486b1b44ec4b8c213df246534c5")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CanSeeObject : Conditional
	{
		// Token: 0x060048DB RID: 18651 RVA: 0x001C6240 File Offset: 0x001C4440
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.m_ReturnedObject.Value = null;
			if (this.m_DisableAgentColliderLayer.Value)
			{
				if (this.m_AgentColliderGameObjects == null)
				{
					if (this.m_UsePhysics2D)
					{
						Collider2D[] componentsInChildren = this.gameObject.GetComponentsInChildren<Collider2D>();
						this.m_AgentColliderGameObjects = new GameObject[componentsInChildren.Length];
						for (int i = 0; i < this.m_AgentColliderGameObjects.Length; i++)
						{
							this.m_AgentColliderGameObjects[i] = componentsInChildren[i].gameObject;
						}
					}
					else
					{
						Collider[] componentsInChildren2 = this.gameObject.GetComponentsInChildren<Collider>();
						this.m_AgentColliderGameObjects = new GameObject[componentsInChildren2.Length];
						for (int j = 0; j < this.m_AgentColliderGameObjects.Length; j++)
						{
							this.m_AgentColliderGameObjects[j] = componentsInChildren2[j].gameObject;
						}
					}
					this.m_OriginalColliderLayer = new int[this.m_AgentColliderGameObjects.Length];
				}
				for (int k = 0; k < this.m_AgentColliderGameObjects.Length; k++)
				{
					this.m_OriginalColliderLayer[k] = this.m_AgentColliderGameObjects[k].layer;
					this.m_AgentColliderGameObjects[k].layer = this.m_IgnoreRaycastLayer;
				}
			}
			if ((this.m_DetectionMode.Value & DetectionMode.Object) != (DetectionMode)0U && this.m_TargetObject.Value != null)
			{
				if (this.m_UsePhysics2D)
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_TargetObject.Value, this.m_TargetOffset.Value, this.m_AngleOffset2D.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
				}
				else
				{
					this.m_ReturnedObject.Value = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_TargetObject.Value, this.m_TargetOffset.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
				}
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.ObjectList) != (DetectionMode)0U)
			{
				float num = float.PositiveInfinity;
				for (int l = 0; l < this.m_TargetObjects.Value.Count; l++)
				{
					float num2;
					GameObject gameObject;
					if ((gameObject = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_TargetObjects.Value[l], this.m_TargetOffset.Value, this.m_UsePhysics2D, this.m_AngleOffset2D.Value, out num2, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value)) != null && num2 < num)
					{
						num = num2;
						this.m_ReturnedObject.Value = gameObject;
					}
				}
			}
			if (this.m_ReturnedObject.Value == null && (this.m_DetectionMode.Value & DetectionMode.Tag) != (DetectionMode)0U && !string.IsNullOrEmpty(this.m_TargetTag.Value))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.m_TargetTag.Value);
				if (array != null)
				{
					float num3 = float.PositiveInfinity;
					for (int m = 0; m < array.Length; m++)
					{
						float num4;
						GameObject gameObject2;
						if ((gameObject2 = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, array[m], this.m_TargetOffset.Value, this.m_UsePhysics2D, this.m_AngleOffset2D.Value, out num4, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value)) != null && num4 < num3)
						{
							num3 = num4;
							this.m_ReturnedObject.Value = gameObject2;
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
					this.m_ReturnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_Overlap2DColliders, this.m_TargetLayerMask.Value, this.m_TargetOffset.Value, this.m_AngleOffset2D.Value, this.m_IgnoreLayerMask, this.m_DrawDebugRay.Value);
				}
				else
				{
					if (this.m_OverlapColliders == null)
					{
						this.m_OverlapColliders = new Collider[this.m_MaxCollisionCount];
					}
					this.m_ReturnedObject.Value = MovementUtility.WithinSight(this.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_ViewDistance.Value, this.m_OverlapColliders, this.m_TargetLayerMask.Value, this.m_TargetOffset.Value, this.m_IgnoreLayerMask, this.m_UseTargetBone.Value, this.m_TargetBone.Value, this.m_DrawDebugRay.Value);
				}
			}
			if (this.m_DisableAgentColliderLayer.Value)
			{
				for (int n = 0; n < this.m_AgentColliderGameObjects.Length; n++)
				{
					this.m_AgentColliderGameObjects[n].layer = this.m_OriginalColliderLayer[n];
				}
			}
			if (this.m_ReturnedObject.Value != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060048DD RID: 18653 RVA: 0x001C6888 File Offset: 0x001C4A88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnDrawGizmos()
		{
			MovementUtility.DrawLineOfSight(base.Owner.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_AngleOffset2D.Value, this.m_ViewDistance.Value, this.m_UsePhysics2D);
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x001C5B09 File Offset: 0x001C3D09
		public virtual void gpg()
		{
			MovementUtility.ClearCache();
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x001C5B09 File Offset: 0x001C3D09
		public virtual void ons()
		{
			MovementUtility.ClearCache();
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x001C68D8 File Offset: 0x001C4AD8
		public virtual void nro()
		{
			this.m_DetectionMode = (DetectionMode)4294967270U;
			this.m_FieldOfViewAngle = 169f;
			this.m_ViewDistance = 3153f;
			this.m_Offset = Vector3.zero;
			this.m_TargetOffset = Vector3.zero;
			this.m_AngleOffset2D = -1345f;
			this.m_TargetTag = a.ypk();
			this.m_DrawDebugRay = false;
			this.m_IgnoreLayerMask = 1 << (LayerMask.NameToLayer(a.ypl()) & -68);
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x001C6978 File Offset: 0x001C4B78
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.m_DetectionMode = DetectionMode.Object | DetectionMode.ObjectList | DetectionMode.Tag | DetectionMode.LayerMask;
			this.m_FieldOfViewAngle = 90f;
			this.m_ViewDistance = 1000f;
			this.m_Offset = Vector3.zero;
			this.m_TargetOffset = Vector3.zero;
			this.m_AngleOffset2D = 0f;
			this.m_TargetTag = a.s();
			this.m_DrawDebugRay = false;
			this.m_IgnoreLayerMask = 1 << LayerMask.NameToLayer(a.ypj());
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x001C5B09 File Offset: 0x001C3D09
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnBehaviorComplete()
		{
			MovementUtility.ClearCache();
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x001C6A18 File Offset: 0x001C4C18
		public virtual void iwn()
		{
			MovementUtility.DrawLineOfSight(base.Owner.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_AngleOffset2D.Value, this.m_ViewDistance.Value, this.m_UsePhysics2D);
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x001C6A68 File Offset: 0x001C4C68
		public virtual void ost()
		{
			MovementUtility.DrawLineOfSight(base.Owner.transform, this.m_Offset.Value, this.m_FieldOfViewAngle.Value, this.m_AngleOffset2D.Value, this.m_ViewDistance.Value, this.m_UsePhysics2D);
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x001C6AB8 File Offset: 0x001C4CB8
		public virtual void oal()
		{
			this.m_DetectionMode = ~(DetectionMode.ObjectList | DetectionMode.Tag | DetectionMode.LayerMask);
			this.m_FieldOfViewAngle = -9572f;
			this.m_ViewDistance = -5084f;
			this.m_Offset = Vector3.zero;
			this.m_TargetOffset = Vector3.zero;
			this.m_AngleOffset2D = 9449f;
			this.m_TargetTag = a.ypm();
			this.m_DrawDebugRay = false;
			this.m_IgnoreLayerMask = 1 << (LayerMask.NameToLayer(a.ypn()) & -1);
		}

		// Token: 0x040016BE RID: 5822
		[Tooltip("Should the 2D version be used?")]
		[FormerlySerializedAs("usePhysics2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool m_UsePhysics2D;

		// Token: 0x040016BF RID: 5823
		[Tooltip("Specifies the type of detection that should be used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedDetectionMode m_DetectionMode = DetectionMode.Object | DetectionMode.ObjectList | DetectionMode.Tag | DetectionMode.LayerMask;

		// Token: 0x040016C0 RID: 5824
		[Tooltip("If using the Object detection mode, specifies the target object that is being searched.")]
		[FormerlySerializedAs("targetObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_TargetObject;

		// Token: 0x040016C1 RID: 5825
		[Tooltip("If using the Target Objects detection mode, specifies the objects that are being searched.")]
		[FormerlySerializedAs("targetObjects")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList m_TargetObjects;

		// Token: 0x040016C2 RID: 5826
		[Tooltip("If using the Tag detection mode, specifies the tag of the objects that are being searched.")]
		[FormerlySerializedAs("targetTag")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString m_TargetTag;

		// Token: 0x040016C3 RID: 5827
		[Tooltip("If using the LayerMask detection mode, specifies the LayerMask of the objects that are being searched.")]
		[FormerlySerializedAs("objectLayerMask")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedLayerMask m_TargetLayerMask;

		// Token: 0x040016C4 RID: 5828
		[Tooltip("If using the LayerMask detection mode, specifies the maximum number of colliders that the physics cast can collide with.")]
		[FormerlySerializedAs("maxCollisionCount")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int m_MaxCollisionCount = 200;

		// Token: 0x040016C5 RID: 5829
		[Tooltip("The LayerMask of the objects to ignore when performing the line of sight check.")]
		[FormerlySerializedAs("ignoreLayerMask")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask m_IgnoreLayerMask;

		// Token: 0x040016C6 RID: 5830
		[Tooltip("The field of view angle of the agent (in degrees).")]
		[FormerlySerializedAs("fieldOfViewAngle")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_FieldOfViewAngle = 90f;

		// Token: 0x040016C7 RID: 5831
		[Tooltip("The distance that the agent can see.")]
		[FormerlySerializedAs("viewDistance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_ViewDistance = 1000f;

		// Token: 0x040016C8 RID: 5832
		[Tooltip("The raycast offset relative to the pivot position.")]
		[FormerlySerializedAs("offset")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_Offset;

		// Token: 0x040016C9 RID: 5833
		[Tooltip("The target raycast offset relative to the pivot position.")]
		[FormerlySerializedAs("targetOffset")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 m_TargetOffset;

		// Token: 0x040016CA RID: 5834
		[Tooltip("The offset to apply to 2D angles.")]
		[FormerlySerializedAs("angleOffset2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat m_AngleOffset2D;

		// Token: 0x040016CB RID: 5835
		[Tooltip("Should the target bone be used?")]
		[FormerlySerializedAs("useTargetBone")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_UseTargetBone;

		// Token: 0x040016CC RID: 5836
		[Tooltip("The target's bone if the target is a humanoid.")]
		[FormerlySerializedAs("targetBone")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedHumanBodyBones m_TargetBone;

		// Token: 0x040016CD RID: 5837
		[Tooltip("Should a debug look ray be drawn to the scene view?")]
		[FormerlySerializedAs("drawDebugRay")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_DrawDebugRay;

		// Token: 0x040016CE RID: 5838
		[Tooltip("Should the agent's layer be disabled before the Can See Object check is executed?")]
		[FormerlySerializedAs("disableAgentColliderLayer")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool m_DisableAgentColliderLayer;

		// Token: 0x040016CF RID: 5839
		[Tooltip("The object that is within sight.")]
		[FormerlySerializedAs("returnedObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject m_ReturnedObject;

		// Token: 0x040016D0 RID: 5840
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject[] m_AgentColliderGameObjects;

		// Token: 0x040016D1 RID: 5841
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int[] m_OriginalColliderLayer;

		// Token: 0x040016D2 RID: 5842
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider[] m_OverlapColliders;

		// Token: 0x040016D3 RID: 5843
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Collider2D[] m_Overlap2DColliders;

		// Token: 0x040016D4 RID: 5844
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int m_IgnoreRaycastLayer = LayerMask.NameToLayer(a.ypj());
	}
}
