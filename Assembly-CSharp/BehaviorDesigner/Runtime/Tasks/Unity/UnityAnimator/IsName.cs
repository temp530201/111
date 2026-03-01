using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200047A RID: 1146
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Returns success if the specified name matches the name of the active state.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsName : Conditional
	{
		// Token: 0x0600471F RID: 18207 RVA: 0x001C0778 File Offset: 0x001BE978
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			if (!this.animator.GetCurrentAnimatorStateInfo(this.index.Value).IsName(this.name.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x001C07CD File Offset: 0x001BE9CD
		public virtual void kme()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.name = a.ylw();
		}

		// Token: 0x06004721 RID: 18209 RVA: 0x001C07F2 File Offset: 0x001BE9F2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.name = a.s();
		}

		// Token: 0x06004722 RID: 18210 RVA: 0x001C0818 File Offset: 0x001BEA18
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

		// Token: 0x06004724 RID: 18212 RVA: 0x001C0858 File Offset: 0x001BEA58
		public virtual TaskStatus ftu()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylx());
				return TaskStatus.Failure;
			}
			if (!this.animator.GetCurrentAnimatorStateInfo(this.index.Value).IsName(this.name.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001607 RID: 5639
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001608 RID: 5640
		[Tooltip("The layer's index")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt index;

		// Token: 0x04001609 RID: 5641
		[Tooltip("The state name to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString name;

		// Token: 0x0400160A RID: 5642
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400160B RID: 5643
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
