using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider2D
{
	// Token: 0x02000441 RID: 1089
	[TaskCategory("Unity/BoxCollider2D")]
	[TaskDescription("Stores the size of the BoxCollider2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSize : Action
	{
		// Token: 0x060044F2 RID: 17650 RVA: 0x001BAF96 File Offset: 0x001B9196
		public virtual TaskStatus bup()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygt());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider2D.size;
			return TaskStatus.Success;
		}

		// Token: 0x060044F3 RID: 17651 RVA: 0x001BAFC9 File Offset: 0x001B91C9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygu());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider2D.size;
			return TaskStatus.Success;
		}

		// Token: 0x060044F4 RID: 17652 RVA: 0x001BAFFC File Offset: 0x001B91FC
		public virtual TaskStatus nrj()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygv());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider2D.size;
			return TaskStatus.Success;
		}

		// Token: 0x060044F5 RID: 17653 RVA: 0x001BB02F File Offset: 0x001B922F
		public virtual void mzh()
		{
			this.targetGameObject = null;
			this.storeValue = Vector2.zero;
		}

		// Token: 0x060044F6 RID: 17654 RVA: 0x001BB048 File Offset: 0x001B9248
		public virtual TaskStatus gxa()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider2D.size;
			return TaskStatus.Success;
		}

		// Token: 0x060044F7 RID: 17655 RVA: 0x001BB07C File Offset: 0x001B927C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider2D = defaultGameObject.GetComponent<BoxCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044F8 RID: 17656 RVA: 0x001BB0BC File Offset: 0x001B92BC
		public virtual TaskStatus mfw()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygx());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.boxCollider2D.size;
			return TaskStatus.Success;
		}

		// Token: 0x060044F9 RID: 17657 RVA: 0x001BB02F File Offset: 0x001B922F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector2.zero;
		}

		// Token: 0x060044FB RID: 17659 RVA: 0x001BB02F File Offset: 0x001B922F
		public virtual void wv()
		{
			this.targetGameObject = null;
			this.storeValue = Vector2.zero;
		}

		// Token: 0x04001528 RID: 5416
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001529 RID: 5417
		[Tooltip("The size of the BoxCollider2D")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeValue;

		// Token: 0x0400152A RID: 5418
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private BoxCollider2D boxCollider2D;

		// Token: 0x0400152B RID: 5419
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
