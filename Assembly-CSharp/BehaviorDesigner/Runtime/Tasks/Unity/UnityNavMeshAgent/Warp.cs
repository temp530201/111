using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003D5 RID: 981
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Warps agent to the provided position. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Warp : Action
	{
		// Token: 0x060041B6 RID: 16822 RVA: 0x001B3CAC File Offset: 0x001B1EAC
		public virtual TaskStatus bco()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybz());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.Warp(this.newPosition.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041B7 RID: 16823 RVA: 0x001B3CE0 File Offset: 0x001B1EE0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.Warp(this.newPosition.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041B8 RID: 16824 RVA: 0x001B3D14 File Offset: 0x001B1F14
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

		// Token: 0x060041B9 RID: 16825 RVA: 0x001B3D54 File Offset: 0x001B1F54
		public virtual void cks()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060041BA RID: 16826 RVA: 0x001B3D94 File Offset: 0x001B1F94
		public virtual TaskStatus nnb()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.yca());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.Warp(this.newPosition.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041BB RID: 16827 RVA: 0x001B3DC8 File Offset: 0x001B1FC8
		public virtual void mka()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060041BC RID: 16828 RVA: 0x001B3E08 File Offset: 0x001B2008
		public virtual TaskStatus dek()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ycb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.Warp(this.newPosition.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041BD RID: 16829 RVA: 0x001B3E3C File Offset: 0x001B203C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.newPosition = Vector3.zero;
		}

		// Token: 0x060041BE RID: 16830 RVA: 0x001B3E55 File Offset: 0x001B2055
		public virtual TaskStatus mqj()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ycc());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.Warp(this.newPosition.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040013CD RID: 5069
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013CE RID: 5070
		[Tooltip("The position to warp to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 newPosition;

		// Token: 0x040013CF RID: 5071
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013D0 RID: 5072
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
