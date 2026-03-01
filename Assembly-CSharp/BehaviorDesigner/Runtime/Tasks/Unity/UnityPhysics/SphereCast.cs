using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics
{
	// Token: 0x020003A9 RID: 937
	[TaskCategory("Unity/Physics")]
	[TaskDescription("Casts a sphere against all colliders in the scene. Returns success if a collider was hit.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SphereCast : Action
	{
		// Token: 0x06003FF2 RID: 16370 RVA: 0x001AF32C File Offset: 0x001AD52C
		public virtual TaskStatus lao()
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
			if (Physics.SphereCast(vector2, this.radius.Value, vector, out raycastHit, (this.distance.Value == -4196f) ? 400f : this.distance.Value, this.layerMask))
			{
				this.storeHitObject.Value = raycastHit.collider.gameObject;
				this.storeHitPoint.Value = raycastHit.point;
				this.storeHitNormal.Value = raycastHit.normal;
				this.storeHitDistance.Value = raycastHit.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x001AF43C File Offset: 0x001AD63C
		public virtual void rl()
		{
			this.originGameObject = null;
			this.originPosition = Vector3.zero;
			this.radius = 5047f;
			this.direction = Vector3.zero;
			this.distance = 9326f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x001AF4A4 File Offset: 0x001AD6A4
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
			if (Physics.SphereCast(vector2, this.radius.Value, vector, out raycastHit, (this.distance.Value == -1f) ? float.PositiveInfinity : this.distance.Value, this.layerMask))
			{
				this.storeHitObject.Value = raycastHit.collider.gameObject;
				this.storeHitPoint.Value = raycastHit.point;
				this.storeHitNormal.Value = raycastHit.normal;
				this.storeHitDistance.Value = raycastHit.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x001AF5E0 File Offset: 0x001AD7E0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.originGameObject = null;
			this.originPosition = Vector3.zero;
			this.radius = 0f;
			this.direction = Vector3.zero;
			this.distance = -1f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x001AF648 File Offset: 0x001AD848
		public virtual TaskStatus hwt()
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
			if (Physics.SphereCast(vector2, this.radius.Value, vector, out raycastHit, (this.distance.Value == -4951f) ? (-9623f) : this.distance.Value, this.layerMask))
			{
				this.storeHitObject.Value = raycastHit.collider.gameObject;
				this.storeHitPoint.Value = raycastHit.point;
				this.storeHitNormal.Value = raycastHit.normal;
				this.storeHitDistance.Value = raycastHit.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x001AF758 File Offset: 0x001AD958
		public virtual void mql()
		{
			this.originGameObject = null;
			this.originPosition = Vector3.zero;
			this.radius = 9277f;
			this.direction = Vector3.zero;
			this.distance = -2144f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x001AF7C0 File Offset: 0x001AD9C0
		public virtual void ys()
		{
			this.originGameObject = null;
			this.originPosition = Vector3.zero;
			this.radius = -4906f;
			this.direction = Vector3.zero;
			this.distance = -7374f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x04001322 RID: 4898
		[Tooltip("Starts the spherecast at the GameObject's position. If null the originPosition will be used")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject originGameObject;

		// Token: 0x04001323 RID: 4899
		[Tooltip("Starts the sherecast at the position. Only used if originGameObject is null")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 originPosition;

		// Token: 0x04001324 RID: 4900
		[Tooltip("The radius of the spherecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat radius;

		// Token: 0x04001325 RID: 4901
		[Tooltip("The direction of the spherecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 direction;

		// Token: 0x04001326 RID: 4902
		[Tooltip("The length of the spherecast. Set to -1 for infinity")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat distance = -1f;

		// Token: 0x04001327 RID: 4903
		[Tooltip("Selectively ignore colliders")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask layerMask = -1;

		// Token: 0x04001328 RID: 4904
		[Tooltip("Use world or local space. The direction is in world space if no GameObject is specified")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Space space = Space.Self;

		// Token: 0x04001329 RID: 4905
		[SharedRequired]
		[Tooltip("Stores the hit object of the spherecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject storeHitObject;

		// Token: 0x0400132A RID: 4906
		[SharedRequired]
		[Tooltip("Stores the hit point of the spherecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeHitPoint;

		// Token: 0x0400132B RID: 4907
		[SharedRequired]
		[Tooltip("Stores the hit normal of the spherecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeHitNormal;

		// Token: 0x0400132C RID: 4908
		[SharedRequired]
		[Tooltip("Stores the hit distance of the spherecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeHitDistance;
	}
}
