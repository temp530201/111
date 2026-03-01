using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200047B RID: 1147
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Returns success if the specified parameter is controlled by an additional curve on an animation.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsParameterControlledByCurve : Conditional
	{
		// Token: 0x06004725 RID: 18213 RVA: 0x001C08AD File Offset: 0x001BEAAD
		public virtual void cej()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yly();
		}

		// Token: 0x06004726 RID: 18214 RVA: 0x001C08C6 File Offset: 0x001BEAC6
		public virtual TaskStatus gok()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ylz());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsParameterControlledByCurve(this.paramaterName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004727 RID: 18215 RVA: 0x001C0900 File Offset: 0x001BEB00
		public virtual void nnh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004729 RID: 18217 RVA: 0x001C0940 File Offset: 0x001BEB40
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsParameterControlledByCurve(this.paramaterName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x001C0978 File Offset: 0x001BEB78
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

		// Token: 0x0600472B RID: 18219 RVA: 0x001C09B8 File Offset: 0x001BEBB8
		public virtual void iud()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x001C09F8 File Offset: 0x001BEBF8
		public virtual void kzo()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yma();
		}

		// Token: 0x0600472D RID: 18221 RVA: 0x001C0A14 File Offset: 0x001BEC14
		public virtual void bty()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600472E RID: 18222 RVA: 0x001C0A54 File Offset: 0x001BEC54
		public virtual TaskStatus dt()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymb());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsParameterControlledByCurve(this.paramaterName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600472F RID: 18223 RVA: 0x001C0A8B File Offset: 0x001BEC8B
		public virtual TaskStatus ksr()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymc());
				return TaskStatus.Failure;
			}
			if (!this.animator.IsParameterControlledByCurve(this.paramaterName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004730 RID: 18224 RVA: 0x001C0AC4 File Offset: 0x001BECC4
		public virtual void hoj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004731 RID: 18225 RVA: 0x001C0B04 File Offset: 0x001BED04
		public virtual void jze()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymd();
		}

		// Token: 0x06004732 RID: 18226 RVA: 0x001C0B1D File Offset: 0x001BED1D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
		}

		// Token: 0x0400160C RID: 5644
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400160D RID: 5645
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x0400160E RID: 5646
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400160F RID: 5647
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
