using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000366 RID: 870
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Sets the velocity of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetVelocity : Action
	{
		// Token: 0x06003DA0 RID: 15776 RVA: 0x001A9E18 File Offset: 0x001A8018
		public virtual void u()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x001A9E58 File Offset: 0x001A8058
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x001A9E98 File Offset: 0x001A8098
		public virtual void iwc()
		{
			this.targetGameObject = null;
			this.velocity = Vector2.zero;
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x001A9EB1 File Offset: 0x001A80B1
		public virtual TaskStatus gsr()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvt());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.velocity = this.velocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x001A9E98 File Offset: 0x001A8098
		public virtual void bhr()
		{
			this.targetGameObject = null;
			this.velocity = Vector2.zero;
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x001A9EE4 File Offset: 0x001A80E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.velocity = this.velocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x001A9E98 File Offset: 0x001A8098
		public virtual void vq()
		{
			this.targetGameObject = null;
			this.velocity = Vector2.zero;
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x001A9F17 File Offset: 0x001A8117
		public virtual TaskStatus mrv()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvu());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.velocity = this.velocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x001A9E98 File Offset: 0x001A8098
		public virtual void ltt()
		{
			this.targetGameObject = null;
			this.velocity = Vector2.zero;
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x001A9E98 File Offset: 0x001A8098
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.velocity = Vector2.zero;
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x001A9F4C File Offset: 0x001A814C
		public virtual void elt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001226 RID: 4646
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001227 RID: 4647
		[Tooltip("The velocity of the Rigidbody2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 velocity;

		// Token: 0x04001228 RID: 4648
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001229 RID: 4649
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
