using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics
{
	// Token: 0x020003A8 RID: 936
	[TaskCategory("Unity/Physics")]
	[TaskDescription("Casts a ray against all colliders in the scene. Returns success if a collider was hit.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Raycast : Action
	{
		// Token: 0x06003FED RID: 16365 RVA: 0x001AF048 File Offset: 0x001AD248
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Vector3 vector = this.direction.Value;
			Vector3 vector2;
			if (this.originGameObject.Value != null)
			{
				vector2 = this.originGameObject.Value.transform.position;
				if (this.space == Space.Self)
				{
					vector = this.originGameObject.Value.transform.TransformDirection(this.direction.Value);
				}
			}
			else
			{
				vector2 = this.originPosition.Value;
			}
			RaycastHit raycastHit;
			if (Physics.Raycast(vector2, vector, out raycastHit, (this.distance.Value == -1f) ? float.PositiveInfinity : this.distance.Value, this.layerMask))
			{
				this.storeHitObject.Value = raycastHit.collider.gameObject;
				this.storeHitPoint.Value = raycastHit.point;
				this.storeHitNormal.Value = raycastHit.normal;
				this.storeHitDistance.Value = raycastHit.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x001AF14C File Offset: 0x001AD34C
		public virtual void kld()
		{
			this.originGameObject = null;
			this.originPosition = Vector3.zero;
			this.direction = Vector3.zero;
			this.distance = -7919f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x001AF1D0 File Offset: 0x001AD3D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.originGameObject = null;
			this.originPosition = Vector3.zero;
			this.direction = Vector3.zero;
			this.distance = -1f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x001AF228 File Offset: 0x001AD428
		public virtual TaskStatus ort()
		{
			Vector3 vector = this.direction.Value;
			Vector3 vector2;
			if (this.originGameObject.Value != null)
			{
				vector2 = this.originGameObject.Value.transform.position;
				if (this.space == Space.Self)
				{
					vector = this.originGameObject.Value.transform.TransformDirection(this.direction.Value);
				}
			}
			else
			{
				vector2 = this.originPosition.Value;
			}
			RaycastHit raycastHit;
			if (Physics.Raycast(vector2, vector, out raycastHit, (this.distance.Value == -6158f) ? (-2750f) : this.distance.Value, this.layerMask))
			{
				this.storeHitObject.Value = raycastHit.collider.gameObject;
				this.storeHitPoint.Value = raycastHit.point;
				this.storeHitNormal.Value = raycastHit.normal;
				this.storeHitDistance.Value = raycastHit.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04001318 RID: 4888
		[Tooltip("Starts the ray at the GameObject's position. If null the originPosition will be used")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject originGameObject;

		// Token: 0x04001319 RID: 4889
		[Tooltip("Starts the ray at the position. Only used if originGameObject is null")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 originPosition;

		// Token: 0x0400131A RID: 4890
		[Tooltip("The direction of the ray")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 direction;

		// Token: 0x0400131B RID: 4891
		[Tooltip("The length of the ray. Set to -1 for infinity")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat distance = -1f;

		// Token: 0x0400131C RID: 4892
		[Tooltip("Selectively ignore colliders")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask layerMask = -1;

		// Token: 0x0400131D RID: 4893
		[Tooltip("Cast the ray in world or local space. The direction is in world space if no GameObject is specified")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Space space = Space.Self;

		// Token: 0x0400131E RID: 4894
		[SharedRequired]
		[Tooltip("Stores the hit object of the raycast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject storeHitObject;

		// Token: 0x0400131F RID: 4895
		[SharedRequired]
		[Tooltip("Stores the hit point of the raycast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeHitPoint;

		// Token: 0x04001320 RID: 4896
		[SharedRequired]
		[Tooltip("Stores the hit normal of the raycast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeHitNormal;

		// Token: 0x04001321 RID: 4897
		[SharedRequired]
		[Tooltip("Stores the hit distance of the raycast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeHitDistance;
	}
}
