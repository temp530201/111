using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200047D RID: 1149
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Plays an animator state. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Play : Action
	{
		// Token: 0x06004738 RID: 18232 RVA: 0x001C0C9F File Offset: 0x001BEE9F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stateName = a.s();
			this.layer = -1;
			this.normalizedTime = float.NegativeInfinity;
		}

		// Token: 0x06004739 RID: 18233 RVA: 0x001C0CCA File Offset: 0x001BEECA
		public virtual void fjb()
		{
			this.targetGameObject = null;
			this.stateName = a.yme();
			this.layer = -1;
			this.normalizedTime = 8519f;
		}

		// Token: 0x0600473A RID: 18234 RVA: 0x001C0CF8 File Offset: 0x001BEEF8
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

		// Token: 0x0600473C RID: 18236 RVA: 0x001C0D54 File Offset: 0x001BEF54
		public virtual void jhn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600473D RID: 18237 RVA: 0x001C0D94 File Offset: 0x001BEF94
		public virtual void mjq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600473E RID: 18238 RVA: 0x001C0DD4 File Offset: 0x001BEFD4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.Play(this.stateName.Value, this.layer, this.normalizedTime);
			return TaskStatus.Success;
		}

		// Token: 0x0600473F RID: 18239 RVA: 0x001C0E13 File Offset: 0x001BF013
		public virtual void jkf()
		{
			this.targetGameObject = null;
			this.stateName = a.ymf();
			this.layer = -1;
			this.normalizedTime = 9000f;
		}

		// Token: 0x0400161A RID: 5658
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400161B RID: 5659
		[Tooltip("The name of the state")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString stateName;

		// Token: 0x0400161C RID: 5660
		[Tooltip("The layer where the state is")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int layer = -1;

		// Token: 0x0400161D RID: 5661
		[Tooltip("The normalized time at which the state will play")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float normalizedTime = float.NegativeInfinity;

		// Token: 0x0400161E RID: 5662
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400161F RID: 5663
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
