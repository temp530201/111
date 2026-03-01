using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200048B RID: 1163
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the animator in recording mode. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StartRecording : Action
	{
		// Token: 0x060047EE RID: 18414 RVA: 0x001C249C File Offset: 0x001C069C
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

		// Token: 0x060047F0 RID: 18416 RVA: 0x001C24DC File Offset: 0x001C06DC
		public virtual TaskStatus hep()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynl());
				return TaskStatus.Failure;
			}
			this.animator.StartRecording(this.frameCount);
			return TaskStatus.Success;
		}

		// Token: 0x060047F1 RID: 18417 RVA: 0x001C250C File Offset: 0x001C070C
		public virtual void hdz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047F2 RID: 18418 RVA: 0x001C254C File Offset: 0x001C074C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.StartRecording(this.frameCount);
			return TaskStatus.Success;
		}

		// Token: 0x060047F3 RID: 18419 RVA: 0x001C257A File Offset: 0x001C077A
		public virtual TaskStatus jhl()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynm());
				return TaskStatus.Failure;
			}
			this.animator.StartRecording(this.frameCount);
			return TaskStatus.Success;
		}

		// Token: 0x060047F4 RID: 18420 RVA: 0x001C25A8 File Offset: 0x001C07A8
		public virtual TaskStatus jic()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynn());
				return TaskStatus.Failure;
			}
			this.animator.StartRecording(this.frameCount);
			return TaskStatus.Success;
		}

		// Token: 0x060047F5 RID: 18421 RVA: 0x001C25D6 File Offset: 0x001C07D6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.frameCount = 0;
		}

		// Token: 0x060047F6 RID: 18422 RVA: 0x001C25E8 File Offset: 0x001C07E8
		public virtual void ekj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047F7 RID: 18423 RVA: 0x001C25D6 File Offset: 0x001C07D6
		public virtual void mtq()
		{
			this.targetGameObject = null;
			this.frameCount = 0;
		}

		// Token: 0x0400165F RID: 5727
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001660 RID: 5728
		[Tooltip("The number of frames (updates) that will be recorded")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int frameCount;

		// Token: 0x04001661 RID: 5729
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001662 RID: 5730
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
