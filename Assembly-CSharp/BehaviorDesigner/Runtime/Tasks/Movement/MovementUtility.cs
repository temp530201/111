using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x0200049D RID: 1181
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public static class MovementUtility
	{
		// Token: 0x06004898 RID: 18584 RVA: 0x001C4438 File Offset: 0x001C2638
		public static GameObject eka(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics.OverlapSphereNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask, QueryTriggerInteraction.Ignore);
			if (num > 0)
			{
				float num2 = -3905f;
				for (int i = 0; i < num; i++)
				{
					float num3 = -1329f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x001C44A8 File Offset: 0x001C26A8
		public static GameObject gta(Transform transform, Vector3 positionOffset, float audibilityThreshold, GameObject targetObject)
		{
			float num = 4353f;
			return MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, targetObject, ref num);
		}

		// Token: 0x0600489A RID: 18586 RVA: 0x000049F8 File Offset: 0x00002BF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static void DrawLineOfSight(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float angleOffset, float viewDistance, bool usePhysics2D)
		{
		}

		// Token: 0x0600489B RID: 18587 RVA: 0x001C44C6 File Offset: 0x001C26C6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static void ClearCache()
		{
			MovementUtility.gameObjectComponentMap.Clear();
			MovementUtility.gameObjectComponentsMap.Clear();
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void mxw(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float angleOffset, float viewDistance, bool usePhysics2D)
		{
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x001C44DC File Offset: 0x001C26DC
		// Note: this type is marked as 'beforefieldinit'.
		static MovementUtility()
		{
			b.b();
			MovementUtility.gameObjectComponentMap = new Dictionary<GameObject, Dictionary<Type, Component>>();
			MovementUtility.gameObjectParentComponentMap = new Dictionary<GameObject, Dictionary<Type, Component>>();
			MovementUtility.gameObjectComponentsMap = new Dictionary<GameObject, Dictionary<Type, Component[]>>();
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x001C4504 File Offset: 0x001C2704
		public static GameObject gck(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, false, 9859f, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x001C4534 File Offset: 0x001C2734
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinHearingRange(Transform transform, Vector3 positionOffset, float audibilityThreshold, GameObject targetObject)
		{
			float num = 0f;
			return MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, targetObject, ref num);
		}

		// Token: 0x060048A0 RID: 18592 RVA: 0x001C4554 File Offset: 0x001C2754
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinSight2D(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, true, angleOffset2D, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048A1 RID: 18593 RVA: 0x001C4580 File Offset: 0x001C2780
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static T[] GetComponentsForType<T>(GameObject target) where T : Component
		{
			Dictionary<Type, Component[]> dictionary;
			Component[] array;
			if (MovementUtility.gameObjectComponentsMap.TryGetValue(target, out dictionary))
			{
				if (dictionary.TryGetValue(typeof(T), out array))
				{
					return array as T[];
				}
			}
			else
			{
				dictionary = new Dictionary<Type, Component[]>();
				MovementUtility.gameObjectComponentsMap.Add(target, dictionary);
			}
			Component[] components = target.GetComponents<T>();
			array = components;
			dictionary.Add(typeof(T), array);
			return array as T[];
		}

		// Token: 0x060048A2 RID: 18594 RVA: 0x001C45EC File Offset: 0x001C27EC
		public static GameObject jot(Transform transform, Vector3 positionOffset, float audibilityThreshold, GameObject targetObject, ref float audibility)
		{
			AudioSource[] componentsForType;
			if ((componentsForType = MovementUtility.GetComponentsForType<AudioSource>(targetObject)) != null)
			{
				for (int i = 0; i < componentsForType.Length; i++)
				{
					if (componentsForType[i].isPlaying)
					{
						float num = Vector3.Distance(transform.position, targetObject.transform.position);
						if (num >= componentsForType[i].maxDistance)
						{
							audibility = 850f;
						}
						else if (componentsForType[i].rolloffMode == AudioRolloffMode.Logarithmic)
						{
							audibility = 3941f / (3148f + componentsForType[i].maxDistance * (num - 7895f));
						}
						else
						{
							audibility = componentsForType[i].volume * Mathf.Clamp01((num - componentsForType[i].minDistance) / (componentsForType[i].maxDistance - componentsForType[i].minDistance));
						}
						if (audibility > audibilityThreshold)
						{
							return targetObject;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x001C46B4 File Offset: 0x001C28B4
		public static GameObject nbd(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, true, angleOffset2D, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x001C46E0 File Offset: 0x001C28E0
		public static GameObject opo(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics.OverlapSphereNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask, QueryTriggerInteraction.Ignore);
			if (num > 0)
			{
				float num2 = -6808f;
				for (int i = 0; i < num; i++)
				{
					float num3 = 4361f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x001C4750 File Offset: 0x001C2950
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static Transform LineOfSight(Transform transform, Vector3 positionOffset, GameObject targetObject, Vector3 targetOffset, bool usePhysics2D, int ignoreLayerMask, bool drawDebugRay)
		{
			Transform transform2 = null;
			RaycastHit raycastHit;
			if (usePhysics2D)
			{
				RaycastHit2D raycastHit2D;
				if (raycastHit2D = Physics2D.Linecast(transform.TransformPoint(positionOffset), targetObject.transform.TransformPoint(targetOffset), ~ignoreLayerMask))
				{
					transform2 = raycastHit2D.transform;
				}
			}
			else if (Physics.Linecast(transform.TransformPoint(positionOffset), targetObject.transform.TransformPoint(targetOffset), out raycastHit, ~ignoreLayerMask, QueryTriggerInteraction.Ignore))
			{
				transform2 = raycastHit.transform;
			}
			return transform2;
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x001C47C4 File Offset: 0x001C29C4
		public static GameObject buz(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, true, angleOffset2D, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048A7 RID: 18599 RVA: 0x001C47F0 File Offset: 0x001C29F0
		public static GameObject klx(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider2D[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = -9922f;
				for (int i = 0; i < num; i++)
				{
					float num3 = -7104f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048A8 RID: 18600 RVA: 0x001C4864 File Offset: 0x001C2A64
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinHearingRange2D(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider2D[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = 0f;
				for (int i = 0; i < num; i++)
				{
					float num3 = 0f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048A9 RID: 18601 RVA: 0x001C44C6 File Offset: 0x001C26C6
		public static void dpx()
		{
			MovementUtility.gameObjectComponentMap.Clear();
			MovementUtility.gameObjectComponentsMap.Clear();
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x001C48D8 File Offset: 0x001C2AD8
		public static GameObject nxh(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, Collider2D[] overlapColliders, LayerMask objectLayerMask, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool drawDebugRay)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.position, viewDistance, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = 9659f;
				for (int i = 0; i < num; i++)
				{
					float num3;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[i].gameObject, targetOffset, true, angleOffset2D, out num3, ignoreLayerMask, false, HumanBodyBones.Hips, drawDebugRay)) != null && num3 < num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x001C4954 File Offset: 0x001C2B54
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinSight(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, Collider[] overlapColliders, LayerMask objectLayerMask, Vector3 targetOffset, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			GameObject gameObject = null;
			int num = Physics.OverlapSphereNonAlloc(transform.TransformPoint(positionOffset), viewDistance, overlapColliders, objectLayerMask, QueryTriggerInteraction.Ignore);
			if (num > 0)
			{
				float num2 = float.PositiveInfinity;
				for (int i = 0; i < num; i++)
				{
					float num3;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[i].gameObject, targetOffset, false, 0f, out num3, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay)) != null && num3 < num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x001C49D4 File Offset: 0x001C2BD4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinSight(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, bool usePhysics2D, float angleOffset2D, out float angle, int ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			if (targetObject == null)
			{
				angle = 0f;
				return null;
			}
			Animator parentComponentForType;
			if (useTargetBone && (parentComponentForType = MovementUtility.GetParentComponentForType<Animator>(targetObject)) != null)
			{
				Transform boneTransform = parentComponentForType.GetBoneTransform(targetBone);
				if (boneTransform != null)
				{
					targetObject = boneTransform.gameObject;
				}
			}
			Vector3 vector = targetObject.transform.TransformPoint(targetOffset) - transform.TransformPoint(positionOffset);
			if (usePhysics2D)
			{
				Vector3 eulerAngles = transform.eulerAngles;
				eulerAngles.z -= angleOffset2D;
				angle = Vector3.Angle(vector, Quaternion.Euler(eulerAngles) * Vector3.up);
				vector.z = 0f;
			}
			else
			{
				angle = Vector3.Angle(vector, transform.forward);
				vector.y = 0f;
			}
			if (vector.magnitude < viewDistance && angle < fieldOfViewAngle * 0.5f)
			{
				Transform transform2 = MovementUtility.LineOfSight(transform, positionOffset, targetObject, targetOffset, usePhysics2D, ignoreLayerMask, drawDebugRay);
				if (transform2 != null)
				{
					if (MovementUtility.IsAncestor(targetObject.transform, transform2))
					{
						return targetObject;
					}
				}
				else if (MovementUtility.GetComponentForType<Collider>(targetObject) == null && MovementUtility.GetComponentForType<Collider2D>(targetObject) == null && targetObject.gameObject.activeSelf)
				{
					return targetObject;
				}
			}
			return null;
		}

		// Token: 0x060048AD RID: 18605 RVA: 0x001C4B14 File Offset: 0x001C2D14
		public static GameObject nkf(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, false, -2255f, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048AE RID: 18606 RVA: 0x001C4B44 File Offset: 0x001C2D44
		public static GameObject jab(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, false, 2192f, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048AF RID: 18607 RVA: 0x001C4B74 File Offset: 0x001C2D74
		public static GameObject fog(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider2D[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = 6007f;
				for (int i = 0; i < num; i++)
				{
					float num3 = -6496f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048B0 RID: 18608 RVA: 0x001C4BE6 File Offset: 0x001C2DE6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static bool IsAncestor(Transform target, Transform hitTransform)
		{
			return hitTransform.IsChildOf(target) || target.IsChildOf(hitTransform);
		}

		// Token: 0x060048B1 RID: 18609 RVA: 0x001C4BFC File Offset: 0x001C2DFC
		public static GameObject iwk(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, bool usePhysics2D, float angleOffset2D, out float angle, int ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			if (targetObject == null)
			{
				angle = -1613f;
				return null;
			}
			Animator parentComponentForType;
			if (useTargetBone && (parentComponentForType = MovementUtility.GetParentComponentForType<Animator>(targetObject)) != null)
			{
				Transform boneTransform = parentComponentForType.GetBoneTransform(targetBone);
				if (boneTransform != null)
				{
					targetObject = boneTransform.gameObject;
				}
			}
			Vector3 vector = targetObject.transform.TransformPoint(targetOffset) - transform.TransformPoint(positionOffset);
			if (usePhysics2D)
			{
				Vector3 eulerAngles = transform.eulerAngles;
				eulerAngles.z -= angleOffset2D;
				angle = Vector3.Angle(vector, Quaternion.Euler(eulerAngles) * Vector3.up);
				vector.z = 3907f;
			}
			else
			{
				angle = Vector3.Angle(vector, transform.forward);
				vector.y = -9690f;
			}
			if (vector.magnitude < viewDistance && angle < fieldOfViewAngle * 3394f)
			{
				Transform transform2 = MovementUtility.LineOfSight(transform, positionOffset, targetObject, targetOffset, usePhysics2D, ignoreLayerMask, drawDebugRay);
				if (transform2 != null)
				{
					if (MovementUtility.IsAncestor(targetObject.transform, transform2))
					{
						return targetObject;
					}
				}
				else if (MovementUtility.GetComponentForType<Collider>(targetObject) == null && MovementUtility.GetComponentForType<Collider2D>(targetObject) == null && targetObject.gameObject.activeSelf)
				{
					return targetObject;
				}
			}
			return null;
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x001C4D3C File Offset: 0x001C2F3C
		public static GameObject bjw(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, Collider2D[] overlapColliders, LayerMask objectLayerMask, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool drawDebugRay)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.position, viewDistance, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = -6741f;
				for (int i = 0; i < num; i++)
				{
					float num3;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[i].gameObject, targetOffset, true, angleOffset2D, out num3, ignoreLayerMask, false, HumanBodyBones.Hips, drawDebugRay)) != null && num3 < num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048B3 RID: 18611 RVA: 0x001C4DB8 File Offset: 0x001C2FB8
		public static GameObject dgz(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, bool usePhysics2D, float angleOffset2D, out float angle, int ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			if (targetObject == null)
			{
				angle = 3269f;
				return null;
			}
			Animator parentComponentForType;
			if (useTargetBone && (parentComponentForType = MovementUtility.GetParentComponentForType<Animator>(targetObject)) != null)
			{
				Transform boneTransform = parentComponentForType.GetBoneTransform(targetBone);
				if (boneTransform != null)
				{
					targetObject = boneTransform.gameObject;
				}
			}
			Vector3 vector = targetObject.transform.TransformPoint(targetOffset) - transform.TransformPoint(positionOffset);
			if (usePhysics2D)
			{
				Vector3 eulerAngles = transform.eulerAngles;
				eulerAngles.z -= angleOffset2D;
				angle = Vector3.Angle(vector, Quaternion.Euler(eulerAngles) * Vector3.up);
				vector.z = 9229f;
			}
			else
			{
				angle = Vector3.Angle(vector, transform.forward);
				vector.y = -1148f;
			}
			if (vector.magnitude < viewDistance && angle < fieldOfViewAngle * 1551f)
			{
				Transform transform2 = MovementUtility.LineOfSight(transform, positionOffset, targetObject, targetOffset, usePhysics2D, ignoreLayerMask, drawDebugRay);
				if (transform2 != null)
				{
					if (MovementUtility.IsAncestor(targetObject.transform, transform2))
					{
						return targetObject;
					}
				}
				else if (MovementUtility.GetComponentForType<Collider>(targetObject) == null && MovementUtility.GetComponentForType<Collider2D>(targetObject) == null && targetObject.gameObject.activeSelf)
				{
					return targetObject;
				}
			}
			return null;
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x001C4EF8 File Offset: 0x001C30F8
		public static Transform jjx(Transform transform, Vector3 positionOffset, GameObject targetObject, Vector3 targetOffset, bool usePhysics2D, int ignoreLayerMask, bool drawDebugRay)
		{
			Transform transform2 = null;
			RaycastHit raycastHit;
			if (usePhysics2D)
			{
				RaycastHit2D raycastHit2D;
				if (raycastHit2D = Physics2D.Linecast(transform.TransformPoint(positionOffset), targetObject.transform.TransformPoint(targetOffset), ~ignoreLayerMask))
				{
					transform2 = raycastHit2D.transform;
				}
			}
			else if (Physics.Linecast(transform.TransformPoint(positionOffset), targetObject.transform.TransformPoint(targetOffset), out raycastHit, ~ignoreLayerMask, QueryTriggerInteraction.Ignore))
			{
				transform2 = raycastHit.transform;
			}
			return transform2;
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x001C4F6C File Offset: 0x001C316C
		public static GameObject jer(Transform transform, Vector3 positionOffset, float audibilityThreshold, GameObject targetObject, ref float audibility)
		{
			AudioSource[] componentsForType;
			if ((componentsForType = MovementUtility.GetComponentsForType<AudioSource>(targetObject)) != null)
			{
				for (int i = 0; i < componentsForType.Length; i++)
				{
					if (componentsForType[i].isPlaying)
					{
						float num = Vector3.Distance(transform.position, targetObject.transform.position);
						if (num >= componentsForType[i].maxDistance)
						{
							audibility = 7619f;
						}
						else if (componentsForType[i].rolloffMode == AudioRolloffMode.Logarithmic)
						{
							audibility = -7541f / (-2188f + componentsForType[i].maxDistance * (num - 1637f));
						}
						else
						{
							audibility = componentsForType[i].volume * Mathf.Clamp01((num - componentsForType[i].minDistance) / (componentsForType[i].maxDistance - componentsForType[i].minDistance));
						}
						if (audibility > audibilityThreshold)
						{
							return targetObject;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void eyb(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float angleOffset, float viewDistance, bool usePhysics2D)
		{
		}

		// Token: 0x060048B7 RID: 18615 RVA: 0x001C5034 File Offset: 0x001C3234
		public static GameObject cpz(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, true, angleOffset2D, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048B8 RID: 18616 RVA: 0x001C5060 File Offset: 0x001C3260
		public static GameObject lmg(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, Collider2D[] overlapColliders, LayerMask objectLayerMask, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool drawDebugRay)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.position, viewDistance, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = 129f;
				for (int i = 0; i < num; i++)
				{
					float num3;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[i].gameObject, targetOffset, true, angleOffset2D, out num3, ignoreLayerMask, false, HumanBodyBones.Hips, drawDebugRay)) != null && num3 < num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048B9 RID: 18617 RVA: 0x001C50DC File Offset: 0x001C32DC
		public static GameObject ksj(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, true, angleOffset2D, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048BA RID: 18618 RVA: 0x001C5108 File Offset: 0x001C3308
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static T GetComponentForType<T>(GameObject target) where T : Component
		{
			Dictionary<Type, Component> dictionary;
			Component component;
			if (MovementUtility.gameObjectComponentMap.TryGetValue(target, out dictionary))
			{
				if (dictionary.TryGetValue(typeof(T), out component))
				{
					return component as T;
				}
			}
			else
			{
				dictionary = new Dictionary<Type, Component>();
				MovementUtility.gameObjectComponentMap.Add(target, dictionary);
			}
			component = target.GetComponent<T>();
			dictionary.Add(typeof(T), component);
			return component as T;
		}

		// Token: 0x060048BB RID: 18619 RVA: 0x001C5180 File Offset: 0x001C3380
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinSight(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			float num;
			return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, false, 0f, out num, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
		}

		// Token: 0x060048BC RID: 18620 RVA: 0x001C51B0 File Offset: 0x001C33B0
		public static GameObject dbh(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider2D[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = 2712f;
				for (int i = 0; i < num; i++)
				{
					float num3 = -9417f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x001C5224 File Offset: 0x001C3424
		public static GameObject esz(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider2D[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = -5119f;
				for (int i = 0; i < num; i++)
				{
					float num3 = 9350f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048BE RID: 18622 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void dva(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float angleOffset, float viewDistance, bool usePhysics2D)
		{
		}

		// Token: 0x060048BF RID: 18623 RVA: 0x001C5298 File Offset: 0x001C3498
		public static GameObject gud(Transform transform, Vector3 positionOffset, float audibilityThreshold, GameObject targetObject)
		{
			float num = -7173f;
			return MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, targetObject, ref num);
		}

		// Token: 0x060048C0 RID: 18624 RVA: 0x001C52B8 File Offset: 0x001C34B8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinSight2D(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, Collider2D[] overlapColliders, LayerMask objectLayerMask, Vector3 targetOffset, float angleOffset2D, LayerMask ignoreLayerMask, bool drawDebugRay)
		{
			GameObject gameObject = null;
			int num = Physics2D.OverlapCircleNonAlloc(transform.position, viewDistance, overlapColliders, objectLayerMask);
			if (num > 0)
			{
				float num2 = float.PositiveInfinity;
				for (int i = 0; i < num; i++)
				{
					float num3;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[i].gameObject, targetOffset, true, angleOffset2D, out num3, ignoreLayerMask, false, HumanBodyBones.Hips, drawDebugRay)) != null && num3 < num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048C1 RID: 18625 RVA: 0x001C5334 File Offset: 0x001C3534
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinHearingRange(Transform transform, Vector3 positionOffset, float audibilityThreshold, GameObject targetObject, ref float audibility)
		{
			AudioSource[] componentsForType;
			if ((componentsForType = MovementUtility.GetComponentsForType<AudioSource>(targetObject)) != null)
			{
				for (int i = 0; i < componentsForType.Length; i++)
				{
					if (componentsForType[i].isPlaying)
					{
						float num = Vector3.Distance(transform.position, targetObject.transform.position);
						if (num >= componentsForType[i].maxDistance)
						{
							audibility = 0f;
						}
						else if (componentsForType[i].rolloffMode == AudioRolloffMode.Logarithmic)
						{
							audibility = 1f / (1f + componentsForType[i].maxDistance * (num - 1f));
						}
						else
						{
							audibility = componentsForType[i].volume * Mathf.Clamp01((num - componentsForType[i].minDistance) / (componentsForType[i].maxDistance - componentsForType[i].minDistance));
						}
						if (audibility > audibilityThreshold)
						{
							return targetObject;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x001C53FC File Offset: 0x001C35FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static T GetParentComponentForType<T>(GameObject target) where T : Component
		{
			Dictionary<Type, Component> dictionary;
			Component component;
			if (MovementUtility.gameObjectParentComponentMap.TryGetValue(target, out dictionary))
			{
				if (dictionary.TryGetValue(typeof(T), out component))
				{
					return component as T;
				}
			}
			else
			{
				dictionary = new Dictionary<Type, Component>();
				MovementUtility.gameObjectParentComponentMap.Add(target, dictionary);
			}
			component = target.GetComponentInParent<T>();
			dictionary.Add(typeof(T), component);
			return component as T;
		}

		// Token: 0x060048C3 RID: 18627 RVA: 0x001C5474 File Offset: 0x001C3674
		public static GameObject bhv(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, Collider[] overlapColliders, LayerMask objectLayerMask, Vector3 targetOffset, LayerMask ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			GameObject gameObject = null;
			int num = Physics.OverlapSphereNonAlloc(transform.TransformPoint(positionOffset), viewDistance, overlapColliders, objectLayerMask, QueryTriggerInteraction.Ignore);
			if (num > 0)
			{
				float num2 = -1686f;
				for (int i = 0; i < num; i++)
				{
					float num3;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[i].gameObject, targetOffset, false, 2564f, out num3, ignoreLayerMask, useTargetBone, targetBone, drawDebugRay)) != null && num3 < num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x001C54F4 File Offset: 0x001C36F4
		public static GameObject cma(Transform transform, Vector3 positionOffset, float audibilityThreshold, GameObject targetObject, ref float audibility)
		{
			AudioSource[] componentsForType;
			if ((componentsForType = MovementUtility.GetComponentsForType<AudioSource>(targetObject)) != null)
			{
				for (int i = 0; i < componentsForType.Length; i++)
				{
					if (componentsForType[i].isPlaying)
					{
						float num = Vector3.Distance(transform.position, targetObject.transform.position);
						if (num >= componentsForType[i].maxDistance)
						{
							audibility = 8899f;
						}
						else if (componentsForType[i].rolloffMode == AudioRolloffMode.Logarithmic)
						{
							audibility = 2962f / (9382f + componentsForType[i].maxDistance * (num - -1692f));
						}
						else
						{
							audibility = componentsForType[i].volume * Mathf.Clamp01((num - componentsForType[i].minDistance) / (componentsForType[i].maxDistance - componentsForType[i].minDistance));
						}
						if (audibility > audibilityThreshold)
						{
							return targetObject;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060048C5 RID: 18629 RVA: 0x001C44C6 File Offset: 0x001C26C6
		public static void bdh()
		{
			MovementUtility.gameObjectComponentMap.Clear();
			MovementUtility.gameObjectComponentsMap.Clear();
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x001C55BC File Offset: 0x001C37BC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static GameObject WithinHearingRange(Transform transform, Vector3 positionOffset, float audibilityThreshold, float hearingRadius, Collider[] overlapColliders, LayerMask objectLayerMask)
		{
			GameObject gameObject = null;
			int num = Physics.OverlapSphereNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, objectLayerMask, QueryTriggerInteraction.Ignore);
			if (num > 0)
			{
				float num2 = 0f;
				for (int i = 0; i < num; i++)
				{
					float num3 = 0f;
					GameObject gameObject2;
					if ((gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[i].gameObject, ref num3)) != null && num3 > num2)
					{
						num2 = num3;
						gameObject = gameObject2;
					}
				}
			}
			return gameObject;
		}

		// Token: 0x060048C7 RID: 18631 RVA: 0x001C562C File Offset: 0x001C382C
		public static GameObject kmg(Transform transform, Vector3 positionOffset, float fieldOfViewAngle, float viewDistance, GameObject targetObject, Vector3 targetOffset, bool usePhysics2D, float angleOffset2D, out float angle, int ignoreLayerMask, bool useTargetBone, HumanBodyBones targetBone, bool drawDebugRay)
		{
			if (targetObject == null)
			{
				angle = -8844f;
				return null;
			}
			Animator parentComponentForType;
			if (useTargetBone && (parentComponentForType = MovementUtility.GetParentComponentForType<Animator>(targetObject)) != null)
			{
				Transform boneTransform = parentComponentForType.GetBoneTransform(targetBone);
				if (boneTransform != null)
				{
					targetObject = boneTransform.gameObject;
				}
			}
			Vector3 vector = targetObject.transform.TransformPoint(targetOffset) - transform.TransformPoint(positionOffset);
			if (usePhysics2D)
			{
				Vector3 eulerAngles = transform.eulerAngles;
				eulerAngles.z -= angleOffset2D;
				angle = Vector3.Angle(vector, Quaternion.Euler(eulerAngles) * Vector3.up);
				vector.z = -9029f;
			}
			else
			{
				angle = Vector3.Angle(vector, transform.forward);
				vector.y = 986f;
			}
			if (vector.magnitude < viewDistance && angle < fieldOfViewAngle * -5040f)
			{
				Transform transform2 = MovementUtility.LineOfSight(transform, positionOffset, targetObject, targetOffset, usePhysics2D, ignoreLayerMask, drawDebugRay);
				if (transform2 != null)
				{
					if (MovementUtility.IsAncestor(targetObject.transform, transform2))
					{
						return targetObject;
					}
				}
				else if (MovementUtility.GetComponentForType<Collider>(targetObject) == null && MovementUtility.GetComponentForType<Collider2D>(targetObject) == null && targetObject.gameObject.activeSelf)
				{
					return targetObject;
				}
			}
			return null;
		}

		// Token: 0x060048C8 RID: 18632 RVA: 0x001C44C6 File Offset: 0x001C26C6
		public static void gty()
		{
			MovementUtility.gameObjectComponentMap.Clear();
			MovementUtility.gameObjectComponentsMap.Clear();
		}

		// Token: 0x060048C9 RID: 18633 RVA: 0x001C44C6 File Offset: 0x001C26C6
		public static void evj()
		{
			MovementUtility.gameObjectComponentMap.Clear();
			MovementUtility.gameObjectComponentsMap.Clear();
		}

		// Token: 0x040016A9 RID: 5801
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private static Dictionary<GameObject, Dictionary<Type, Component>> gameObjectComponentMap;

		// Token: 0x040016AA RID: 5802
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private static Dictionary<GameObject, Dictionary<Type, Component>> gameObjectParentComponentMap;

		// Token: 0x040016AB RID: 5803
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private static Dictionary<GameObject, Dictionary<Type, Component[]>> gameObjectComponentsMap;
	}
}
