using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200048A RID: 1162
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the animator in playback mode.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StartPlayback : Action
	{
		// Token: 0x060047E5 RID: 18405 RVA: 0x001C2358 File Offset: 0x001C0558
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.StartPlayback();
			return TaskStatus.Success;
		}

		// Token: 0x060047E6 RID: 18406 RVA: 0x001C2380 File Offset: 0x001C0580
		public virtual void meo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047E7 RID: 18407 RVA: 0x001C23C0 File Offset: 0x001C05C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060047E9 RID: 18409 RVA: 0x001C23CC File Offset: 0x001C05CC
		public virtual void mmy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047EA RID: 18410 RVA: 0x001C240C File Offset: 0x001C060C
		public virtual TaskStatus dbz()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynj());
				return TaskStatus.Failure;
			}
			this.animator.StartPlayback();
			return TaskStatus.Success;
		}

		// Token: 0x060047EB RID: 18411 RVA: 0x001C23C0 File Offset: 0x001C05C0
		public virtual void ndy()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060047EC RID: 18412 RVA: 0x001C2434 File Offset: 0x001C0634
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

		// Token: 0x060047ED RID: 18413 RVA: 0x001C2474 File Offset: 0x001C0674
		public virtual TaskStatus qr()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynk());
				return TaskStatus.Failure;
			}
			this.animator.StartPlayback();
			return TaskStatus.Success;
		}

		// Token: 0x0400165C RID: 5724
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400165D RID: 5725
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400165E RID: 5726
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
