using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000492 RID: 1170
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Stores the animate physics value. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAnimatePhysics : Action
	{
		// Token: 0x06004839 RID: 18489 RVA: 0x001C336D File Offset: 0x001C156D
		public virtual TaskStatus kqd()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yon());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animation.animatePhysics;
			return TaskStatus.Success;
		}

		// Token: 0x0600483A RID: 18490 RVA: 0x001C33A0 File Offset: 0x001C15A0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animation.animatePhysics;
			return TaskStatus.Success;
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x001C33D3 File Offset: 0x001C15D3
		public virtual void myr()
		{
			this.targetGameObject = null;
			this.storeValue.Value = false;
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x001C33E8 File Offset: 0x001C15E8
		public virtual void ofq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x001C3428 File Offset: 0x001C1628
		public virtual void dsy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x001C3468 File Offset: 0x001C1668
		public virtual TaskStatus knc()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yoo());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animation.animatePhysics;
			return TaskStatus.Success;
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x001C349C File Offset: 0x001C169C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x001C33D3 File Offset: 0x001C15D3
		public virtual void goe()
		{
			this.targetGameObject = null;
			this.storeValue.Value = false;
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x001C33D3 File Offset: 0x001C15D3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue.Value = false;
		}

		// Token: 0x04001683 RID: 5763
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001684 RID: 5764
		[Tooltip("Are the if animations are executed in the physics loop?")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x04001685 RID: 5765
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x04001686 RID: 5766
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
