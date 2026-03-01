using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000485 RID: 1157
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the layer's current weight. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetLayerWeight : Action
	{
		// Token: 0x060047AB RID: 18347 RVA: 0x001C1A78 File Offset: 0x001BFC78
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

		// Token: 0x060047AC RID: 18348 RVA: 0x001C1AB8 File Offset: 0x001BFCB8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.weight = 0f;
		}

		// Token: 0x060047AD RID: 18349 RVA: 0x001C1AE0 File Offset: 0x001BFCE0
		public virtual void cyl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047AE RID: 18350 RVA: 0x001C1B20 File Offset: 0x001BFD20
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.animator.SetLayerWeight(this.index.Value, this.weight.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047B0 RID: 18352 RVA: 0x001C1B5E File Offset: 0x001BFD5E
		public virtual TaskStatus gxt()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymu());
				return TaskStatus.Failure;
			}
			this.animator.SetLayerWeight(this.index.Value, this.weight.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047B1 RID: 18353 RVA: 0x001C1B9C File Offset: 0x001BFD9C
		public virtual void blc()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.weight = 3196f;
		}

		// Token: 0x060047B2 RID: 18354 RVA: 0x001C1BC1 File Offset: 0x001BFDC1
		public virtual void hxa()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.weight = 9524f;
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x001C1BE8 File Offset: 0x001BFDE8
		public virtual void mh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x001C1C28 File Offset: 0x001BFE28
		public virtual TaskStatus ggj()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymv());
				return TaskStatus.Failure;
			}
			this.animator.SetLayerWeight(this.index.Value, this.weight.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x001C1C66 File Offset: 0x001BFE66
		public virtual void mdr()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.weight = -29f;
		}

		// Token: 0x060047B6 RID: 18358 RVA: 0x001C1C8B File Offset: 0x001BFE8B
		public virtual TaskStatus ixy()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymw());
				return TaskStatus.Failure;
			}
			this.animator.SetLayerWeight(this.index.Value, this.weight.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x001C1CC9 File Offset: 0x001BFEC9
		public virtual TaskStatus rz()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymx());
				return TaskStatus.Failure;
			}
			this.animator.SetLayerWeight(this.index.Value, this.weight.Value);
			return TaskStatus.Success;
		}

		// Token: 0x04001645 RID: 5701
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001646 RID: 5702
		[Tooltip("The layer's index")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt index;

		// Token: 0x04001647 RID: 5703
		[Tooltip("The weight of the layer")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat weight;

		// Token: 0x04001648 RID: 5704
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001649 RID: 5705
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
