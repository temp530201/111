using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000362 RID: 866
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Sets the drag of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetDrag : Action
	{
		// Token: 0x06003D76 RID: 15734 RVA: 0x001A9788 File Offset: 0x001A7988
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

		// Token: 0x06003D77 RID: 15735 RVA: 0x001A97C8 File Offset: 0x001A79C8
		public virtual void nhc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x001A9808 File Offset: 0x001A7A08
		public virtual TaskStatus odv()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvp());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x001A983B File Offset: 0x001A7A3B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x001A986E File Offset: 0x001A7A6E
		public virtual void etm()
		{
			this.targetGameObject = null;
			this.drag = -3937f;
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x001A9888 File Offset: 0x001A7A88
		public virtual void ejo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x001A98C8 File Offset: 0x001A7AC8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.drag = 0f;
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x001A98E4 File Offset: 0x001A7AE4
		public virtual void epf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x001A9924 File Offset: 0x001A7B24
		public virtual void cjy()
		{
			this.targetGameObject = null;
			this.drag = -55f;
		}

		// Token: 0x04001216 RID: 4630
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001217 RID: 4631
		[Tooltip("The drag of the Rigidbody2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat drag;

		// Token: 0x04001218 RID: 4632
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001219 RID: 4633
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
