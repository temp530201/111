using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider
{
	// Token: 0x0200043C RID: 1084
	[TaskCategory("Unity/CapsuleCollider")]
	[TaskDescription("Stores the radius of the CapsuleCollider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRadius : Action
	{
		// Token: 0x060044CC RID: 17612 RVA: 0x001BAA2F File Offset: 0x001B8C2F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x060044CD RID: 17613 RVA: 0x001BAA48 File Offset: 0x001B8C48
		public virtual TaskStatus lds()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygn());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.radius;
			return TaskStatus.Success;
		}

		// Token: 0x060044CE RID: 17614 RVA: 0x001BAA7C File Offset: 0x001B8C7C
		public virtual void cfu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x001BAABC File Offset: 0x001B8CBC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044D1 RID: 17617 RVA: 0x001BAAFC File Offset: 0x001B8CFC
		public virtual void kwy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x001BAB3C File Offset: 0x001B8D3C
		public virtual TaskStatus ehz()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygo());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.radius;
			return TaskStatus.Success;
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x001BAB6F File Offset: 0x001B8D6F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.capsuleCollider == null)
			{
				Debug.LogWarning(a.ygf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.capsuleCollider.radius;
			return TaskStatus.Success;
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x001BABA4 File Offset: 0x001B8DA4
		public virtual void gef()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001514 RID: 5396
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001515 RID: 5397
		[Tooltip("The radius of the CapsuleCollider")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001516 RID: 5398
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CapsuleCollider capsuleCollider;

		// Token: 0x04001517 RID: 5399
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
