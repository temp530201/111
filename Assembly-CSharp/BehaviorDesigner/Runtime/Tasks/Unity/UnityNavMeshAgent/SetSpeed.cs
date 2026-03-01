using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003D3 RID: 979
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Sets the maximum movement speed when following a path. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSpeed : Action
	{
		// Token: 0x0600419F RID: 16799 RVA: 0x001B3940 File Offset: 0x001B1B40
		public virtual void nbe()
		{
			this.targetGameObject = null;
			this.speed = -6950f;
		}

		// Token: 0x060041A1 RID: 16801 RVA: 0x001B395C File Offset: 0x001B1B5C
		public virtual void jmo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060041A2 RID: 16802 RVA: 0x001B399C File Offset: 0x001B1B9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.speed = 0f;
		}

		// Token: 0x060041A3 RID: 16803 RVA: 0x001B39B5 File Offset: 0x001B1BB5
		public virtual TaskStatus hui()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybu());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060041A4 RID: 16804 RVA: 0x001B39E8 File Offset: 0x001B1BE8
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

		// Token: 0x060041A5 RID: 16805 RVA: 0x001B3A28 File Offset: 0x001B1C28
		public virtual TaskStatus muk()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybv());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060041A6 RID: 16806 RVA: 0x001B3A5B File Offset: 0x001B1C5B
		public virtual TaskStatus mwg()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybw());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x001B3A8E File Offset: 0x001B1C8E
		public virtual TaskStatus ogj()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybx());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x001B3AC1 File Offset: 0x001B1CC1
		public virtual void lzc()
		{
			this.targetGameObject = null;
			this.speed = -3626f;
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x001B3ADA File Offset: 0x001B1CDA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.speed = this.speed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040013C6 RID: 5062
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013C7 RID: 5063
		[Tooltip("The NavMeshAgent speed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat speed;

		// Token: 0x040013C8 RID: 5064
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013C9 RID: 5065
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
