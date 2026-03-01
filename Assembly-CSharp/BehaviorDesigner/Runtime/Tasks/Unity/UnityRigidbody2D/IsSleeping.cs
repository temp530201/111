using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x0200035D RID: 861
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Returns Success if the Rigidbody2D is sleeping, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsSleeping : Conditional
	{
		// Token: 0x06003D3E RID: 15678 RVA: 0x001A8F88 File Offset: 0x001A7188
		public virtual void bds()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x001A8FC8 File Offset: 0x001A71C8
		public virtual void lal()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x001A8FD1 File Offset: 0x001A71D1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.IsSleeping())
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x001A8FFD File Offset: 0x001A71FD
		public virtual TaskStatus nqu()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xva());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.IsSleeping())
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x001A9029 File Offset: 0x001A7229
		public virtual TaskStatus nut()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvb());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.IsSleeping())
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x001A8FC8 File Offset: 0x001A71C8
		public virtual void fyl()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x001A9055 File Offset: 0x001A7255
		public virtual TaskStatus icd()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvc());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.IsSleeping())
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x001A8FC8 File Offset: 0x001A71C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x001A9084 File Offset: 0x001A7284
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

		// Token: 0x06003D48 RID: 15688 RVA: 0x001A8FC8 File Offset: 0x001A71C8
		public virtual void hai()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x001A8FC8 File Offset: 0x001A71C8
		public virtual void ewb()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x001A90C4 File Offset: 0x001A72C4
		public virtual TaskStatus cor()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xvd());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.IsSleeping())
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001203 RID: 4611
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001204 RID: 4612
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001205 RID: 4613
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
