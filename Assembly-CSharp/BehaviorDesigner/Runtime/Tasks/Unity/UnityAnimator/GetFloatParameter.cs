using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000472 RID: 1138
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Stores the float parameter on an animator. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetFloatParameter : Action
	{
		// Token: 0x060046D1 RID: 18129 RVA: 0x001BFA38 File Offset: 0x001BDC38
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

		// Token: 0x060046D2 RID: 18130 RVA: 0x001BFA78 File Offset: 0x001BDC78
		public virtual TaskStatus buv()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yla());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetFloat(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046D3 RID: 18131 RVA: 0x001BFAB6 File Offset: 0x001BDCB6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
			this.storeValue = 0f;
		}

		// Token: 0x060046D5 RID: 18133 RVA: 0x001BFAE0 File Offset: 0x001BDCE0
		public virtual void non()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046D6 RID: 18134 RVA: 0x001BFB20 File Offset: 0x001BDD20
		public virtual void dwv()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ylb();
			this.storeValue = -7602f;
		}

		// Token: 0x060046D7 RID: 18135 RVA: 0x001BFB49 File Offset: 0x001BDD49
		public virtual void emd()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ylc();
			this.storeValue = -2135f;
		}

		// Token: 0x060046D8 RID: 18136 RVA: 0x001BFB74 File Offset: 0x001BDD74
		public virtual void diw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046D9 RID: 18137 RVA: 0x001BFBB4 File Offset: 0x001BDDB4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.GetFloat(this.paramaterName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060046DA RID: 18138 RVA: 0x001BFBF2 File Offset: 0x001BDDF2
		public virtual void lkt()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yld();
			this.storeValue = 9025f;
		}

		// Token: 0x060046DB RID: 18139 RVA: 0x001BFC1C File Offset: 0x001BDE1C
		public virtual void huk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060046DC RID: 18140 RVA: 0x001BFC5C File Offset: 0x001BDE5C
		public virtual void kig()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yle();
			this.storeValue = 9367f;
		}

		// Token: 0x040015E6 RID: 5606
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015E7 RID: 5607
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x040015E8 RID: 5608
		[Tooltip("The value of the float parameter")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040015E9 RID: 5609
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x040015EA RID: 5610
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
