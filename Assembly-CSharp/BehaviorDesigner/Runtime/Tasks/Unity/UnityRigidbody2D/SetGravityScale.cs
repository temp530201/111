using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000363 RID: 867
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Sets the gravity scale of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetGravityScale : Action
	{
		// Token: 0x06003D80 RID: 15744 RVA: 0x001A993D File Offset: 0x001A7B3D
		public virtual TaskStatus fpd()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvq());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.gravityScale = this.gravityScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x001A9970 File Offset: 0x001A7B70
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.gravityScale = this.gravityScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D82 RID: 15746 RVA: 0x001A99A3 File Offset: 0x001A7BA3
		public virtual void nrg()
		{
			this.targetGameObject = null;
			this.gravityScale = -5874f;
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x001A99BC File Offset: 0x001A7BBC
		public virtual TaskStatus kfk()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvr());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.gravityScale = this.gravityScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x001A99F0 File Offset: 0x001A7BF0
		public virtual void gbk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x001A9A30 File Offset: 0x001A7C30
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

		// Token: 0x06003D87 RID: 15751 RVA: 0x001A9A70 File Offset: 0x001A7C70
		public virtual TaskStatus gvd()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvs());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.gravityScale = this.gravityScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x001A9AA3 File Offset: 0x001A7CA3
		public virtual void dhj()
		{
			this.targetGameObject = null;
			this.gravityScale = -7713f;
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x001A9ABC File Offset: 0x001A7CBC
		public virtual void jjc()
		{
			this.targetGameObject = null;
			this.gravityScale = 8945f;
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x001A9AD5 File Offset: 0x001A7CD5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.gravityScale = 0f;
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x001A9AF0 File Offset: 0x001A7CF0
		public virtual void ghc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x001A9B30 File Offset: 0x001A7D30
		public virtual void fzf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x001A9B70 File Offset: 0x001A7D70
		public virtual void diu()
		{
			this.targetGameObject = null;
			this.gravityScale = 1819f;
		}

		// Token: 0x0400121A RID: 4634
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400121B RID: 4635
		[Tooltip("The gravity scale of the Rigidbody2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat gravityScale;

		// Token: 0x0400121C RID: 4636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400121D RID: 4637
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
