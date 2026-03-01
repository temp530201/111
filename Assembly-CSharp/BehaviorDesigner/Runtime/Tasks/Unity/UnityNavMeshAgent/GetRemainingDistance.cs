using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003C9 RID: 969
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Gets the distance between the agent's position and the destination on the current path. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRemainingDistance : Action
	{
		// Token: 0x06004138 RID: 16696 RVA: 0x001B2AE4 File Offset: 0x001B0CE4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x001B2B24 File Offset: 0x001B0D24
		public virtual void msc()
		{
			this.targetGameObject = null;
			this.storeValue = -9059f;
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x001B2B3D File Offset: 0x001B0D3D
		public virtual void lcx()
		{
			this.targetGameObject = null;
			this.storeValue = 2807f;
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x001B2B58 File Offset: 0x001B0D58
		public virtual void euo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x001B2B98 File Offset: 0x001B0D98
		public virtual void cvt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x001B2BD8 File Offset: 0x001B0DD8
		public virtual void bdd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x001B2C18 File Offset: 0x001B0E18
		public virtual void hyu()
		{
			this.targetGameObject = null;
			this.storeValue = -8118f;
		}

		// Token: 0x06004140 RID: 16704 RVA: 0x001B2C31 File Offset: 0x001B0E31
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.navMeshAgent.remainingDistance;
			return TaskStatus.Success;
		}

		// Token: 0x06004141 RID: 16705 RVA: 0x001B2C64 File Offset: 0x001B0E64
		public virtual void jss()
		{
			this.targetGameObject = null;
			this.storeValue = 9067f;
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x001B2C80 File Offset: 0x001B0E80
		public virtual void dax()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x001B2CC0 File Offset: 0x001B0EC0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x040013A1 RID: 5025
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013A2 RID: 5026
		[SharedRequired]
		[Tooltip("The remaining distance")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040013A3 RID: 5027
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013A4 RID: 5028
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
