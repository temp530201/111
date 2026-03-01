using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000358 RID: 856
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Stores the mass of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMass : Action
	{
		// Token: 0x06003D0E RID: 15630 RVA: 0x001A8818 File Offset: 0x001A6A18
		public virtual void ddv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x001A8858 File Offset: 0x001A6A58
		public virtual void bdm()
		{
			this.targetGameObject = null;
			this.storeValue = 6382f;
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x001A8874 File Offset: 0x001A6A74
		public virtual void lik()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D12 RID: 15634 RVA: 0x001A88B4 File Offset: 0x001A6AB4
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

		// Token: 0x06003D13 RID: 15635 RVA: 0x001A88F4 File Offset: 0x001A6AF4
		public virtual TaskStatus bim()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xus());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.mass;
			return TaskStatus.Success;
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x001A8927 File Offset: 0x001A6B27
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x001A8940 File Offset: 0x001A6B40
		public virtual void ela()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D16 RID: 15638 RVA: 0x001A8980 File Offset: 0x001A6B80
		public virtual void duk()
		{
			this.targetGameObject = null;
			this.storeValue = 7732f;
		}

		// Token: 0x06003D17 RID: 15639 RVA: 0x001A8999 File Offset: 0x001A6B99
		public virtual void mpf()
		{
			this.targetGameObject = null;
			this.storeValue = 1527f;
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x001A89B2 File Offset: 0x001A6BB2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.mass;
			return TaskStatus.Success;
		}

		// Token: 0x06003D19 RID: 15641 RVA: 0x001A89E5 File Offset: 0x001A6BE5
		public virtual void bjl()
		{
			this.targetGameObject = null;
			this.storeValue = 1376f;
		}

		// Token: 0x06003D1A RID: 15642 RVA: 0x001A8A00 File Offset: 0x001A6C00
		public virtual void mgb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040011F0 RID: 4592
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011F1 RID: 4593
		[Tooltip("The mass of the Rigidbody2D")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040011F2 RID: 4594
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011F3 RID: 4595
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
