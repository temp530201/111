using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200046D RID: 1133
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Creates a dynamic transition between the current state and the destination state. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CrossFade : Action
	{
		// Token: 0x0600469F RID: 18079 RVA: 0x001BF0B4 File Offset: 0x001BD2B4
		public virtual void kwr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046A0 RID: 18080 RVA: 0x001BF0F4 File Offset: 0x001BD2F4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.CrossFade(this.stateName.Value, this.transitionDuration.Value, this.layer, this.normalizedTime);
			return TaskStatus.Success;
		}

		// Token: 0x060046A1 RID: 18081 RVA: 0x001BF14C File Offset: 0x001BD34C
		public virtual void fjt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046A2 RID: 18082 RVA: 0x001BF18C File Offset: 0x001BD38C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stateName = a.s();
			this.transitionDuration = 0f;
			this.layer = -1;
			this.normalizedTime = float.NegativeInfinity;
		}

		// Token: 0x060046A3 RID: 18083 RVA: 0x001BF1C8 File Offset: 0x001BD3C8
		public virtual TaskStatus nwe()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykk());
				return TaskStatus.Failure;
			}
			this.animator.CrossFade(this.stateName.Value, this.transitionDuration.Value, this.layer, this.normalizedTime);
			return TaskStatus.Success;
		}

		// Token: 0x060046A5 RID: 18085 RVA: 0x001BF238 File Offset: 0x001BD438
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

		// Token: 0x060046A6 RID: 18086 RVA: 0x001BF278 File Offset: 0x001BD478
		public virtual void flg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046A7 RID: 18087 RVA: 0x001BF2B8 File Offset: 0x001BD4B8
		public virtual void dtk()
		{
			this.targetGameObject = null;
			this.stateName = a.ykl();
			this.transitionDuration = -5712f;
			this.layer = -1;
			this.normalizedTime = 6235f;
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x001BF2F4 File Offset: 0x001BD4F4
		public virtual void bid()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040015CE RID: 5582
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015CF RID: 5583
		[Tooltip("The name of the state")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString stateName;

		// Token: 0x040015D0 RID: 5584
		[Tooltip("The duration of the transition. Value is in source state normalized time")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat transitionDuration;

		// Token: 0x040015D1 RID: 5585
		[Tooltip("The layer where the state is")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int layer = -1;

		// Token: 0x040015D2 RID: 5586
		[Tooltip("The normalized time at which the state will play")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float normalizedTime = float.NegativeInfinity;

		// Token: 0x040015D3 RID: 5587
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x040015D4 RID: 5588
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
