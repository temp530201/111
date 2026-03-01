using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200048E RID: 1166
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Waits for the Animator to reach the specified state.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class WaitForState : Action
	{
		// Token: 0x0600480D RID: 18445 RVA: 0x001C2888 File Offset: 0x001C0A88
		public virtual void mtm()
		{
			this.targetGameObject = null;
			this.stateName = a.ynr();
			this.layer = -1;
		}

		// Token: 0x0600480E RID: 18446 RVA: 0x001C28B0 File Offset: 0x001C0AB0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
				if (!this.animator.HasState(this.layer.Value, this.stateHash))
				{
					Debug.LogError(a.yns() + this.stateName.Value + a.ynt() + this.layer.Value.ToString());
				}
			}
		}

		// Token: 0x0600480F RID: 18447 RVA: 0x001C2940 File Offset: 0x001C0B40
		public virtual void se()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
				if (!this.animator.HasState(this.layer.Value, this.stateHash))
				{
					Debug.LogError(a.ynu() + this.stateName.Value + a.ynv() + this.layer.Value.ToString());
				}
			}
		}

		// Token: 0x06004810 RID: 18448 RVA: 0x001C29D0 File Offset: 0x001C0BD0
		public virtual void ixb()
		{
			this.targetGameObject = null;
			this.stateName = a.ynw();
			this.layer = -1;
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x001C2A0C File Offset: 0x001C0C0C
		public virtual TaskStatus gmz()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynx());
				return TaskStatus.Failure;
			}
			if (this.animator.GetCurrentAnimatorStateInfo(this.layer.Value).shortNameHash == this.stateHash)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x001C2A5C File Offset: 0x001C0C5C
		public virtual void fq()
		{
			this.stateHash = Animator.StringToHash(this.stateName.Value);
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x001C2A74 File Offset: 0x001C0C74
		public virtual TaskStatus bke()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yny());
				return TaskStatus.Failure;
			}
			if (this.animator.GetCurrentAnimatorStateInfo(this.layer.Value).shortNameHash == this.stateHash)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x001C2A5C File Offset: 0x001C0C5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.stateHash = Animator.StringToHash(this.stateName.Value);
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x001C2AC4 File Offset: 0x001C0CC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			if (this.animator.GetCurrentAnimatorStateInfo(this.layer.Value).shortNameHash == this.stateHash)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x001C2B14 File Offset: 0x001C0D14
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stateName = a.s();
			this.layer = -1;
		}

		// Token: 0x04001669 RID: 5737
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400166A RID: 5738
		[Tooltip("The name of the state")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString stateName;

		// Token: 0x0400166B RID: 5739
		[Tooltip("The layer where the state is")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt layer = -1;

		// Token: 0x0400166C RID: 5740
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400166D RID: 5741
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;

		// Token: 0x0400166E RID: 5742
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int stateHash;
	}
}
