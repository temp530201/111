using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200047E RID: 1150
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets if root motion is applied. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetApplyRootMotion : Action
	{
		// Token: 0x06004740 RID: 18240 RVA: 0x001C0E3E File Offset: 0x001BF03E
		public virtual void ddl()
		{
			this.targetGameObject = null;
			this.rootMotion = false;
		}

		// Token: 0x06004741 RID: 18241 RVA: 0x001C0E53 File Offset: 0x001BF053
		public virtual TaskStatus isv()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymg());
				return TaskStatus.Failure;
			}
			this.animator.applyRootMotion = this.rootMotion.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004742 RID: 18242 RVA: 0x001C0E86 File Offset: 0x001BF086
		public virtual TaskStatus bft()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymh());
				return TaskStatus.Failure;
			}
			this.animator.applyRootMotion = this.rootMotion.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004743 RID: 18243 RVA: 0x001C0EB9 File Offset: 0x001BF0B9
		public virtual TaskStatus kya()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymi());
				return TaskStatus.Failure;
			}
			this.animator.applyRootMotion = this.rootMotion.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004744 RID: 18244 RVA: 0x001C0E3E File Offset: 0x001BF03E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rootMotion = false;
		}

		// Token: 0x06004745 RID: 18245 RVA: 0x001C0EEC File Offset: 0x001BF0EC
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

		// Token: 0x06004746 RID: 18246 RVA: 0x001C0F2C File Offset: 0x001BF12C
		public virtual void meu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004747 RID: 18247 RVA: 0x001C0F6C File Offset: 0x001BF16C
		public virtual void nbt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004749 RID: 18249 RVA: 0x001C0E3E File Offset: 0x001BF03E
		public virtual void fjz()
		{
			this.targetGameObject = null;
			this.rootMotion = false;
		}

		// Token: 0x0600474A RID: 18250 RVA: 0x001C0FAC File Offset: 0x001BF1AC
		public virtual TaskStatus ham()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymj());
				return TaskStatus.Failure;
			}
			this.animator.applyRootMotion = this.rootMotion.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600474B RID: 18251 RVA: 0x001C0FDF File Offset: 0x001BF1DF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.applyRootMotion = this.rootMotion.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600474C RID: 18252 RVA: 0x001C1014 File Offset: 0x001BF214
		public virtual void kjs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001620 RID: 5664
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001621 RID: 5665
		[Tooltip("Is root motion applied?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool rootMotion;

		// Token: 0x04001622 RID: 5666
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001623 RID: 5667
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
