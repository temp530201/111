using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics2D
{
	// Token: 0x020003A4 RID: 932
	[TaskCategory("Unity/Physics2D")]
	[TaskDescription("Casts a circle against all colliders in the scene. Returns success if a collider was hit.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Circlecast : Action
	{
		// Token: 0x06003FD3 RID: 16339 RVA: 0x001AE784 File Offset: 0x001AC984
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.radius = 0f;
			this.distance = -1f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x001AE818 File Offset: 0x001ACA18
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
			RaycastHit2D raycastHit2D = Physics2D.CircleCast(vector2, this.radius.Value, vector, (this.distance.Value == -1f) ? float.PositiveInfinity : this.distance.Value, this.layerMask);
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

		// Token: 0x06003FD6 RID: 16342 RVA: 0x001AE944 File Offset: 0x001ACB44
		public virtual TaskStatus hw()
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
			RaycastHit2D raycastHit2D = Physics2D.CircleCast(vector2, this.radius.Value, vector, (this.distance.Value == -7543f) ? (-7799f) : this.distance.Value, this.layerMask);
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

		// Token: 0x06003FD7 RID: 16343 RVA: 0x001AEA70 File Offset: 0x001ACC70
		public virtual void ffn()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.radius = 5597f;
			this.distance = 3245f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FD8 RID: 16344 RVA: 0x001AEAD8 File Offset: 0x001ACCD8
		public virtual void ebm()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.radius = -2879f;
			this.distance = 1015f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x040012FD RID: 4861
		[Tooltip("Starts the circlecast at the GameObject's position. If null the originPosition will be used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject originGameObject;

		// Token: 0x040012FE RID: 4862
		[Tooltip("Starts the circlecast at the position. Only used if originGameObject is null.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 originPosition;

		// Token: 0x040012FF RID: 4863
		[Tooltip("The radius of the circlecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat radius;

		// Token: 0x04001300 RID: 4864
		[Tooltip("The direction of the circlecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 direction;

		// Token: 0x04001301 RID: 4865
		[Tooltip("The length of the ray. Set to -1 for infinity.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat distance = -1f;

		// Token: 0x04001302 RID: 4866
		[Tooltip("Selectively ignore colliders.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask layerMask = -1;

		// Token: 0x04001303 RID: 4867
		[Tooltip("Use world or local space. The direction is in world space if no GameObject is specified.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Space space = Space.Self;

		// Token: 0x04001304 RID: 4868
		[SharedRequired]
		[Tooltip("Stores the hit object of the circlecast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject storeHitObject;

		// Token: 0x04001305 RID: 4869
		[SharedRequired]
		[Tooltip("Stores the hit point of the circlecast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeHitPoint;

		// Token: 0x04001306 RID: 4870
		[SharedRequired]
		[Tooltip("Stores the hit normal of the circlecast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeHitNormal;

		// Token: 0x04001307 RID: 4871
		[SharedRequired]
		[Tooltip("Stores the hit distance of the circlecast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeHitDistance;
	}
}
