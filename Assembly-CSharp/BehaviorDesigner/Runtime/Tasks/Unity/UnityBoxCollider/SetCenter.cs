using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider
{
	// Token: 0x02000445 RID: 1093
	[TaskCategory("Unity/BoxCollider")]
	[TaskDescription("Sets the center of the BoxCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCenter : Action
	{
		// Token: 0x06004520 RID: 17696 RVA: 0x001BB5E8 File Offset: 0x001B97E8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004521 RID: 17697 RVA: 0x001BB628 File Offset: 0x001B9828
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhc());
				return TaskStatus.Failure;
			}
			this.boxCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004523 RID: 17699 RVA: 0x001BB65B File Offset: 0x001B985B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06004524 RID: 17700 RVA: 0x001BB674 File Offset: 0x001B9874
		public virtual TaskStatus kqb()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhi());
				return TaskStatus.Failure;
			}
			this.boxCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004525 RID: 17701 RVA: 0x001BB6A8 File Offset: 0x001B98A8
		public virtual void mxs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004526 RID: 17702 RVA: 0x001BB6E8 File Offset: 0x001B98E8
		public virtual TaskStatus bqc()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhj());
				return TaskStatus.Failure;
			}
			this.boxCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004527 RID: 17703 RVA: 0x001BB65B File Offset: 0x001B985B
		public virtual void lfz()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06004528 RID: 17704 RVA: 0x001BB65B File Offset: 0x001B985B
		public virtual void ego()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06004529 RID: 17705 RVA: 0x001BB65B File Offset: 0x001B985B
		public virtual void mwt()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x0600452A RID: 17706 RVA: 0x001BB71B File Offset: 0x001B991B
		public virtual TaskStatus ddw()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhk());
				return TaskStatus.Failure;
			}
			this.boxCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600452B RID: 17707 RVA: 0x001BB65B File Offset: 0x001B985B
		public virtual void lnb()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x04001538 RID: 5432
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001539 RID: 5433
		[Tooltip("The center of the BoxCollider")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 center;

		// Token: 0x0400153A RID: 5434
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private BoxCollider boxCollider;

		// Token: 0x0400153B RID: 5435
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
