using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000487 RID: 1159
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the look at weight. Returns success immediately after.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetLookAtWeight : Action
	{
		// Token: 0x060047C7 RID: 18375 RVA: 0x001C1DF8 File Offset: 0x001BFFF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			if (!this.weightSet)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060047C8 RID: 18376 RVA: 0x001C1E1F File Offset: 0x001C001F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.weight = 0f;
			this.bodyWeight = 0f;
			this.headWeight = 1f;
			this.eyesWeight = 0f;
			this.clampWeight = 0.5f;
		}

		// Token: 0x060047C9 RID: 18377 RVA: 0x001C1E5D File Offset: 0x001C005D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.animator = base.GetComponent<Animator>();
			this.weightSet = false;
		}

		// Token: 0x060047CB RID: 18379 RVA: 0x001C1E90 File Offset: 0x001C0090
		public virtual void bmv()
		{
			this.weight = -9695f;
			this.bodyWeight = 7217f;
			this.headWeight = -3344f;
			this.eyesWeight = 9392f;
			this.clampWeight = -2808f;
		}

		// Token: 0x060047CC RID: 18380 RVA: 0x001C1ECE File Offset: 0x001C00CE
		public virtual void iku()
		{
			this.weight = -3258f;
			this.bodyWeight = 6499f;
			this.headWeight = 7892f;
			this.eyesWeight = -3060f;
			this.clampWeight = 9801f;
		}

		// Token: 0x060047CD RID: 18381 RVA: 0x001C1F0C File Offset: 0x001C010C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAnimatorIK()
		{
			if (this.animator == null)
			{
				return;
			}
			this.animator.SetLookAtWeight(this.weight.Value, this.bodyWeight, this.headWeight, this.eyesWeight, this.clampWeight);
			this.weightSet = true;
		}

		// Token: 0x0400164D RID: 5709
		[Tooltip("(0-1) the global weight of the LookAt, multiplier for other parameters.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat weight;

		// Token: 0x0400164E RID: 5710
		[Tooltip("(0-1) determines how much the body is involved in the LookAt.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float bodyWeight;

		// Token: 0x0400164F RID: 5711
		[Tooltip("(0-1) determines how much the head is involved in the LookAt.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float headWeight = 1f;

		// Token: 0x04001650 RID: 5712
		[Tooltip("(0-1) determines how much the eyes are involved in the LookAt.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float eyesWeight;

		// Token: 0x04001651 RID: 5713
		[Tooltip("(0-1) 0.0 means the character is completely unrestrained in motion, 1.0 means he's completely clamped (look at becomes impossible), and 0.5 means he'll be able to move on half of the possible range (180 degrees).")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float clampWeight = 0.5f;

		// Token: 0x04001652 RID: 5714
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001653 RID: 5715
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool weightSet;
	}
}
