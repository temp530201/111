using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000355 RID: 853
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Stores the drag of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetDrag : Action
	{
		// Token: 0x06003CF6 RID: 15606 RVA: 0x001A8420 File Offset: 0x001A6620
		public virtual void mck()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x001A8460 File Offset: 0x001A6660
		public virtual TaskStatus ffs()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuo());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.drag;
			return TaskStatus.Success;
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x001A8494 File Offset: 0x001A6694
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

		// Token: 0x06003CF9 RID: 15609 RVA: 0x001A84D4 File Offset: 0x001A66D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.drag;
			return TaskStatus.Success;
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x001A8507 File Offset: 0x001A6707
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x001A8520 File Offset: 0x001A6720
		public virtual void ikj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x001A8560 File Offset: 0x001A6760
		public virtual void kzg()
		{
			this.targetGameObject = null;
			this.storeValue = -6096f;
		}

		// Token: 0x040011E4 RID: 4580
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011E5 RID: 4581
		[Tooltip("The drag of the Rigidbody2D")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040011E6 RID: 4582
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011E7 RID: 4583
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
