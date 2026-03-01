using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x0200035C RID: 860
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Returns Success if the Rigidbody2D is kinematic, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsKinematic : Conditional
	{
		// Token: 0x06003D32 RID: 15666 RVA: 0x001A8E60 File Offset: 0x001A7060
		public virtual void gpy()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D33 RID: 15667 RVA: 0x001A8E69 File Offset: 0x001A7069
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.isKinematic)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D34 RID: 15668 RVA: 0x001A8E60 File Offset: 0x001A7060
		public virtual void gpc()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D36 RID: 15670 RVA: 0x001A8E95 File Offset: 0x001A7095
		public virtual TaskStatus fdn()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuw());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.isKinematic)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D37 RID: 15671 RVA: 0x001A8EC1 File Offset: 0x001A70C1
		public virtual TaskStatus gho()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xux());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.isKinematic)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x001A8EED File Offset: 0x001A70ED
		public virtual TaskStatus lvt()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuy());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.isKinematic)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x001A8F1C File Offset: 0x001A711C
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

		// Token: 0x06003D3A RID: 15674 RVA: 0x001A8E60 File Offset: 0x001A7060
		public virtual void nqm()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x001A8E60 File Offset: 0x001A7060
		public virtual void lbt()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x001A8F5C File Offset: 0x001A715C
		public virtual TaskStatus bme()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuz());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody2D.isKinematic)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x001A8E60 File Offset: 0x001A7060
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001200 RID: 4608
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001201 RID: 4609
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001202 RID: 4610
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
