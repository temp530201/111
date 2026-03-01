using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider
{
	// Token: 0x02000444 RID: 1092
	[TaskCategory("Unity/BoxCollider")]
	[TaskDescription("Stores the size of the BoxCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSize : Action
	{
		// Token: 0x06004515 RID: 17685 RVA: 0x001BB474 File Offset: 0x001B9674
		public virtual void ipo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004516 RID: 17686 RVA: 0x001BB4B4 File Offset: 0x001B96B4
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

		// Token: 0x06004517 RID: 17687 RVA: 0x001BB4F4 File Offset: 0x001B96F4
		public virtual TaskStatus dtz()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.size;
			return TaskStatus.Success;
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x001BB527 File Offset: 0x001B9727
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x001BB540 File Offset: 0x001B9740
		public virtual void mkw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600451B RID: 17691 RVA: 0x001BB580 File Offset: 0x001B9780
		public virtual TaskStatus jwo()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhh());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.size;
			return TaskStatus.Success;
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x001BB527 File Offset: 0x001B9727
		public virtual void lzx()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x001BB527 File Offset: 0x001B9727
		public virtual void ibi()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0600451E RID: 17694 RVA: 0x001BB5B3 File Offset: 0x001B97B3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhc());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.size;
			return TaskStatus.Success;
		}

		// Token: 0x0600451F RID: 17695 RVA: 0x001BB527 File Offset: 0x001B9727
		public virtual void kho()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04001534 RID: 5428
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001535 RID: 5429
		[Tooltip("The size of the BoxCollider")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x04001536 RID: 5430
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private BoxCollider boxCollider;

		// Token: 0x04001537 RID: 5431
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
