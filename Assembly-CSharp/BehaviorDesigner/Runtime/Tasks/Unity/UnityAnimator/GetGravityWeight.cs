using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000473 RID: 1139
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Stores the current gravity weight based on current animations that are played. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetGravityWeight : Action
	{
		// Token: 0x060046DD RID: 18141 RVA: 0x001BFC88 File Offset: 0x001BDE88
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

		// Token: 0x060046DE RID: 18142 RVA: 0x001BFCC8 File Offset: 0x001BDEC8
		public virtual TaskStatus kel()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.gravityWeight;
			return TaskStatus.Success;
		}

		// Token: 0x060046DF RID: 18143 RVA: 0x001BFCFB File Offset: 0x001BDEFB
		public virtual void bgo()
		{
			this.targetGameObject = null;
			this.storeValue = -5540f;
		}

		// Token: 0x060046E1 RID: 18145 RVA: 0x001BFD14 File Offset: 0x001BDF14
		public virtual void ixz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046E2 RID: 18146 RVA: 0x001BFD54 File Offset: 0x001BDF54
		public virtual void eby()
		{
			this.targetGameObject = null;
			this.storeValue = 4994f;
		}

		// Token: 0x060046E3 RID: 18147 RVA: 0x001BFD6D File Offset: 0x001BDF6D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.gravityWeight;
			return TaskStatus.Success;
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x001BFDA0 File Offset: 0x001BDFA0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x060046E5 RID: 18149 RVA: 0x001BFDB9 File Offset: 0x001BDFB9
		public virtual TaskStatus cbd()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.gravityWeight;
			return TaskStatus.Success;
		}

		// Token: 0x060046E6 RID: 18150 RVA: 0x001BFDEC File Offset: 0x001BDFEC
		public virtual void bqy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040015EB RID: 5611
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015EC RID: 5612
		[Tooltip("The value of the gravity weight")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040015ED RID: 5613
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x040015EE RID: 5614
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
