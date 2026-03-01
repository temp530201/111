using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider
{
	// Token: 0x02000443 RID: 1091
	[TaskCategory("Unity/BoxCollider")]
	[TaskDescription("Stores the center of the BoxCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetCenter : Action
	{
		// Token: 0x06004507 RID: 17671 RVA: 0x001BB256 File Offset: 0x001B9456
		public virtual void jtm()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x001BB270 File Offset: 0x001B9470
		public virtual void pb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004509 RID: 17673 RVA: 0x001BB2B0 File Offset: 0x001B94B0
		public virtual void ifo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600450B RID: 17675 RVA: 0x001BB2F0 File Offset: 0x001B94F0
		public virtual TaskStatus hvl()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhb());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x0600450C RID: 17676 RVA: 0x001BB323 File Offset: 0x001B9523
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhc());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x0600450D RID: 17677 RVA: 0x001BB256 File Offset: 0x001B9456
		public virtual void bpa()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0600450E RID: 17678 RVA: 0x001BB256 File Offset: 0x001B9456
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0600450F RID: 17679 RVA: 0x001BB358 File Offset: 0x001B9558
		public virtual void kll()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004510 RID: 17680 RVA: 0x001BB398 File Offset: 0x001B9598
		public virtual TaskStatus cjj()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x06004511 RID: 17681 RVA: 0x001BB3CC File Offset: 0x001B95CC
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

		// Token: 0x06004512 RID: 17682 RVA: 0x001BB40C File Offset: 0x001B960C
		public virtual TaskStatus hyi()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhe());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x06004513 RID: 17683 RVA: 0x001BB256 File Offset: 0x001B9456
		public virtual void ffr()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06004514 RID: 17684 RVA: 0x001BB43F File Offset: 0x001B963F
		public virtual TaskStatus mxh()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning(a.yhf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider.center;
			return TaskStatus.Success;
		}

		// Token: 0x04001530 RID: 5424
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001531 RID: 5425
		[Tooltip("The center of the BoxCollider")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x04001532 RID: 5426
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private BoxCollider boxCollider;

		// Token: 0x04001533 RID: 5427
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
