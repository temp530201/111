using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200048D RID: 1165
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Stops animator record mode. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StopRecording : Action
	{
		// Token: 0x06004800 RID: 18432 RVA: 0x001C2704 File Offset: 0x001C0904
		public virtual void dxu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004801 RID: 18433 RVA: 0x001C2744 File Offset: 0x001C0944
		public virtual void dvq()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004802 RID: 18434 RVA: 0x001C274D File Offset: 0x001C094D
		public virtual TaskStatus hht()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynp());
				return TaskStatus.Failure;
			}
			this.animator.StopRecording();
			return TaskStatus.Success;
		}

		// Token: 0x06004804 RID: 18436 RVA: 0x001C2744 File Offset: 0x001C0944
		public virtual void lfz()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004805 RID: 18437 RVA: 0x001C2775 File Offset: 0x001C0975
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.StopRecording();
			return TaskStatus.Success;
		}

		// Token: 0x06004806 RID: 18438 RVA: 0x001C27A0 File Offset: 0x001C09A0
		public virtual void obr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004807 RID: 18439 RVA: 0x001C27E0 File Offset: 0x001C09E0
		public virtual void mtf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004808 RID: 18440 RVA: 0x001C2744 File Offset: 0x001C0944
		public virtual void hvm()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004809 RID: 18441 RVA: 0x001C2744 File Offset: 0x001C0944
		public virtual void hct()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600480A RID: 18442 RVA: 0x001C2820 File Offset: 0x001C0A20
		public virtual TaskStatus bmt()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ynq());
				return TaskStatus.Failure;
			}
			this.animator.StopRecording();
			return TaskStatus.Success;
		}

		// Token: 0x0600480B RID: 18443 RVA: 0x001C2848 File Offset: 0x001C0A48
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

		// Token: 0x0600480C RID: 18444 RVA: 0x001C2744 File Offset: 0x001C0944
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001666 RID: 5734
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001667 RID: 5735
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001668 RID: 5736
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
