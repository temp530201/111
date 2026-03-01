using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003AA RID: 938
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Clear the Particle System.")]
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Clear : Action
	{
		// Token: 0x06003FFA RID: 16378 RVA: 0x001AF827 File Offset: 0x001ADA27
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003FFB RID: 16379 RVA: 0x001AF830 File Offset: 0x001ADA30
		public virtual void jdr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003FFC RID: 16380 RVA: 0x001AF870 File Offset: 0x001ADA70
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x001AF8B0 File Offset: 0x001ADAB0
		public virtual void ldt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003FFE RID: 16382 RVA: 0x001AF8F0 File Offset: 0x001ADAF0
		public virtual TaskStatus kxv()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xyz());
				return TaskStatus.Failure;
			}
			this.particleSystem.Clear();
			return TaskStatus.Success;
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x001AF918 File Offset: 0x001ADB18
		public virtual void kyu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004000 RID: 16384 RVA: 0x001AF958 File Offset: 0x001ADB58
		public virtual TaskStatus kzt()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xza());
				return TaskStatus.Failure;
			}
			this.particleSystem.Clear();
			return TaskStatus.Success;
		}

		// Token: 0x06004001 RID: 16385 RVA: 0x001AF980 File Offset: 0x001ADB80
		public virtual void hta()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x001AF827 File Offset: 0x001ADA27
		public virtual void ecc()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004004 RID: 16388 RVA: 0x001AF9C0 File Offset: 0x001ADBC0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.Clear();
			return TaskStatus.Success;
		}

		// Token: 0x0400132D RID: 4909
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400132E RID: 4910
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400132F RID: 4911
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
