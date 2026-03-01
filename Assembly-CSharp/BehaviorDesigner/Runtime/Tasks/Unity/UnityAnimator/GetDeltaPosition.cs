using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000470 RID: 1136
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Gets the avatar delta position for the last evaluated frame. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetDeltaPosition : Action
	{
		// Token: 0x060046C1 RID: 18113 RVA: 0x001BF7BF File Offset: 0x001BD9BF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060046C2 RID: 18114 RVA: 0x001BF7BF File Offset: 0x001BD9BF
		public virtual void jpf()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060046C3 RID: 18115 RVA: 0x001BF7D8 File Offset: 0x001BD9D8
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

		// Token: 0x060046C4 RID: 18116 RVA: 0x001BF7BF File Offset: 0x001BD9BF
		public virtual void ib()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060046C6 RID: 18118 RVA: 0x001BF818 File Offset: 0x001BDA18
		public virtual void hbo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046C7 RID: 18119 RVA: 0x001BF858 File Offset: 0x001BDA58
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.deltaPosition;
			return TaskStatus.Success;
		}

		// Token: 0x060046C8 RID: 18120 RVA: 0x001BF88B File Offset: 0x001BDA8B
		public virtual TaskStatus bkb()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykx());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.deltaPosition;
			return TaskStatus.Success;
		}

		// Token: 0x040015DE RID: 5598
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015DF RID: 5599
		[Tooltip("The avatar delta position")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040015E0 RID: 5600
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x040015E1 RID: 5601
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
