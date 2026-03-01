using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000353 RID: 851
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Stores the angular drag of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAngularDrag : Action
	{
		// Token: 0x06003CE4 RID: 15588 RVA: 0x001A818A File Offset: 0x001A638A
		public virtual void bcx()
		{
			this.targetGameObject = null;
			this.storeValue = -1835f;
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x001A81A3 File Offset: 0x001A63A3
		public virtual TaskStatus nav()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xul());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.angularDrag;
			return TaskStatus.Success;
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x001A81D6 File Offset: 0x001A63D6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.angularDrag;
			return TaskStatus.Success;
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x001A8209 File Offset: 0x001A6409
		public virtual void jdl()
		{
			this.targetGameObject = null;
			this.storeValue = -347f;
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x001A8222 File Offset: 0x001A6422
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x001A823C File Offset: 0x001A643C
		public virtual void okd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x001A827C File Offset: 0x001A647C
		public virtual TaskStatus gcb()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xum());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.angularDrag;
			return TaskStatus.Success;
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x001A82AF File Offset: 0x001A64AF
		public virtual void oka()
		{
			this.targetGameObject = null;
			this.storeValue = 812f;
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x001A82C8 File Offset: 0x001A64C8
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

		// Token: 0x040011DC RID: 4572
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011DD RID: 4573
		[Tooltip("The angular drag of the Rigidbody2D")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040011DE RID: 4574
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011DF RID: 4575
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
