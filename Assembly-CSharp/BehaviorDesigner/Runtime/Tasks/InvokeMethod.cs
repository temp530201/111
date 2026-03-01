using System;
using System.Collections.Generic;
using System.Reflection;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002A3 RID: 675
	[TaskDescription("Invokes the specified method with the specified parameters. Can optionally store the return value. Returns success if the method was invoked.")]
	[TaskCategory("Reflection")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class InvokeMethod : Action
	{
		// Token: 0x060035E7 RID: 13799 RVA: 0x001983A3 File Offset: 0x001965A3
		public virtual void oet()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.methodName = null;
			this.parameter1 = null;
			this.parameter2 = null;
			this.parameter3 = null;
			this.parameter4 = null;
			this.storeResult = null;
		}

		// Token: 0x060035E8 RID: 13800 RVA: 0x001983A3 File Offset: 0x001965A3
		public virtual void og()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.methodName = null;
			this.parameter1 = null;
			this.parameter2 = null;
			this.parameter3 = null;
			this.parameter4 = null;
			this.storeResult = null;
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x001983A3 File Offset: 0x001965A3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.methodName = null;
			this.parameter1 = null;
			this.parameter2 = null;
			this.parameter3 = null;
			this.parameter4 = null;
			this.storeResult = null;
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x001983E0 File Offset: 0x001965E0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xll());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xlm() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			List<object> list = new List<object>();
			List<Type> list2 = new List<Type>();
			int num = 0;
			SharedVariable sharedVariable;
			while (num < 4 && (sharedVariable = base.GetType().GetField(a.xln() + (num + 1).ToString()).GetValue(this) as SharedVariable) != null)
			{
				list.Add(sharedVariable.GetValue());
				list2.Add(sharedVariable.GetType().GetProperty(a.xlo()).PropertyType);
				num++;
			}
			MethodInfo method = component.GetType().GetMethod(this.methodName.Value, list2.ToArray());
			if (method == null)
			{
				Debug.LogWarning(a.xlp() + this.methodName.Value + a.xlq() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object obj = method.Invoke(component, list.ToArray());
			if (this.storeResult != null)
			{
				this.storeResult.SetValue(obj);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x001983A3 File Offset: 0x001965A3
		public virtual void dls()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.methodName = null;
			this.parameter1 = null;
			this.parameter2 = null;
			this.parameter3 = null;
			this.parameter4 = null;
			this.storeResult = null;
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x00198544 File Offset: 0x00196744
		public virtual TaskStatus cyy()
		{
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xlr());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xls() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			List<object> list = new List<object>();
			List<Type> list2 = new List<Type>();
			int num = 0;
			SharedVariable sharedVariable;
			while (num < 4 && (sharedVariable = base.GetType().GetField(a.xlt() + (num + 1).ToString()).GetValue(this) as SharedVariable) != null)
			{
				list.Add(sharedVariable.GetValue());
				list2.Add(sharedVariable.GetType().GetProperty(a.xlu()).PropertyType);
				num++;
			}
			MethodInfo method = component.GetType().GetMethod(this.methodName.Value, list2.ToArray());
			if (method == null)
			{
				Debug.LogWarning(a.xlv() + this.methodName.Value + a.xlw() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object obj = method.Invoke(component, list.ToArray());
			if (this.storeResult != null)
			{
				this.storeResult.SetValue(obj);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x001986A8 File Offset: 0x001968A8
		public virtual TaskStatus cwe()
		{
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xlx());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xly() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			List<object> list = new List<object>();
			List<Type> list2 = new List<Type>();
			int num = 0;
			SharedVariable sharedVariable;
			while (num < 4 && (sharedVariable = base.GetType().GetField(a.xlz() + (num + 1).ToString()).GetValue(this) as SharedVariable) != null)
			{
				list.Add(sharedVariable.GetValue());
				list2.Add(sharedVariable.GetType().GetProperty(a.xma()).PropertyType);
				num++;
			}
			MethodInfo method = component.GetType().GetMethod(this.methodName.Value, list2.ToArray());
			if (method == null)
			{
				Debug.LogWarning(a.xmb() + this.methodName.Value + a.xmc() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object obj = method.Invoke(component, list.ToArray());
			if (this.storeResult != null)
			{
				this.storeResult.SetValue(obj);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x0019880C File Offset: 0x00196A0C
		public virtual TaskStatus llz()
		{
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xmd());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xme() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			List<object> list = new List<object>();
			List<Type> list2 = new List<Type>();
			int num = 0;
			SharedVariable sharedVariable;
			while (num < 4 && (sharedVariable = base.GetType().GetField(a.xmf() + (num + 1).ToString()).GetValue(this) as SharedVariable) != null)
			{
				list.Add(sharedVariable.GetValue());
				list2.Add(sharedVariable.GetType().GetProperty(a.xmg()).PropertyType);
				num++;
			}
			MethodInfo method = component.GetType().GetMethod(this.methodName.Value, list2.ToArray());
			if (method == null)
			{
				Debug.LogWarning(a.xmh() + this.methodName.Value + a.xmi() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object obj = method.Invoke(component, list.ToArray());
			if (this.storeResult != null)
			{
				this.storeResult.SetValue(obj);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x00198970 File Offset: 0x00196B70
		public virtual TaskStatus pd()
		{
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xmj());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xmk() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			List<object> list = new List<object>();
			List<Type> list2 = new List<Type>();
			int num = 0;
			SharedVariable sharedVariable;
			while (num < 4 && (sharedVariable = base.GetType().GetField(a.xml() + (num + 1).ToString()).GetValue(this) as SharedVariable) != null)
			{
				list.Add(sharedVariable.GetValue());
				list2.Add(sharedVariable.GetType().GetProperty(a.xmm()).PropertyType);
				num++;
			}
			MethodInfo method = component.GetType().GetMethod(this.methodName.Value, list2.ToArray());
			if (method == null)
			{
				Debug.LogWarning(a.xmn() + this.methodName.Value + a.xmo() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object obj = method.Invoke(component, list.ToArray());
			if (this.storeResult != null)
			{
				this.storeResult.SetValue(obj);
			}
			return TaskStatus.Success;
		}

		// Token: 0x04000FBA RID: 4026
		[Tooltip("The GameObject to invoke the method on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000FBB RID: 4027
		[Tooltip("The component to invoke the method on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString componentName;

		// Token: 0x04000FBC RID: 4028
		[Tooltip("The name of the method")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString methodName;

		// Token: 0x04000FBD RID: 4029
		[Tooltip("The first parameter of the method")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable parameter1;

		// Token: 0x04000FBE RID: 4030
		[Tooltip("The second parameter of the method")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable parameter2;

		// Token: 0x04000FBF RID: 4031
		[Tooltip("The third parameter of the method")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable parameter3;

		// Token: 0x04000FC0 RID: 4032
		[Tooltip("The fourth parameter of the method")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable parameter4;

		// Token: 0x04000FC1 RID: 4033
		[Tooltip("Store the result of the invoke call")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable storeResult;
	}
}
