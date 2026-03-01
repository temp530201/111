using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200046E RID: 1134
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Stores if root motion is applied. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetApplyRootMotion : Action
	{
		// Token: 0x060046A9 RID: 18089 RVA: 0x001BF334 File Offset: 0x001BD534
		public virtual TaskStatus cyf()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykm());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.applyRootMotion;
			return TaskStatus.Success;
		}

		// Token: 0x060046AA RID: 18090 RVA: 0x001BF367 File Offset: 0x001BD567
		public virtual TaskStatus mzu()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykn());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.applyRootMotion;
			return TaskStatus.Success;
		}

		// Token: 0x060046AB RID: 18091 RVA: 0x001BF39C File Offset: 0x001BD59C
		public virtual void ddm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046AC RID: 18092 RVA: 0x001BF3DC File Offset: 0x001BD5DC
		public virtual TaskStatus bq()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yko());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.applyRootMotion;
			return TaskStatus.Success;
		}

		// Token: 0x060046AD RID: 18093 RVA: 0x001BF40F File Offset: 0x001BD60F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x060046AF RID: 18095 RVA: 0x001BF424 File Offset: 0x001BD624
		public virtual void erh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046B0 RID: 18096 RVA: 0x001BF464 File Offset: 0x001BD664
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

		// Token: 0x060046B1 RID: 18097 RVA: 0x001BF4A4 File Offset: 0x001BD6A4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.applyRootMotion;
			return TaskStatus.Success;
		}

		// Token: 0x060046B2 RID: 18098 RVA: 0x001BF4D7 File Offset: 0x001BD6D7
		public virtual TaskStatus gzw()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykp());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.applyRootMotion;
			return TaskStatus.Success;
		}

		// Token: 0x060046B3 RID: 18099 RVA: 0x001BF50C File Offset: 0x001BD70C
		public virtual void nyd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040015D5 RID: 5589
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015D6 RID: 5590
		[Tooltip("Is root motion applied?")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x040015D7 RID: 5591
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x040015D8 RID: 5592
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
