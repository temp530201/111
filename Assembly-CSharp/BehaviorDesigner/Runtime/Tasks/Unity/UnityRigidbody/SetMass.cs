using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000385 RID: 901
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the mass of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetMass : Action
	{
		// Token: 0x06003ED7 RID: 16087 RVA: 0x001ACB91 File Offset: 0x001AAD91
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.mass = this.mass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x001ACBC4 File Offset: 0x001AADC4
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

		// Token: 0x06003EDA RID: 16090 RVA: 0x001ACC04 File Offset: 0x001AAE04
		public virtual void boj()
		{
			this.targetGameObject = null;
			this.mass = 9904f;
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x001ACC20 File Offset: 0x001AAE20
		public virtual void cah()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x001ACC60 File Offset: 0x001AAE60
		public virtual void bka()
		{
			this.targetGameObject = null;
			this.mass = -7473f;
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x001ACC79 File Offset: 0x001AAE79
		public virtual void god()
		{
			this.targetGameObject = null;
			this.mass = 3689f;
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x001ACC92 File Offset: 0x001AAE92
		public virtual TaskStatus iic()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxk());
				return TaskStatus.Failure;
			}
			this.rigidbody.mass = this.mass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EDF RID: 16095 RVA: 0x001ACCC8 File Offset: 0x001AAEC8
		public virtual void fwd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EE0 RID: 16096 RVA: 0x001ACD08 File Offset: 0x001AAF08
		public virtual void ccd()
		{
			this.targetGameObject = null;
			this.mass = -8716f;
		}

		// Token: 0x06003EE1 RID: 16097 RVA: 0x001ACD21 File Offset: 0x001AAF21
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.mass = 0f;
		}

		// Token: 0x040012A8 RID: 4776
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012A9 RID: 4777
		[Tooltip("The mass of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat mass;

		// Token: 0x040012AA RID: 4778
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012AB RID: 4779
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
