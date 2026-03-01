using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200048C RID: 1164
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Stops the animator playback mode. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StopPlayback : Action
	{
		// Token: 0x060047F9 RID: 18425 RVA: 0x001C2628 File Offset: 0x001C0828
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

		// Token: 0x060047FA RID: 18426 RVA: 0x001C2668 File Offset: 0x001C0868
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.StopPlayback();
			return TaskStatus.Success;
		}

		// Token: 0x060047FB RID: 18427 RVA: 0x001C2690 File Offset: 0x001C0890
		public virtual void lxi()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060047FC RID: 18428 RVA: 0x001C269C File Offset: 0x001C089C
		public virtual void myc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047FD RID: 18429 RVA: 0x001C2690 File Offset: 0x001C0890
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060047FE RID: 18430 RVA: 0x001C26DC File Offset: 0x001C08DC
		public virtual TaskStatus eu()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yno());
				return TaskStatus.Failure;
			}
			this.animator.StopPlayback();
			return TaskStatus.Success;
		}

		// Token: 0x060047FF RID: 18431 RVA: 0x001C2690 File Offset: 0x001C0890
		public virtual void mxj()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001663 RID: 5731
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001664 RID: 5732
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001665 RID: 5733
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
