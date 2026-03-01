using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000359 RID: 857
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Stores the position of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetPosition : Action
	{
		// Token: 0x06003D1B RID: 15643 RVA: 0x001A8A40 File Offset: 0x001A6C40
		public virtual void ddl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D1C RID: 15644 RVA: 0x001A8A80 File Offset: 0x001A6C80
		public virtual TaskStatus eju()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xut());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x001A8AB4 File Offset: 0x001A6CB4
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

		// Token: 0x06003D1F RID: 15647 RVA: 0x001A8AF4 File Offset: 0x001A6CF4
		public virtual void ldi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D20 RID: 15648 RVA: 0x001A8B34 File Offset: 0x001A6D34
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector2.zero;
		}

		// Token: 0x06003D21 RID: 15649 RVA: 0x001A8B4D File Offset: 0x001A6D4D
		public virtual TaskStatus ijz()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuu());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003D22 RID: 15650 RVA: 0x001A8B80 File Offset: 0x001A6D80
		public virtual TaskStatus bcq()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuv());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003D23 RID: 15651 RVA: 0x001A8BB3 File Offset: 0x001A6DB3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003D24 RID: 15652 RVA: 0x001A8BE8 File Offset: 0x001A6DE8
		public virtual void jvj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040011F4 RID: 4596
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011F5 RID: 4597
		[Tooltip("The velocity of the Rigidbody2D")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeValue;

		// Token: 0x040011F6 RID: 4598
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011F7 RID: 4599
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
