using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider
{
	// Token: 0x02000446 RID: 1094
	[TaskCategory("Unity/BoxCollider")]
	[TaskDescription("Sets the size of the BoxCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSize : Action
	{
		// Token: 0x0600452C RID: 17708 RVA: 0x001BB74E File Offset: 0x001B994E
		public virtual TaskStatus eqc()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhl());
				return TaskStatus.Failure;
			}
			this.boxCollider.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600452D RID: 17709 RVA: 0x001BB781 File Offset: 0x001B9981
		public virtual TaskStatus dxn()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhm());
				return TaskStatus.Failure;
			}
			this.boxCollider.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600452E RID: 17710 RVA: 0x001BB7B4 File Offset: 0x001B99B4
		public virtual void etq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600452F RID: 17711 RVA: 0x001BB7F4 File Offset: 0x001B99F4
		public virtual TaskStatus gin()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhn());
				return TaskStatus.Failure;
			}
			this.boxCollider.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004530 RID: 17712 RVA: 0x001BB828 File Offset: 0x001B9A28
		public virtual void nsa()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004531 RID: 17713 RVA: 0x001BB868 File Offset: 0x001B9A68
		public virtual void ewu()
		{
			this.targetGameObject = null;
			this.size = Vector3.zero;
		}

		// Token: 0x06004532 RID: 17714 RVA: 0x001BB884 File Offset: 0x001B9A84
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

		// Token: 0x06004533 RID: 17715 RVA: 0x001BB8C4 File Offset: 0x001B9AC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhc());
				return TaskStatus.Failure;
			}
			this.boxCollider.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004534 RID: 17716 RVA: 0x001BB8F8 File Offset: 0x001B9AF8
		public virtual void fal()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004536 RID: 17718 RVA: 0x001BB938 File Offset: 0x001B9B38
		public virtual void foh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004537 RID: 17719 RVA: 0x001BB868 File Offset: 0x001B9A68
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.size = Vector3.zero;
		}

		// Token: 0x06004538 RID: 17720 RVA: 0x001BB978 File Offset: 0x001B9B78
		public virtual TaskStatus bnd()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yho());
				return TaskStatus.Failure;
			}
			this.boxCollider.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x001BB868 File Offset: 0x001B9A68
		public virtual void ekz()
		{
			this.targetGameObject = null;
			this.size = Vector3.zero;
		}

		// Token: 0x0400153C RID: 5436
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400153D RID: 5437
		[Tooltip("The size of the BoxCollider")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 size;

		// Token: 0x0400153E RID: 5438
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private BoxCollider boxCollider;

		// Token: 0x0400153F RID: 5439
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
