using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000479 RID: 1145
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Returns success if the specified AnimatorController layer in a transition.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsInTransition : Conditional
	{
		// Token: 0x06004712 RID: 18194 RVA: 0x001C058E File Offset: 0x001BE78E
		public virtual TaskStatus edx()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yls());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsInTransition(this.index.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004713 RID: 18195 RVA: 0x001C05C5 File Offset: 0x001BE7C5
		public virtual TaskStatus lpj()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylt());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsInTransition(this.index.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004714 RID: 18196 RVA: 0x001C05FC File Offset: 0x001BE7FC
		public virtual TaskStatus ckk()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylu());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsInTransition(this.index.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004716 RID: 18198 RVA: 0x001C0633 File Offset: 0x001BE833
		public virtual void eyh()
		{
			this.targetGameObject = null;
			this.index = 0;
		}

		// Token: 0x06004717 RID: 18199 RVA: 0x001C0648 File Offset: 0x001BE848
		public virtual void els()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004718 RID: 18200 RVA: 0x001C0633 File Offset: 0x001BE833
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
		}

		// Token: 0x06004719 RID: 18201 RVA: 0x001C0688 File Offset: 0x001BE888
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

		// Token: 0x0600471A RID: 18202 RVA: 0x001C06C8 File Offset: 0x001BE8C8
		public virtual TaskStatus bee()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylv());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsInTransition(this.index.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x001C0700 File Offset: 0x001BE900
		public virtual void fay()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x001C0633 File Offset: 0x001BE833
		public virtual void fgz()
		{
			this.targetGameObject = null;
			this.index = 0;
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x001C0740 File Offset: 0x001BE940
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsInTransition(this.index.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x001C0633 File Offset: 0x001BE833
		public virtual void jod()
		{
			this.targetGameObject = null;
			this.index = 0;
		}

		// Token: 0x04001603 RID: 5635
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001604 RID: 5636
		[Tooltip("The layer's index")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt index;

		// Token: 0x04001605 RID: 5637
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001606 RID: 5638
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
