using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200046F RID: 1135
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Stores the bool parameter on an animator. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetBoolParameter : Action
	{
		// Token: 0x060046B4 RID: 18100 RVA: 0x001BF54C File Offset: 0x001BD74C
		public virtual void otb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046B5 RID: 18101 RVA: 0x001BF58C File Offset: 0x001BD78C
		public virtual TaskStatus cvs()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykq());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetBool(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046B7 RID: 18103 RVA: 0x001BF5CA File Offset: 0x001BD7CA
		public virtual void vx()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ykr();
			this.storeValue = false;
		}

		// Token: 0x060046B8 RID: 18104 RVA: 0x001BF5F0 File Offset: 0x001BD7F0
		public virtual void gfo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046B9 RID: 18105 RVA: 0x001BF630 File Offset: 0x001BD830
		public virtual void os()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yks();
			this.storeValue = false;
		}

		// Token: 0x060046BA RID: 18106 RVA: 0x001BF655 File Offset: 0x001BD855
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetBool(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046BB RID: 18107 RVA: 0x001BF693 File Offset: 0x001BD893
		public virtual TaskStatus jpd()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykt());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetBool(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046BC RID: 18108 RVA: 0x001BF6D1 File Offset: 0x001BD8D1
		public virtual void cha()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yku();
			this.storeValue = false;
		}

		// Token: 0x060046BD RID: 18109 RVA: 0x001BF6F6 File Offset: 0x001BD8F6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
			this.storeValue = false;
		}

		// Token: 0x060046BE RID: 18110 RVA: 0x001BF71C File Offset: 0x001BD91C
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

		// Token: 0x060046BF RID: 18111 RVA: 0x001BF75C File Offset: 0x001BD95C
		public virtual void dtu()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ykv();
			this.storeValue = false;
		}

		// Token: 0x060046C0 RID: 18112 RVA: 0x001BF781 File Offset: 0x001BD981
		public virtual TaskStatus isi()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetBool(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040015D9 RID: 5593
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015DA RID: 5594
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x040015DB RID: 5595
		[Tooltip("The value of the bool parameter")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x040015DC RID: 5596
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x040015DD RID: 5597
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
