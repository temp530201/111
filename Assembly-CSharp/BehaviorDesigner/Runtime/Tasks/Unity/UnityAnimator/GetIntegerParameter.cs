using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000474 RID: 1140
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Stores the integer parameter on an animator. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetIntegerParameter : Action
	{
		// Token: 0x060046E7 RID: 18151 RVA: 0x001BFE2C File Offset: 0x001BE02C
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

		// Token: 0x060046E8 RID: 18152 RVA: 0x001BFE6C File Offset: 0x001BE06C
		public virtual TaskStatus joj()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylh());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetInteger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046E9 RID: 18153 RVA: 0x001BFEAA File Offset: 0x001BE0AA
		public virtual void ddy()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yli();
			this.storeValue = 0;
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x001BFECF File Offset: 0x001BE0CF
		public virtual TaskStatus dnv()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetInteger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x001BFF0D File Offset: 0x001BE10D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
			this.storeValue = 0;
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x001BFF32 File Offset: 0x001BE132
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetInteger(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046EE RID: 18158 RVA: 0x001BFF70 File Offset: 0x001BE170
		public virtual void ipz()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ylk();
			this.storeValue = 0;
		}

		// Token: 0x040015EF RID: 5615
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015F0 RID: 5616
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x040015F1 RID: 5617
		[Tooltip("The value of the integer parameter")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeValue;

		// Token: 0x040015F2 RID: 5618
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x040015F3 RID: 5619
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
