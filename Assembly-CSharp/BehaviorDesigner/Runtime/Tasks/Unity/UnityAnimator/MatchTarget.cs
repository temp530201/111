using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200047C RID: 1148
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Automatically adjust the gameobject position and rotation so that the AvatarTarget reaches the matchPosition when the current state is at the specified progress. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MatchTarget : Action
	{
		// Token: 0x06004733 RID: 18227 RVA: 0x001C0B38 File Offset: 0x001BED38
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004734 RID: 18228 RVA: 0x001C0B78 File Offset: 0x001BED78
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.MatchTarget(this.matchPosition.Value, this.matchRotation.Value, this.targetBodyPart, new MatchTargetWeightMask(this.weightMaskPosition, this.weightMaskRotation), this.startNormalizedTime, this.targetNormalizedTime);
			return TaskStatus.Success;
		}

		// Token: 0x06004735 RID: 18229 RVA: 0x001C0BE4 File Offset: 0x001BEDE4
		public virtual void oia()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004737 RID: 18231 RVA: 0x001C0C38 File Offset: 0x001BEE38
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.matchPosition = Vector3.zero;
			this.matchRotation = Quaternion.identity;
			this.targetBodyPart = AvatarTarget.Root;
			this.weightMaskPosition = Vector3.zero;
			this.weightMaskRotation = 0f;
			this.startNormalizedTime = 0f;
			this.targetNormalizedTime = 1f;
		}

		// Token: 0x04001610 RID: 5648
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001611 RID: 5649
		[Tooltip("The position we want the body part to reach")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 matchPosition;

		// Token: 0x04001612 RID: 5650
		[Tooltip("The rotation in which we want the body part to be")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion matchRotation;

		// Token: 0x04001613 RID: 5651
		[Tooltip("The body part that is involved in the match")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public AvatarTarget targetBodyPart;

		// Token: 0x04001614 RID: 5652
		[Tooltip("Weights for matching position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Vector3 weightMaskPosition;

		// Token: 0x04001615 RID: 5653
		[Tooltip("Weights for matching rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float weightMaskRotation;

		// Token: 0x04001616 RID: 5654
		[Tooltip("Start time within the animation clip")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float startNormalizedTime;

		// Token: 0x04001617 RID: 5655
		[Tooltip("End time within the animation clip")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float targetNormalizedTime = 1f;

		// Token: 0x04001618 RID: 5656
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001619 RID: 5657
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
