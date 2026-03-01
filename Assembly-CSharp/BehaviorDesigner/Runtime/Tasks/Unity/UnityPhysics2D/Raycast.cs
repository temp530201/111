using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics2D
{
	// Token: 0x020003A6 RID: 934
	[TaskCategory("Unity/Physics2D")]
	[TaskDescription("Casts a ray against all colliders in the scene. Returns success if a collider was hit.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Raycast : Action
	{
		// Token: 0x06003FDE RID: 16350 RVA: 0x001AEBB4 File Offset: 0x001ACDB4
		public virtual void clp()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.distance = 4916f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FDF RID: 16351 RVA: 0x001AEC0C File Offset: 0x001ACE0C
		public virtual void der()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.distance = 9071f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FE1 RID: 16353 RVA: 0x001AEC90 File Offset: 0x001ACE90
		public virtual TaskStatus fms()
		{
			Vector2 vector = this.direction.Value;
			Vector2 vector2;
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
			RaycastHit2D raycastHit2D = Physics2D.Raycast(vector2, vector, (this.distance.Value == 7003f) ? (-600f) : this.distance.Value, this.layerMask);
			if (raycastHit2D.collider != null)
			{
				this.storeHitObject.Value = raycastHit2D.collider.gameObject;
				this.storeHitPoint.Value = raycastHit2D.point;
				this.storeHitNormal.Value = raycastHit2D.normal;
				this.storeHitDistance.Value = raycastHit2D.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06003FE2 RID: 16354 RVA: 0x001AEDB0 File Offset: 0x001ACFB0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.distance = -1f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FE3 RID: 16355 RVA: 0x001AEE08 File Offset: 0x001AD008
		public virtual void ers()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.distance = -5639f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FE4 RID: 16356 RVA: 0x001AEE60 File Offset: 0x001AD060
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Vector2 vector = this.direction.Value;
			Vector2 vector2;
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
			RaycastHit2D raycastHit2D = Physics2D.Raycast(vector2, vector, (this.distance.Value == -1f) ? float.PositiveInfinity : this.distance.Value, this.layerMask);
			if (raycastHit2D.collider != null)
			{
				this.storeHitObject.Value = raycastHit2D.collider.gameObject;
				this.storeHitPoint.Value = raycastHit2D.point;
				this.storeHitNormal.Value = raycastHit2D.normal;
				this.storeHitDistance.Value = raycastHit2D.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06003FE5 RID: 16357 RVA: 0x001AEF80 File Offset: 0x001AD180
		public virtual void fa()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.distance = -8457f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x0400130B RID: 4875
		[Tooltip("Starts the ray at the GameObject's position. If null the originPosition will be used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject originGameObject;

		// Token: 0x0400130C RID: 4876
		[Tooltip("Starts the ray at the position. Only used if originGameObject is null.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 originPosition;

		// Token: 0x0400130D RID: 4877
		[Tooltip("The direction of the ray")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 direction;

		// Token: 0x0400130E RID: 4878
		[Tooltip("The length of the ray. Set to -1 for infinity.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat distance = -1f;

		// Token: 0x0400130F RID: 4879
		[Tooltip("Selectively ignore colliders.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask layerMask = -1;

		// Token: 0x04001310 RID: 4880
		[Tooltip("Cast the ray in world or local space. The direction is in world space if no GameObject is specified.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Space space = Space.Self;

		// Token: 0x04001311 RID: 4881
		[SharedRequired]
		[Tooltip("Stores the hit object of the raycast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject storeHitObject;

		// Token: 0x04001312 RID: 4882
		[SharedRequired]
		[Tooltip("Stores the hit point of the raycast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeHitPoint;

		// Token: 0x04001313 RID: 4883
		[SharedRequired]
		[Tooltip("Stores the hit normal of the raycast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeHitNormal;

		// Token: 0x04001314 RID: 4884
		[SharedRequired]
		[Tooltip("Stores the hit distance of the raycast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeHitDistance;
	}
}
