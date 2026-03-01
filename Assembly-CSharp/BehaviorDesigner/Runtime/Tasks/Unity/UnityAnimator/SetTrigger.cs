using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000489 RID: 1161
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets a trigger parameter to active or inactive. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetTrigger : Action
	{
		// Token: 0x060047DA RID: 18394 RVA: 0x001C217C File Offset: 0x001C037C
		public virtual void uh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047DB RID: 18395 RVA: 0x001C21BC File Offset: 0x001C03BC
		public virtual TaskStatus khf()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yne());
				return TaskStatus.Failure;
			}
			this.animator.SetTrigger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047DD RID: 18397 RVA: 0x001C21EF File Offset: 0x001C03EF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.SetTrigger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047DE RID: 18398 RVA: 0x001C2224 File Offset: 0x001C0424
		public virtual void fqc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047DF RID: 18399 RVA: 0x001C2264 File Offset: 0x001C0464
		public virtual void mri()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ynf();
		}

		// Token: 0x060047E0 RID: 18400 RVA: 0x001C227D File Offset: 0x001C047D
		public virtual TaskStatus jak()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yng());
				return TaskStatus.Failure;
			}
			this.animator.SetTrigger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047E1 RID: 18401 RVA: 0x001C22B0 File Offset: 0x001C04B0
		public virtual TaskStatus fnm()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynh());
				return TaskStatus.Failure;
			}
			this.animator.SetTrigger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047E2 RID: 18402 RVA: 0x001C22E3 File Offset: 0x001C04E3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x001C22FC File Offset: 0x001C04FC
		public virtual void gnn()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yni();
		}

		// Token: 0x060047E4 RID: 18404 RVA: 0x001C2318 File Offset: 0x001C0518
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

		// Token: 0x04001658 RID: 5720
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001659 RID: 5721
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x0400165A RID: 5722
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400165B RID: 5723
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
