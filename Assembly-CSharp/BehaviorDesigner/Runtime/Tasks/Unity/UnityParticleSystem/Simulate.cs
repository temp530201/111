using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003C3 RID: 963
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Simulate the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Simulate : Action
	{
		// Token: 0x060040FE RID: 16638 RVA: 0x001B2281 File Offset: 0x001B0481
		public virtual TaskStatus bro()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yav());
				return TaskStatus.Failure;
			}
			this.particleSystem.Simulate(this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x001B22B4 File Offset: 0x001B04B4
		public virtual TaskStatus bdx()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yaw());
				return TaskStatus.Failure;
			}
			this.particleSystem.Simulate(this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x001B22E8 File Offset: 0x001B04E8
		public virtual void nfw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004102 RID: 16642 RVA: 0x001B2328 File Offset: 0x001B0528
		public virtual void jxx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004103 RID: 16643 RVA: 0x001B2368 File Offset: 0x001B0568
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x001B2384 File Offset: 0x001B0584
		public virtual void las()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x001B23C4 File Offset: 0x001B05C4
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

		// Token: 0x06004106 RID: 16646 RVA: 0x001B2404 File Offset: 0x001B0604
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.Simulate(this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x001B2438 File Offset: 0x001B0638
		public virtual void otn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004108 RID: 16648 RVA: 0x001B2478 File Offset: 0x001B0678
		public virtual void hz()
		{
			this.targetGameObject = null;
			this.time = -2102f;
		}

		// Token: 0x0400138A RID: 5002
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400138B RID: 5003
		[Tooltip("Time to fastfoward the Particle System to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat time;

		// Token: 0x0400138C RID: 5004
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400138D RID: 5005
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
