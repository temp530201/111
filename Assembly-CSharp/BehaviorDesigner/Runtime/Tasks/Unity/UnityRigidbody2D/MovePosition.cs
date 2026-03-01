using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x0200035E RID: 862
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Moves the Rigidbody2D to the specified position. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MovePosition : Action
	{
		// Token: 0x06003D4B RID: 15691 RVA: 0x001A90F0 File Offset: 0x001A72F0
		public virtual void nvt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x001A9130 File Offset: 0x001A7330
		public virtual void ivb()
		{
			this.targetGameObject = null;
			this.position = Vector2.zero;
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x001A914C File Offset: 0x001A734C
		public virtual void kht()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x001A918C File Offset: 0x001A738C
		public virtual TaskStatus joq()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xve());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MovePosition(this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x001A91BF File Offset: 0x001A73BF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MovePosition(this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x001A91F4 File Offset: 0x001A73F4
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

		// Token: 0x06003D52 RID: 15698 RVA: 0x001A9130 File Offset: 0x001A7330
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector2.zero;
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x001A9234 File Offset: 0x001A7434
		public virtual TaskStatus bsg()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvg());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.MovePosition(this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x001A9130 File Offset: 0x001A7330
		public virtual void kji()
		{
			this.targetGameObject = null;
			this.position = Vector2.zero;
		}

		// Token: 0x04001206 RID: 4614
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001207 RID: 4615
		[Tooltip("The new position of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 position;

		// Token: 0x04001208 RID: 4616
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001209 RID: 4617
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
