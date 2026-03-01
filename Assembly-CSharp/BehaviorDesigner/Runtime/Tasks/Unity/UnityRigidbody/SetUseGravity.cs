using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000388 RID: 904
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the use gravity value of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetUseGravity : Action
	{
		// Token: 0x06003EF5 RID: 16117 RVA: 0x001ACFC4 File Offset: 0x001AB1C4
		public virtual void jej()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x001AD004 File Offset: 0x001AB204
		public virtual void hqb()
		{
			this.targetGameObject = null;
			this.useGravity = false;
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x001AD01C File Offset: 0x001AB21C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x001AD004 File Offset: 0x001AB204
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.useGravity = false;
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x001AD05C File Offset: 0x001AB25C
		public virtual TaskStatus kjf()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxn());
				return TaskStatus.Failure;
			}
			this.rigidbody.useGravity = this.useGravity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EFA RID: 16122 RVA: 0x001AD08F File Offset: 0x001AB28F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.useGravity = this.useGravity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EFB RID: 16123 RVA: 0x001AD0C2 File Offset: 0x001AB2C2
		public virtual TaskStatus lyd()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxo());
				return TaskStatus.Failure;
			}
			this.rigidbody.useGravity = this.useGravity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x001AD0F8 File Offset: 0x001AB2F8
		public virtual void oah()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x001AD138 File Offset: 0x001AB338
		public virtual void hyk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040012B4 RID: 4788
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012B5 RID: 4789
		[Tooltip("The use gravity value of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool useGravity;

		// Token: 0x040012B6 RID: 4790
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012B7 RID: 4791
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
