using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider2D
{
	// Token: 0x02000442 RID: 1090
	[TaskCategory("Unity/BoxCollider2D")]
	[TaskDescription("Sets the size of the BoxCollider2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSize : Action
	{
		// Token: 0x060044FC RID: 17660 RVA: 0x001BB0F0 File Offset: 0x001B92F0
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

		// Token: 0x060044FD RID: 17661 RVA: 0x001BB130 File Offset: 0x001B9330
		public virtual TaskStatus fpv()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygy());
				return TaskStatus.Failure;
			}
			this.boxCollider2D.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044FE RID: 17662 RVA: 0x001BB163 File Offset: 0x001B9363
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.size = Vector2.zero;
		}

		// Token: 0x060044FF RID: 17663 RVA: 0x001BB17C File Offset: 0x001B937C
		public virtual TaskStatus gss()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygz());
				return TaskStatus.Failure;
			}
			this.boxCollider2D.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004500 RID: 17664 RVA: 0x001BB1B0 File Offset: 0x001B93B0
		public virtual void mll()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider2D = defaultGameObject.GetComponent<BoxCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004501 RID: 17665 RVA: 0x001BB1F0 File Offset: 0x001B93F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.ygu());
				return TaskStatus.Failure;
			}
			this.boxCollider2D.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004502 RID: 17666 RVA: 0x001BB223 File Offset: 0x001B9423
		public virtual TaskStatus cai()
		{
			if (this.boxCollider2D == null)
			{
				Debug.LogWarning(a.yha());
				return TaskStatus.Failure;
			}
			this.boxCollider2D.size = this.size.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004503 RID: 17667 RVA: 0x001BB163 File Offset: 0x001B9363
		public virtual void mze()
		{
			this.targetGameObject = null;
			this.size = Vector2.zero;
		}

		// Token: 0x06004504 RID: 17668 RVA: 0x001BB163 File Offset: 0x001B9363
		public virtual void nac()
		{
			this.targetGameObject = null;
			this.size = Vector2.zero;
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x001BB163 File Offset: 0x001B9363
		public virtual void dpl()
		{
			this.targetGameObject = null;
			this.size = Vector2.zero;
		}

		// Token: 0x0400152C RID: 5420
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400152D RID: 5421
		[Tooltip("The size of the BoxCollider2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 size;

		// Token: 0x0400152E RID: 5422
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private BoxCollider2D boxCollider2D;

		// Token: 0x0400152F RID: 5423
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
