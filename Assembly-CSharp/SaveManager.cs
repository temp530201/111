using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using OPS.Obfuscator.Attribute;
using Steamworks;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000192 RID: 402
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SaveManager : MonoBehaviour
{
	// Token: 0x06001F50 RID: 8016 RVA: 0x000FF74C File Offset: 0x000FD94C
	private string dka(string a)
	{
		string text2;
		try
		{
			string text;
			if (fs.djk(a))
			{
				text = fs.dji(File.ReadAllBytes(a));
			}
			else
			{
				text = File.ReadAllText(a);
			}
			JToken jtoken = JObject.Parse(text)[a.nwv()];
			text2 = ((jtoken != null) ? jtoken.ToString() : null);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.nww() + Path.GetFileName(a) + a.nwx() + ex.Message);
			text2 = null;
		}
		return text2;
	}

	// Token: 0x06001F51 RID: 8017 RVA: 0x000FF7CC File Offset: 0x000FD9CC
	public void jri(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.nwy(), a));
			return;
		}
		try
		{
			string text = Path.Combine(this.nwr, string.Format(a.nwz(), a));
			string text2 = DateTime.Now.ToString(a.nxa());
			string text3 = string.Format(a.nxb(), a, text2);
			string text4 = Path.Combine(this.nws, text3);
			File.Copy(text, text4, true);
			Debug.Log(string.Format(a.nxc(), a, text3));
			this.dlp(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.nxd(), a, ex.Message));
		}
	}

	// Token: 0x06001F52 RID: 8018 RVA: 0x000FF89C File Offset: 0x000FDA9C
	private string nyl(string a)
	{
		string text2;
		try
		{
			string text;
			if (fs.djk(a))
			{
				text = fs.dji(File.ReadAllBytes(a));
			}
			else
			{
				text = File.ReadAllText(a);
			}
			JToken jtoken = JObject.Parse(text)[a.nxe()];
			text2 = ((jtoken != null) ? jtoken.ToString() : null);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.nxf() + Path.GetFileName(a) + a.nxg() + ex.Message);
			text2 = null;
		}
		return text2;
	}

	// Token: 0x06001F53 RID: 8019 RVA: 0x000FF91C File Offset: 0x000FDB1C
	public void dlu()
	{
		Debug.Log(a.nxh());
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i))
			{
				this.dlo(i);
			}
		}
		Debug.Log(a.nxi());
	}

	// Token: 0x06001F54 RID: 8020 RVA: 0x000FF95C File Offset: 0x000FDB5C
	public void hbb(TutorialSaveData a)
	{
		this.kqi = a;
		if (a == null)
		{
			Debug.Log(a.nxj());
			return;
		}
		Debug.Log(string.Format(a.nxk(), a.step, a.pointType, a.dialogueIndex));
	}

	// Token: 0x06001F55 RID: 8021 RVA: 0x000FF9B0 File Offset: 0x000FDBB0
	public List<SaveManager.fw> dlq(int a)
	{
		List<SaveManager.fw> list = new List<SaveManager.fw>();
		try
		{
			string text = string.Format(a.nxl(), a);
			foreach (string text2 in Directory.GetFiles(this.nws, text))
			{
				SaveManager.fw fw = new SaveManager.fw
				{
					kpx = text2,
					kpy = Path.GetFileName(text2),
					kpz = File.GetCreationTime(text2),
					kqa = new FileInfo(text2).Length
				};
				list.Add(fw);
			}
			list.Sort(new Comparison<SaveManager.fw>(SaveManager.<>c.<>9.dkj));
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.nxm(), a, ex.Message));
		}
		return list;
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x000FFA90 File Offset: 0x000FDC90
	public void mzu()
	{
		Debug.Log(a.nxn());
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i))
			{
				this.dlo(i);
			}
		}
		Debug.Log(a.nxo());
	}

	// Token: 0x06001F57 RID: 8023 RVA: 0x000FFAD0 File Offset: 0x000FDCD0
	public void hhx()
	{
		if (PlayerPrefs.GetInt(a.nxp(), 0) == 1)
		{
			int @int = PlayerPrefs.GetInt(a.nxq(), 0);
			Debug.Log(string.Format(a.nxr(), @int));
			PlayerPrefs.DeleteKey(a.nxs());
			PlayerPrefs.DeleteKey(a.nxt());
			PlayerPrefs.Save();
			this.dks(@int);
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			if (MainController.kfg != null && MainController.kfg.dLC_Checker != null)
			{
				MainController.kfg.dLC_Checker.dmb();
			}
			return;
		}
		this.dlt();
		this.dlr();
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			this.dko(0);
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			Debug.Log(a.nxu());
			return;
		}
		if (PlayerPrefs.GetInt(a.nxv(), 0) == 1)
		{
			this.currentSlot = PlayerPrefs.GetInt(a.nxw(), 0);
			Debug.Log(a.nxx() + this.currentSlot.ToString());
			Debug.Log(a.nxy() + PlayerPrefs.GetInt(a.nxz(), 0).ToString());
			PlayerPrefs.DeleteKey(a.nya());
			PlayerPrefs.DeleteKey(a.nyb());
			PlayerPrefs.Save();
			Debug.Log(a.nyc() + this.currentSlot.ToString());
			this.kqg = false;
			this.kqh = false;
			MainController.kfg.gameDataMng.init();
			this.dkq();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			Debug.Log(string.Format(a.nyd(), this.currentSlot));
			MainController.kfg.dLC_Checker.dmb();
			return;
		}
		int num = this.dlc();
		if (num != -1 && this.dkt(num))
		{
			this.dks(num);
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			Debug.Log(string.Format(a.nye(), num));
		}
		else
		{
			this.dko(this.dlb());
			Debug.Log(a.nyf());
		}
		if (MainController.kfg != null && MainController.kfg.dLC_Checker != null)
		{
			MainController.kfg.dLC_Checker.dmb();
		}
	}

	// Token: 0x06001F58 RID: 8024 RVA: 0x000FFDD9 File Offset: 0x000FDFD9
	public bool dvf(int a)
	{
		return this.dkt(a) && fs.djk(Path.Combine(this.nwr, string.Format(a.nyg(), a)));
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x000FFE08 File Offset: 0x000FE008
	public GameSaveData bit(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.nyh(), a));
		string text2 = text + a.nyi();
		if (!File.Exists(text))
		{
			return null;
		}
		GameSaveData gameSaveData2;
		try
		{
			Debug.Log(string.Format(a.nyj(), a, text));
			string text3;
			if (fs.djk(text))
			{
				text3 = fs.dji(File.ReadAllBytes(text));
				Debug.Log(string.Format(a.nyk(), a));
			}
			else
			{
				text3 = File.ReadAllText(text);
				Debug.Log(string.Format(a.nyl(), a));
			}
			if (string.IsNullOrWhiteSpace(text3))
			{
				throw new Exception(a.nym());
			}
			Debug.Log(string.Format(a.nyn(), a, text3.Length));
			Debug.Log(string.Format(a.nyo(), a, text3.Substring(0, Mathf.Min(2, text3.Length))));
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			Debug.Log(string.Format(a.nyp(), a));
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text3, jsonSerializerSettings);
			if (gameSaveData == null)
			{
				Debug.LogError(string.Format(a.nyq(), a));
				gameSaveData2 = null;
			}
			else
			{
				Debug.Log(string.Format(a.nyr(), a, gameSaveData.version));
				gameSaveData2 = gameSaveData;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.nys(), a, ex.Message));
			Debug.LogError(string.Format(a.nyt(), ex));
			if (File.Exists(text2))
			{
				try
				{
					string text4;
					if (fs.djk(text2))
					{
						text4 = fs.dji(File.ReadAllBytes(text2));
					}
					else
					{
						text4 = File.ReadAllText(text2);
					}
					if (string.IsNullOrWhiteSpace(text4))
					{
						throw new Exception(a.nyu());
					}
					Debug.LogWarning(a.nyv());
					JsonSerializerSettings jsonSerializerSettings2 = new JsonSerializerSettings
					{
						TypeNameHandling = TypeNameHandling.All,
						ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
						PreserveReferencesHandling = PreserveReferencesHandling.None,
						ContractResolver = new SaveManager.fv()
					};
					return JsonConvert.DeserializeObject<GameSaveData>(text4, jsonSerializerSettings2);
				}
				catch (Exception ex2)
				{
					Debug.LogError(a.nyw() + ex2.Message);
					Debug.LogError(string.Format(a.nyx(), ex2));
					return null;
				}
			}
			Debug.LogError(a.nyy());
			gameSaveData2 = null;
		}
		return gameSaveData2;
	}

	// Token: 0x06001F5A RID: 8026 RVA: 0x001000A8 File Offset: 0x000FE2A8
	public bool ku(int a)
	{
		return this.dkt(a) && fs.djk(Path.Combine(this.nwr, string.Format(a.nyz(), a)));
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x001000D5 File Offset: 0x000FE2D5
	public void dll()
	{
		this.kqh = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.nza());
			return;
		}
		Debug.LogWarning(a.nzb());
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x00100104 File Offset: 0x000FE304
	public bool ncb(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.nzc(), a));
		if (!File.Exists(text))
		{
			return false;
		}
		bool flag;
		try
		{
			string text2;
			if (fs.djk(text))
			{
				text2 = fs.dji(File.ReadAllBytes(text));
			}
			else
			{
				text2 = File.ReadAllText(text);
			}
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text2, jsonSerializerSettings);
			if (gameSaveData == null || gameSaveData.townSaveData == null)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nzd() + ex.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x001001C8 File Offset: 0x000FE3C8
	public void dxp(int a)
	{
		if (File.Exists(Path.Combine(this.nwr, string.Format(a.nze(), a))))
		{
			GameSaveData gameSaveData = this.dku(a);
			Debug.Log(string.Format(a.nzf(), a));
			Debug.Log(string.Format(a.nzg(), gameSaveData.townSaveData.town_level));
			Debug.Log(string.Format(a.nzh(), gameSaveData.townSaveData.honor));
			Debug.Log(string.Format(a.nzi(), gameSaveData.townSaveData.coin));
			Debug.Log(string.Format(a.nzj(), (float)gameSaveData.gameTime * -5792f * 7772f / GameTime.GameTimeScale));
			Debug.Log(string.Format(a.nzk(), gameSaveData.houses.Count));
			Debug.Log(string.Format(a.nzl(), gameSaveData.monsters.Count));
			int num = 0;
			foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
			{
				num += buildingSaveData.buildingUnit.residents.Count;
			}
			Debug.Log(string.Format(a.nzm(), num));
			return;
		}
		Debug.Log(string.Format(a.nzn(), a));
	}

	// Token: 0x06001F5E RID: 8030 RVA: 0x00100360 File Offset: 0x000FE560
	public bool jcy()
	{
		return this.kqg;
	}

	// Token: 0x06001F5F RID: 8031 RVA: 0x00100368 File Offset: 0x000FE568
	public void i(int a)
	{
		PlayerPrefs.SetInt(a.nzo(), 1);
		PlayerPrefs.SetInt(a.nzp(), a);
		PlayerPrefs.Save();
		this.dkw();
	}

	// Token: 0x06001F60 RID: 8032 RVA: 0x0010038C File Offset: 0x000FE58C
	public void csc(TutorialSaveData a)
	{
		this.kqi = a;
		if (a == null)
		{
			Debug.Log(a.nzq());
			return;
		}
		Debug.Log(string.Format(a.nzr(), a.step, a.pointType, a.dialogueIndex));
	}

	// Token: 0x06001F61 RID: 8033 RVA: 0x001003E0 File Offset: 0x000FE5E0
	public int dlb()
	{
		for (int i = 0; i < 3; i++)
		{
			if (!this.dkt(i))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x00100405 File Offset: 0x000FE605
	public void mpo(int a)
	{
		PlayerPrefs.SetInt(a.nzs(), 1);
		PlayerPrefs.SetInt(a.nzt(), a);
		PlayerPrefs.Save();
		this.dkw();
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x00100428 File Offset: 0x000FE628
	private void dpr(List<DecorateData> a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.nzu());
			return;
		}
		Dictionary<int, DecorateData> dictionary = new Dictionary<int, DecorateData>();
		foreach (DecorateData decorateData in a)
		{
			if (!dictionary.ContainsKey(decorateData.id))
			{
				dictionary[decorateData.id] = decorateData;
			}
		}
		for (int i = 0; i < MenuDataManager.kfu.decorateDataList.Count; i++)
		{
			DecorateData decorateData2 = MenuDataManager.kfu.decorateDataList[i];
			if (dictionary.ContainsKey(decorateData2.id))
			{
				DecorateData decorateData3 = dictionary[decorateData2.id];
				decorateData3.clv();
				MenuDataManager.kfu.decorateDataList[i] = decorateData3;
				dictionary.Remove(decorateData2.id);
			}
		}
		foreach (DecorateData decorateData4 in dictionary.Values)
		{
			decorateData4.clv();
			MenuDataManager.kfu.decorateDataList.Add(decorateData4);
		}
		Debug.Log(string.Format(a.nzv(), MenuDataManager.kfu.decorateDataList.Count));
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x00100588 File Offset: 0x000FE788
	public void izq()
	{
		GameTime.kek = 4750.0;
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x001005B8 File Offset: 0x000FE7B8
	public bool onw(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.nzw(), a));
		if (!File.Exists(text))
		{
			return false;
		}
		bool flag;
		try
		{
			string text2;
			if (fs.djk(text))
			{
				text2 = fs.dji(File.ReadAllBytes(text));
			}
			else
			{
				text2 = File.ReadAllText(text);
			}
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text2, jsonSerializerSettings);
			if (gameSaveData == null || gameSaveData.townSaveData == null)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nzx() + ex.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x0010067C File Offset: 0x000FE87C
	public void huj()
	{
		Debug.Log(a.nzy());
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i))
			{
				this.dlo(i);
			}
		}
		Debug.Log(a.nzz());
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x001006BC File Offset: 0x000FE8BC
	public SaveManager.fu dkz(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.kfd(), a));
		SaveManager.fu fu = new SaveManager.fu
		{
			kpl = a,
			kpm = false,
			kpw = (a == this.currentSlot)
		};
		if (File.Exists(text))
		{
			try
			{
				GameSaveData gameSaveData = this.dku(a);
				if (gameSaveData != null)
				{
					fu.kpm = true;
					fu.kpn = gameSaveData.townSaveData.hot_level;
					fu.kpo = gameSaveData.townSaveData.hot_cycle;
					fu.kpp = gameSaveData.townSaveData.honor;
					fu.kpq = gameSaveData.townSaveData.coin;
					fu.kpr = gameSaveData.townSaveData.gem;
					fu.kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / 60f / 60f;
					fu.kpt = gameSaveData.houses.Count;
					Debug.Log(a.oaa() + a.ToString() + a.oab() + gameSaveData.houses.Count.ToString());
					int num = 0;
					foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
					{
						num += buildingSaveData.buildingUnit.residents.Count;
					}
					fu.kpu = num;
					fu.kpv = File.GetLastWriteTime(text);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format(a.oac(), a, ex.Message));
			}
		}
		return fu;
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x00100890 File Offset: 0x000FEA90
	public void lli(bool a)
	{
		this.kqh = a;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.oad() + (a ? a.oaf() : a.oae()));
			return;
		}
		Debug.LogWarning(a.oag());
	}

	// Token: 0x06001F69 RID: 8041 RVA: 0x001008DC File Offset: 0x000FEADC
	public int dlw()
	{
		Debug.Log(a.oah());
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i) && this.dlv(i))
			{
				num++;
			}
		}
		Debug.Log(string.Format(a.oai(), num));
		return num;
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x00100930 File Offset: 0x000FEB30
	public void dkw()
	{
		GameTime.kek = 0.0;
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x00100960 File Offset: 0x000FEB60
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (!Directory.Exists(this.nwr))
		{
			Directory.CreateDirectory(this.nwr);
		}
		if (!Directory.Exists(this.nws))
		{
			Directory.CreateDirectory(this.nws);
		}
		if (!Directory.Exists(this.nwt))
		{
			Directory.CreateDirectory(this.nwt);
		}
		Debug.Log(a.oaj() + Application.persistentDataPath);
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06001F6C RID: 8044 RVA: 0x001009CC File Offset: 0x000FEBCC
	private string nws
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, this.user_id, a.oak());
		}
	}

	// Token: 0x06001F6D RID: 8045 RVA: 0x001009E4 File Offset: 0x000FEBE4
	private void fsd(List<DecorateData> a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.oal());
			return;
		}
		Dictionary<int, DecorateData> dictionary = new Dictionary<int, DecorateData>();
		foreach (DecorateData decorateData in a)
		{
			if (!dictionary.ContainsKey(decorateData.id))
			{
				dictionary[decorateData.id] = decorateData;
			}
		}
		for (int i = 0; i < MenuDataManager.kfu.decorateDataList.Count; i++)
		{
			DecorateData decorateData2 = MenuDataManager.kfu.decorateDataList[i];
			if (dictionary.ContainsKey(decorateData2.id))
			{
				DecorateData decorateData3 = dictionary[decorateData2.id];
				decorateData3.clv();
				MenuDataManager.kfu.decorateDataList[i] = decorateData3;
				dictionary.Remove(decorateData2.id);
			}
		}
		foreach (DecorateData decorateData4 in dictionary.Values)
		{
			decorateData4.clv();
			MenuDataManager.kfu.decorateDataList.Add(decorateData4);
		}
		Debug.Log(string.Format(a.oam(), MenuDataManager.kfu.decorateDataList.Count));
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x00100B44 File Offset: 0x000FED44
	public void hzh(int a)
	{
		if (File.Exists(Path.Combine(this.nwr, string.Format(a.oan(), a))))
		{
			GameSaveData gameSaveData = this.dku(a);
			Debug.Log(string.Format(a.oao(), a));
			Debug.Log(string.Format(a.oap(), gameSaveData.townSaveData.town_level));
			Debug.Log(string.Format(a.oaq(), gameSaveData.townSaveData.honor));
			Debug.Log(string.Format(a.oar(), gameSaveData.townSaveData.coin));
			Debug.Log(string.Format(a.oas(), (float)gameSaveData.gameTime * -7117f * 545f / GameTime.GameTimeScale));
			Debug.Log(string.Format(a.oat(), gameSaveData.houses.Count));
			Debug.Log(string.Format(a.oau(), gameSaveData.monsters.Count));
			int num = 0;
			foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
			{
				num += buildingSaveData.buildingUnit.residents.Count;
			}
			Debug.Log(string.Format(a.oav(), num));
			return;
		}
		Debug.Log(string.Format(a.oaw(), a));
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x00100CDC File Offset: 0x000FEEDC
	public void dlh(TutorialSaveData a)
	{
		this.kqi = a;
		if (a == null)
		{
			Debug.Log(a.oax());
			return;
		}
		Debug.Log(string.Format(a.oay(), a.step, a.pointType, a.dialogueIndex));
	}

	// Token: 0x06001F70 RID: 8048 RVA: 0x00100D30 File Offset: 0x000FEF30
	public void dzg()
	{
		if (this.currentSlot == -1)
		{
			Debug.LogError(a.oaz());
			return;
		}
		GameSaveData gameSaveData = new GameSaveData();
		gameSaveData.townSaveData.honor = TownMng.kli.nvn;
		gameSaveData.townSaveData.coin = TownMng.kli.nvo;
		gameSaveData.townSaveData.gem = TownMng.kli.nvp;
		gameSaveData.townSaveData.hot = TownMng.kli.nvk;
		gameSaveData.townSaveData.hot_level = TownMng.kli.nvm;
		gameSaveData.townSaveData.hot_cycle = TownMng.kli.hot_cycle;
		gameSaveData.townSaveData.town_level = TownMng.kli.town_level;
		gameSaveData.townSaveData.townData = TownMng.kli.townData;
		gameSaveData.townSaveData.IsAutoSpawnActive = TownMng.kli.IsAutoSpawnActive;
		gameSaveData.townSaveData.isDefenseAutoGenerate = TownMng.kli.isDefenseAutoGenerate;
		gameSaveData.townSaveData.isTutorialCompleted = this.kqg;
		gameSaveData.townSaveData.isAdvancedTutorialCompleted = this.kqh;
		gameSaveData.townSaveData.tutorialSaveData = this.kqi;
		gameSaveData.townSaveData.game_mode = TownMng.kli.game_mode;
		gameSaveData.townSaveData.boss_time_max = TownMng.kli.boss_time_max;
		gameSaveData.townSaveData.boss_time_remain = TownMng.kli.boss_time_remain;
		gameSaveData.townSaveData.isAutoBoss = MenuDataManager.kfu.isAutoBoss;
		gameSaveData.townSaveData.townBuffs = TownMng.kli.townBuffs;
		gameSaveData.altar.altarUnit = TownMng.kli.altar.GetComponent<AltarController>().altarUnit;
		gameSaveData.pnDecorateData = MenuDataManager.kfu.pnDecorateData;
		gameSaveData.genMonsterData = MenuDataManager.kfu.genMonsterData;
		gameSaveData.decorateDataList = MenuDataManager.kfu.decorateDataList;
		gameSaveData.monsterDropDict = MenuDataManager.kfu.monsterDropDict;
		gameSaveData.codexDataDict = MenuDataManager.kfu.cjy();
		gameSaveData.autoGenMonsterData = MenuDataManager.kfu.autoGenMonsterData;
		gameSaveData.inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		gameSaveData.bar_data = MenuDataManager.kfu.bar_data;
		gameSaveData.houses = new List<BuildingSaveData>();
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			BuildingUnit buildingUnit = gameObject.GetComponent<BuildingController>().buildingUnit;
			if (buildingUnit.is_already_build)
			{
				BuildingSaveData buildingSaveData = new BuildingSaveData();
				buildingSaveData.buildingUnit = buildingUnit;
				gameSaveData.houses.Add(buildingSaveData);
			}
		}
		gameSaveData.tombs = new List<TombSaveData>();
		foreach (GameObject gameObject2 in TownMng.kli.tombs)
		{
			TombSaveData tombSaveData = new TombSaveData();
			tombSaveData.gold = gameObject2.GetComponent<Tomb>().gold;
			tombSaveData.heroUnit = gameObject2.GetComponent<Tomb>().heroUnit;
			tombSaveData.position = new SerializableVector3(gameObject2.transform.position);
			gameSaveData.tombs.Add(tombSaveData);
		}
		gameSaveData.heroicSpirits = new List<HeroicSpiritSaveData>();
		foreach (GameObject gameObject3 in TownMng.kli.heroicSpirits)
		{
			HeroicSpiritSaveData heroicSpiritSaveData = new HeroicSpiritSaveData();
			heroicSpiritSaveData.heroicSpiritUnit = gameObject3.GetComponent<HeroManager>().heroUnit;
			heroicSpiritSaveData.position = new SerializableVector3(gameObject3.transform.position);
			gameSaveData.heroicSpirits.Add(heroicSpiritSaveData);
		}
		gameSaveData.eggs = new List<EggSaveData>();
		Debug.Log(a.oba() + TownMng.kli.eggs.Count.ToString());
		foreach (GameObject gameObject4 in TownMng.kli.eggs)
		{
			EggSaveData eggSaveData = new EggSaveData();
			eggSaveData.eggUnit = gameObject4.GetComponent<EggManager>().eggUnit;
			eggSaveData.position = new SerializableVector3(gameObject4.transform.position);
			gameSaveData.eggs.Add(eggSaveData);
		}
		gameSaveData.heroes = new List<HeroSaveData>();
		foreach (GameObject gameObject5 in TownMng.kli.heros)
		{
			HeroSaveData heroSaveData = new HeroSaveData();
			heroSaveData.heroUnit = gameObject5.GetComponent<HeroManager>().heroUnit;
			heroSaveData.position = new SerializableVector3(gameObject5.transform.position);
			gameSaveData.heroes.Add(heroSaveData);
		}
		gameSaveData.monsters = new List<MonsterSaveData>();
		TownMng.kli.monsters.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dka));
		foreach (GameObject gameObject6 in TownMng.kli.monsters)
		{
			if (gameObject6 == null)
			{
				Debug.LogError(a.obb());
			}
			else
			{
				MonsterManager component = gameObject6.GetComponent<MonsterManager>();
				if (!(component == null))
				{
					MonsterSaveData monsterSaveData = new MonsterSaveData();
					monsterSaveData.monsterUnit = component.monsterUnit;
					monsterSaveData.position = new SerializableVector3(gameObject6.transform.position);
					gameSaveData.monsters.Add(monsterSaveData);
				}
			}
		}
		gameSaveData.monsterCanBeUnlockDict = TownMng.kli.nvq;
		gameSaveData.items = new List<ItemUnit>();
		foreach (GameObject gameObject7 in TownMng.kli.items)
		{
			ItemUnit itemUnit = gameObject7.GetComponent<ItemManager>().itemUnit;
			gameSaveData.items.Add(itemUnit);
		}
		gameSaveData.monsterUnlockConditions = UnlockConditionMng.kln.unlockCondition.monsterUnlockDataList;
		gameSaveData.teams = MainController.kfg.teamManager.teams;
		gameSaveData.townSaveData.teamNum = MainController.kfg.teamManager.teamNum;
		gameSaveData.friends = MainController.kfg.friendshipMng.friendships;
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			gameSaveData.heroPseudoRandomDataList = MainController.kfg.heroPseudoRandomManager.cig();
			string text = a.obc();
			List<HeroPseudoRandomData> heroPseudoRandomDataList = gameSaveData.heroPseudoRandomDataList;
			Debug.Log(string.Format(text, (heroPseudoRandomDataList != null) ? heroPseudoRandomDataList.Count : 0));
		}
		else
		{
			Debug.LogWarning(a.obd());
		}
		gameSaveData.gameTime = GameTime.kek;
		if (MainController.kfg.activityEventManager != null)
		{
			gameSaveData.activityEventData = MainController.kfg.activityEventManager.cap();
			Debug.Log(a.obe());
		}
		else
		{
			Debug.LogWarning(a.obf());
		}
		gameSaveData.settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
		if (SteamAchievementTracker.nxa != null)
		{
			gameSaveData.steamAchievementStats = SteamAchievementTracker.nxa.dpe();
			Debug.Log(a.obg());
		}
		else
		{
			Debug.LogWarning(a.obh());
		}
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.All,
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
			PreserveReferencesHandling = PreserveReferencesHandling.None,
			ContractResolver = new SaveManager.fv()
		};
		string text2 = JsonConvert.SerializeObject(gameSaveData, Formatting.Indented, jsonSerializerSettings);
		string text3 = Path.Combine(this.nwr, string.Format(a.obi(), this.currentSlot));
		string text4 = text3 + a.obj();
		string text5 = text3 + a.obk();
		try
		{
			byte[] array = fs.djh(text2);
			File.WriteAllBytes(text4, array);
			try
			{
				if (!File.Exists(text3))
				{
					File.Move(text4, text3);
				}
				else
				{
					File.Copy(text3, text5, true);
					File.Replace(text4, text3, text5);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.obl() + ex.Message);
				if (File.Exists(text4))
				{
					File.Delete(text4);
				}
				throw;
			}
			Debug.Log(string.Format(a.obm(), this.currentSlot));
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.obn() + ex2.Message);
			throw;
		}
	}

	// Token: 0x06001F71 RID: 8049 RVA: 0x001015FC File Offset: 0x000FF7FC
	public void yu(TutorialSaveData a)
	{
		this.kqi = a;
		if (a == null)
		{
			Debug.Log(a.obo());
			return;
		}
		Debug.Log(string.Format(a.obp(), a.step, a.pointType, a.dialogueIndex));
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x0010164E File Offset: 0x000FF84E
	public bool dlx(int a)
	{
		return this.dkt(a) && fs.djk(Path.Combine(this.nwr, string.Format(a.kfd(), a)));
	}

	// Token: 0x06001F73 RID: 8051 RVA: 0x0010167C File Offset: 0x000FF87C
	public void kqv()
	{
		GameTime.kek = -1826.0;
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	// Token: 0x06001F74 RID: 8052 RVA: 0x001016AC File Offset: 0x000FF8AC
	private void gon()
	{
		try
		{
			Debug.Log(a.obq());
			if (!Directory.Exists(this.nwr))
			{
				Debug.Log(a.obr());
			}
			else
			{
				string version = Application.version;
				int num = 0;
				for (int i = 0; i < 3; i++)
				{
					string text = Path.Combine(this.nwr, string.Format(a.obs(), i));
					if (File.Exists(text))
					{
						try
						{
							string text2 = this.dls(text);
							if (string.IsNullOrEmpty(text2))
							{
								Debug.LogWarning(string.Format(a.obt(), i));
								text2 = a.obu();
							}
							ea ea = SaveMigrationManager.cru(text2, version);
							if (!ea.kij)
							{
								Debug.LogWarning(string.Format(a.obv(), i, ea.kim));
							}
							else if (!ea.kik)
							{
								Debug.Log(string.Format(a.obw(), i));
							}
							else
							{
								Debug.Log(string.Format(a.obx(), i, text2, version));
								if (SaveMigrationManager.crv(text, text2, version))
								{
									num++;
									Debug.Log(string.Format(a.oby(), i));
								}
								else
								{
									Debug.LogError(string.Format(a.obz(), i));
								}
							}
						}
						catch (Exception ex)
						{
							Debug.LogError(string.Format(a.oca(), i, ex.Message));
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.ocb(), num));
				}
				else
				{
					Debug.Log(a.occ());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.ocd() + ex2.Message);
		}
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x00101890 File Offset: 0x000FFA90
	public bool[] cfb()
	{
		bool[] array = new bool[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = this.dlx(i);
		}
		return array;
	}

	// Token: 0x06001F76 RID: 8054 RVA: 0x001018BB File Offset: 0x000FFABB
	public TutorialSaveData hme()
	{
		return this.kqi;
	}

	// Token: 0x06001F77 RID: 8055 RVA: 0x001018C3 File Offset: 0x000FFAC3
	public int dlf()
	{
		return this.currentSlot;
	}

	// Token: 0x06001F78 RID: 8056 RVA: 0x001018CC File Offset: 0x000FFACC
	public void nis(bool a)
	{
		this.kqh = a;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.oce() + (a ? a.ocg() : a.ocf()));
			return;
		}
		Debug.LogWarning(a.och());
	}

	// Token: 0x06001F79 RID: 8057 RVA: 0x00101918 File Offset: 0x000FFB18
	private void dlz(List<DecorateData> a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.oci());
			return;
		}
		Dictionary<int, DecorateData> dictionary = new Dictionary<int, DecorateData>();
		foreach (DecorateData decorateData in a)
		{
			if (!dictionary.ContainsKey(decorateData.id))
			{
				dictionary[decorateData.id] = decorateData;
			}
		}
		for (int i = 0; i < MenuDataManager.kfu.decorateDataList.Count; i++)
		{
			DecorateData decorateData2 = MenuDataManager.kfu.decorateDataList[i];
			if (dictionary.ContainsKey(decorateData2.id))
			{
				DecorateData decorateData3 = dictionary[decorateData2.id];
				decorateData3.clv();
				MenuDataManager.kfu.decorateDataList[i] = decorateData3;
				dictionary.Remove(decorateData2.id);
			}
		}
		foreach (DecorateData decorateData4 in dictionary.Values)
		{
			decorateData4.clv();
			MenuDataManager.kfu.decorateDataList.Add(decorateData4);
		}
		Debug.Log(string.Format(a.ocj(), MenuDataManager.kfu.decorateDataList.Count));
	}

	// Token: 0x06001F7A RID: 8058 RVA: 0x00101A78 File Offset: 0x000FFC78
	public bool kxl(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.ock(), a));
			return false;
		}
		string text = Path.Combine(this.nwr, string.Format(a.ocl(), a));
		bool flag;
		try
		{
			if (fs.djk(text))
			{
				Debug.Log(string.Format(a.ocm(), a));
				flag = true;
			}
			else
			{
				string text2 = File.ReadAllText(text);
				string text3 = text + string.Format(a.ocn(), DateTime.Now);
				File.Copy(text, text3, true);
				Debug.Log(a.oco() + text3);
				byte[] array = fs.djh(text2);
				File.WriteAllBytes(text, array);
				Debug.Log(string.Format(a.ocp(), a));
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.ocq(), a, ex.Message));
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x00101BAC File Offset: 0x000FFDAC
	public void eki(int a)
	{
		this.currentSlot = a;
		this.kqg = false;
		this.kqh = false;
		MainController.kfg.gameDataMng.init();
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cqe();
		}
		this.dkq();
		Debug.Log(string.Format(a.ocr(), this.currentSlot));
	}

	// Token: 0x06001F7D RID: 8061 RVA: 0x00101C14 File Offset: 0x000FFE14
	public void otb()
	{
		this.kqg = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.ocs());
			return;
		}
		Debug.LogWarning(a.oct());
	}

	// Token: 0x06001F7E RID: 8062 RVA: 0x00101C41 File Offset: 0x000FFE41
	private string yf()
	{
		return Path.Combine(Application.persistentDataPath, this.user_id);
	}

	// Token: 0x06001F7F RID: 8063 RVA: 0x00101C54 File Offset: 0x000FFE54
	public bool dlv(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.ocu(), a));
			return false;
		}
		string text = Path.Combine(this.nwr, string.Format(a.kfd(), a));
		bool flag;
		try
		{
			if (fs.djk(text))
			{
				Debug.Log(string.Format(a.ocv(), a));
				flag = true;
			}
			else
			{
				string text2 = File.ReadAllText(text);
				string text3 = text + string.Format(a.ocw(), DateTime.Now);
				File.Copy(text, text3, true);
				Debug.Log(a.ocx() + text3);
				byte[] array = fs.djh(text2);
				File.WriteAllBytes(text, array);
				Debug.Log(string.Format(a.ocy(), a));
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.ocz(), a, ex.Message));
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F80 RID: 8064 RVA: 0x00101D54 File Offset: 0x000FFF54
	private string hvm()
	{
		return Path.Combine(Application.persistentDataPath, this.user_id, a.oda());
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x00101D6C File Offset: 0x000FFF6C
	public void dkv(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.kfd(), a));
		if (File.Exists(text))
		{
			File.Delete(text);
			if (a == this.currentSlot)
			{
				this.currentSlot = -1;
			}
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
		}
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x00101C41 File Offset: 0x000FFE41
	private string kat()
	{
		return Path.Combine(Application.persistentDataPath, this.user_id);
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x00101DD1 File Offset: 0x000FFFD1
	public bool dkt(int a)
	{
		return File.Exists(Path.Combine(this.nwr, string.Format(a.kfd(), a)));
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x00100360 File Offset: 0x000FE560
	public bool ktn()
	{
		return this.kqg;
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x00101DF4 File Offset: 0x000FFFF4
	private void mdy()
	{
		if (!Directory.Exists(this.nwr))
		{
			Debug.Log(a.odb());
			return;
		}
		Debug.Log(a.odc());
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (File.Exists(Path.Combine(this.nwr, string.Format(a.odd(), i))))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Debug.Log(a.ode());
			return;
		}
		int num = 0;
		string[] array = new string[]
		{
			a.odf(),
			a.odg(),
			a.odh()
		};
		for (int j = 0; j < array.Length; j++)
		{
			string text = Path.Combine(this.nwr, array[j]);
			string text2 = Path.Combine(this.nwr, string.Format(a.odi(), j));
			if (File.Exists(text))
			{
				try
				{
					File.Move(text, text2);
					num++;
					Debug.Log(string.Format(a.odj(), array[j], j));
				}
				catch (Exception ex)
				{
					Debug.LogError(a.odk() + array[j] + a.odl() + ex.Message);
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format(a.odm(), num));
			return;
		}
		Debug.Log(a.odn());
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x00101F58 File Offset: 0x00100158
	public GameSaveData dku(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.kfd(), a));
		string text2 = text + a.koh();
		if (!File.Exists(text))
		{
			return null;
		}
		GameSaveData gameSaveData2;
		try
		{
			Debug.Log(string.Format(a.odo(), a, text));
			string text3;
			if (fs.djk(text))
			{
				text3 = fs.dji(File.ReadAllBytes(text));
				Debug.Log(string.Format(a.odp(), a));
			}
			else
			{
				text3 = File.ReadAllText(text);
				Debug.Log(string.Format(a.odq(), a));
			}
			if (string.IsNullOrWhiteSpace(text3))
			{
				throw new Exception(a.odr());
			}
			Debug.Log(string.Format(a.ods(), a, text3.Length));
			Debug.Log(string.Format(a.odt(), a, text3.Substring(0, Mathf.Min(100, text3.Length))));
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			Debug.Log(string.Format(a.odu(), a));
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text3, jsonSerializerSettings);
			if (gameSaveData == null)
			{
				Debug.LogError(string.Format(a.odv(), a));
				gameSaveData2 = null;
			}
			else
			{
				Debug.Log(string.Format(a.odw(), a, gameSaveData.version));
				gameSaveData2 = gameSaveData;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.odx(), a, ex.Message));
			Debug.LogError(string.Format(a.ody(), ex));
			if (File.Exists(text2))
			{
				try
				{
					string text4;
					if (fs.djk(text2))
					{
						text4 = fs.dji(File.ReadAllBytes(text2));
					}
					else
					{
						text4 = File.ReadAllText(text2);
					}
					if (string.IsNullOrWhiteSpace(text4))
					{
						throw new Exception(a.odz());
					}
					Debug.LogWarning(a.oea());
					JsonSerializerSettings jsonSerializerSettings2 = new JsonSerializerSettings
					{
						TypeNameHandling = TypeNameHandling.All,
						ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
						PreserveReferencesHandling = PreserveReferencesHandling.None,
						ContractResolver = new SaveManager.fv()
					};
					return JsonConvert.DeserializeObject<GameSaveData>(text4, jsonSerializerSettings2);
				}
				catch (Exception ex2)
				{
					Debug.LogError(a.oeb() + ex2.Message);
					Debug.LogError(string.Format(a.oec(), ex2));
					return null;
				}
			}
			Debug.LogError(a.oed());
			gameSaveData2 = null;
		}
		return gameSaveData2;
	}

	// Token: 0x06001F87 RID: 8071 RVA: 0x001021FC File Offset: 0x001003FC
	public SaveManager.fu[] bso()
	{
		SaveManager.fu[] array = new SaveManager.fu[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = new SaveManager.fu
			{
				kpl = i,
				kpm = false,
				kpw = (i == this.currentSlot)
			};
			string text = Path.Combine(this.nwr, string.Format(a.oee(), i));
			if (File.Exists(text))
			{
				try
				{
					GameSaveData gameSaveData = this.dku(i);
					if (gameSaveData != null)
					{
						array[i].kpm = true;
						array[i].kpn = gameSaveData.townSaveData.hot_level;
						array[i].kpo = gameSaveData.townSaveData.hot_cycle;
						array[i].kpp = gameSaveData.townSaveData.honor;
						array[i].kpq = gameSaveData.townSaveData.coin;
						array[i].kpr = gameSaveData.townSaveData.gem;
						array[i].kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / 7041f / 7395f;
						array[i].kpt = gameSaveData.houses.Count;
						Debug.Log(a.oef() + i.ToString() + a.oeg() + gameSaveData.houses.Count.ToString());
						int num = 0;
						foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
						{
							num += buildingSaveData.buildingUnit.residents.Count;
						}
						array[i].kpu = num;
						array[i].kpv = File.GetLastWriteTime(text);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Format(a.oeh(), i, ex.Message));
				}
			}
		}
		return array;
	}

	// Token: 0x06001F88 RID: 8072 RVA: 0x00102400 File Offset: 0x00100600
	public GameSaveData gop(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.oei(), a));
		string text2 = text + a.oej();
		if (!File.Exists(text))
		{
			return null;
		}
		GameSaveData gameSaveData2;
		try
		{
			Debug.Log(string.Format(a.oek(), a, text));
			string text3;
			if (fs.djk(text))
			{
				text3 = fs.dji(File.ReadAllBytes(text));
				Debug.Log(string.Format(a.oel(), a));
			}
			else
			{
				text3 = File.ReadAllText(text);
				Debug.Log(string.Format(a.oem(), a));
			}
			if (string.IsNullOrWhiteSpace(text3))
			{
				throw new Exception(a.oen());
			}
			Debug.Log(string.Format(a.oeo(), a, text3.Length));
			Debug.Log(string.Format(a.oep(), a, text3.Substring(0, Mathf.Min(-17, text3.Length))));
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			Debug.Log(string.Format(a.oeq(), a));
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text3, jsonSerializerSettings);
			if (gameSaveData == null)
			{
				Debug.LogError(string.Format(a.oer(), a));
				gameSaveData2 = null;
			}
			else
			{
				Debug.Log(string.Format(a.oes(), a, gameSaveData.version));
				gameSaveData2 = gameSaveData;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.oet(), a, ex.Message));
			Debug.LogError(string.Format(a.oeu(), ex));
			if (File.Exists(text2))
			{
				try
				{
					string text4;
					if (fs.djk(text2))
					{
						text4 = fs.dji(File.ReadAllBytes(text2));
					}
					else
					{
						text4 = File.ReadAllText(text2);
					}
					if (string.IsNullOrWhiteSpace(text4))
					{
						throw new Exception(a.oev());
					}
					Debug.LogWarning(a.oew());
					JsonSerializerSettings jsonSerializerSettings2 = new JsonSerializerSettings
					{
						TypeNameHandling = TypeNameHandling.All,
						ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
						PreserveReferencesHandling = PreserveReferencesHandling.None,
						ContractResolver = new SaveManager.fv()
					};
					return JsonConvert.DeserializeObject<GameSaveData>(text4, jsonSerializerSettings2);
				}
				catch (Exception ex2)
				{
					Debug.LogError(a.oex() + ex2.Message);
					Debug.LogError(string.Format(a.oey(), ex2));
					return null;
				}
			}
			Debug.LogError(a.oez());
			gameSaveData2 = null;
		}
		return gameSaveData2;
	}

	// Token: 0x06001F89 RID: 8073 RVA: 0x001026A4 File Offset: 0x001008A4
	private void gip()
	{
		if (!Directory.Exists(this.nwr))
		{
			Directory.CreateDirectory(this.nwr);
		}
		if (!Directory.Exists(this.nws))
		{
			Directory.CreateDirectory(this.nws);
		}
		if (!Directory.Exists(this.nwt))
		{
			Directory.CreateDirectory(this.nwt);
		}
		Debug.Log(a.ofa() + Application.persistentDataPath);
	}

	// Token: 0x06001F8A RID: 8074 RVA: 0x00102710 File Offset: 0x00100910
	private void dlp(int a)
	{
		try
		{
			string text = string.Format(a.nxl(), a);
			string[] files = Directory.GetFiles(this.nws, text);
			if (files.Length > 3)
			{
				Array.Sort<string>(files, new Comparison<string>(SaveManager.<>c.<>9.dki));
				for (int i = 3; i < files.Length; i++)
				{
					File.Delete(files[i]);
					Debug.Log(a.ofb() + Path.GetFileName(files[i]));
				}
				Debug.Log(string.Format(a.ofc(), a, 3));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.ofd(), a, ex.Message));
		}
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x001027E4 File Offset: 0x001009E4
	private void dr()
	{
		try
		{
			Debug.Log(a.ofe());
			if (!Directory.Exists(this.nwr))
			{
				Debug.Log(a.off());
			}
			else
			{
				string version = Application.version;
				int num = 0;
				for (int i = 0; i < 3; i++)
				{
					string text = Path.Combine(this.nwr, string.Format(a.ofg(), i));
					if (File.Exists(text))
					{
						try
						{
							string text2 = this.dls(text);
							if (string.IsNullOrEmpty(text2))
							{
								Debug.LogWarning(string.Format(a.ofh(), i));
								text2 = a.ofi();
							}
							ea ea = SaveMigrationManager.cru(text2, version);
							if (!ea.kij)
							{
								Debug.LogWarning(string.Format(a.ofj(), i, ea.kim));
							}
							else if (!ea.kik)
							{
								Debug.Log(string.Format(a.ofk(), i));
							}
							else
							{
								Debug.Log(string.Format(a.ofl(), i, text2, version));
								if (SaveMigrationManager.crv(text, text2, version))
								{
									num++;
									Debug.Log(string.Format(a.ofm(), i));
								}
								else
								{
									Debug.LogError(string.Format(a.ofn(), i));
								}
							}
						}
						catch (Exception ex)
						{
							Debug.LogError(string.Format(a.ofo(), i, ex.Message));
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.ofp(), num));
				}
				else
				{
					Debug.Log(a.ofq());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.ofr() + ex2.Message);
		}
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x001029C8 File Offset: 0x00100BC8
	public void xu(int a)
	{
		PlayerPrefs.SetInt(a.ofs(), 1);
		PlayerPrefs.SetInt(a.oft(), a);
		PlayerPrefs.Save();
		this.dkw();
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x001029EC File Offset: 0x00100BEC
	public void gvl(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.ofu(), a));
		if (File.Exists(text))
		{
			File.Delete(text);
			if (a == this.currentSlot)
			{
				this.currentSlot = -1;
			}
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
		}
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x00102A54 File Offset: 0x00100C54
	public bool[] dly()
	{
		bool[] array = new bool[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = this.dlx(i);
		}
		return array;
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x00102A7F File Offset: 0x00100C7F
	public void dlk()
	{
		this.kqg = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.ofv());
			return;
		}
		Debug.LogWarning(a.ofw());
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x00102AAC File Offset: 0x00100CAC
	public void dlg(bool a)
	{
		this.kqg = a;
		Debug.Log(a.ofx() + a.ToString());
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x00102ACC File Offset: 0x00100CCC
	public void dlo(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.ofy(), a));
			return;
		}
		try
		{
			string text = Path.Combine(this.nwr, string.Format(a.kfd(), a));
			string text2 = DateTime.Now.ToString(a.kog());
			string text3 = string.Format(a.ofz(), a, text2);
			string text4 = Path.Combine(this.nws, text3);
			File.Copy(text, text4, true);
			Debug.Log(string.Format(a.oga(), a, text3));
			this.dlp(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.ogb(), a, ex.Message));
		}
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x00102B9C File Offset: 0x00100D9C
	public void bxz()
	{
		Debug.Log(a.ogc());
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i))
			{
				this.dlo(i);
			}
		}
		Debug.Log(a.ogd());
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x00102BD9 File Offset: 0x00100DD9
	public bool kqk()
	{
		return this.kqh;
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06001F94 RID: 8084 RVA: 0x00102BE1 File Offset: 0x00100DE1
	private string nwt
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, this.user_id, a.kqp());
		}
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x00102BD9 File Offset: 0x00100DD9
	public bool ikr()
	{
		return this.kqh;
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x00100360 File Offset: 0x000FE560
	public bool ngo()
	{
		return this.kqg;
	}

	// Token: 0x06001F97 RID: 8087 RVA: 0x00102BF8 File Offset: 0x00100DF8
	public void dkq()
	{
		if (this.currentSlot == -1)
		{
			Debug.LogError(a.oge());
			return;
		}
		GameSaveData gameSaveData = new GameSaveData();
		gameSaveData.townSaveData.honor = TownMng.kli.nvn;
		gameSaveData.townSaveData.coin = TownMng.kli.nvo;
		gameSaveData.townSaveData.gem = TownMng.kli.nvp;
		gameSaveData.townSaveData.hot = TownMng.kli.nvk;
		gameSaveData.townSaveData.hot_level = TownMng.kli.nvm;
		gameSaveData.townSaveData.hot_cycle = TownMng.kli.hot_cycle;
		gameSaveData.townSaveData.town_level = TownMng.kli.town_level;
		gameSaveData.townSaveData.townData = TownMng.kli.townData;
		gameSaveData.townSaveData.IsAutoSpawnActive = TownMng.kli.IsAutoSpawnActive;
		gameSaveData.townSaveData.isDefenseAutoGenerate = TownMng.kli.isDefenseAutoGenerate;
		gameSaveData.townSaveData.isTutorialCompleted = this.kqg;
		gameSaveData.townSaveData.isAdvancedTutorialCompleted = this.kqh;
		gameSaveData.townSaveData.tutorialSaveData = this.kqi;
		gameSaveData.townSaveData.game_mode = TownMng.kli.game_mode;
		gameSaveData.townSaveData.boss_time_max = TownMng.kli.boss_time_max;
		gameSaveData.townSaveData.boss_time_remain = TownMng.kli.boss_time_remain;
		gameSaveData.townSaveData.isAutoBoss = MenuDataManager.kfu.isAutoBoss;
		gameSaveData.townSaveData.townBuffs = TownMng.kli.townBuffs;
		gameSaveData.altar.altarUnit = TownMng.kli.altar.GetComponent<AltarController>().altarUnit;
		gameSaveData.pnDecorateData = MenuDataManager.kfu.pnDecorateData;
		gameSaveData.genMonsterData = MenuDataManager.kfu.genMonsterData;
		gameSaveData.decorateDataList = MenuDataManager.kfu.decorateDataList;
		gameSaveData.monsterDropDict = MenuDataManager.kfu.monsterDropDict;
		gameSaveData.codexDataDict = MenuDataManager.kfu.cjy();
		gameSaveData.autoGenMonsterData = MenuDataManager.kfu.autoGenMonsterData;
		gameSaveData.inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		gameSaveData.bar_data = MenuDataManager.kfu.bar_data;
		gameSaveData.houses = new List<BuildingSaveData>();
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			BuildingUnit buildingUnit = gameObject.GetComponent<BuildingController>().buildingUnit;
			if (buildingUnit.is_already_build)
			{
				BuildingSaveData buildingSaveData = new BuildingSaveData();
				buildingSaveData.buildingUnit = buildingUnit;
				gameSaveData.houses.Add(buildingSaveData);
			}
		}
		gameSaveData.tombs = new List<TombSaveData>();
		foreach (GameObject gameObject2 in TownMng.kli.tombs)
		{
			TombSaveData tombSaveData = new TombSaveData();
			tombSaveData.gold = gameObject2.GetComponent<Tomb>().gold;
			tombSaveData.heroUnit = gameObject2.GetComponent<Tomb>().heroUnit;
			tombSaveData.position = new SerializableVector3(gameObject2.transform.position);
			gameSaveData.tombs.Add(tombSaveData);
		}
		gameSaveData.heroicSpirits = new List<HeroicSpiritSaveData>();
		foreach (GameObject gameObject3 in TownMng.kli.heroicSpirits)
		{
			HeroicSpiritSaveData heroicSpiritSaveData = new HeroicSpiritSaveData();
			heroicSpiritSaveData.heroicSpiritUnit = gameObject3.GetComponent<HeroManager>().heroUnit;
			heroicSpiritSaveData.position = new SerializableVector3(gameObject3.transform.position);
			gameSaveData.heroicSpirits.Add(heroicSpiritSaveData);
		}
		gameSaveData.eggs = new List<EggSaveData>();
		Debug.Log(a.ogf() + TownMng.kli.eggs.Count.ToString());
		foreach (GameObject gameObject4 in TownMng.kli.eggs)
		{
			EggSaveData eggSaveData = new EggSaveData();
			eggSaveData.eggUnit = gameObject4.GetComponent<EggManager>().eggUnit;
			eggSaveData.position = new SerializableVector3(gameObject4.transform.position);
			gameSaveData.eggs.Add(eggSaveData);
		}
		gameSaveData.heroes = new List<HeroSaveData>();
		foreach (GameObject gameObject5 in TownMng.kli.heros)
		{
			HeroSaveData heroSaveData = new HeroSaveData();
			heroSaveData.heroUnit = gameObject5.GetComponent<HeroManager>().heroUnit;
			heroSaveData.position = new SerializableVector3(gameObject5.transform.position);
			gameSaveData.heroes.Add(heroSaveData);
		}
		gameSaveData.monsters = new List<MonsterSaveData>();
		TownMng.kli.monsters.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dka));
		foreach (GameObject gameObject6 in TownMng.kli.monsters)
		{
			if (gameObject6 == null)
			{
				Debug.LogError(a.ogg());
			}
			else
			{
				MonsterManager component = gameObject6.GetComponent<MonsterManager>();
				if (!(component == null))
				{
					MonsterSaveData monsterSaveData = new MonsterSaveData();
					monsterSaveData.monsterUnit = component.monsterUnit;
					monsterSaveData.position = new SerializableVector3(gameObject6.transform.position);
					gameSaveData.monsters.Add(monsterSaveData);
				}
			}
		}
		gameSaveData.monsterCanBeUnlockDict = TownMng.kli.nvq;
		gameSaveData.items = new List<ItemUnit>();
		foreach (GameObject gameObject7 in TownMng.kli.items)
		{
			ItemUnit itemUnit = gameObject7.GetComponent<ItemManager>().itemUnit;
			gameSaveData.items.Add(itemUnit);
		}
		gameSaveData.monsterUnlockConditions = UnlockConditionMng.kln.unlockCondition.monsterUnlockDataList;
		gameSaveData.teams = MainController.kfg.teamManager.teams;
		gameSaveData.townSaveData.teamNum = MainController.kfg.teamManager.teamNum;
		gameSaveData.friends = MainController.kfg.friendshipMng.friendships;
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			gameSaveData.heroPseudoRandomDataList = MainController.kfg.heroPseudoRandomManager.cig();
			string text = a.ogh();
			List<HeroPseudoRandomData> heroPseudoRandomDataList = gameSaveData.heroPseudoRandomDataList;
			Debug.Log(string.Format(text, (heroPseudoRandomDataList != null) ? heroPseudoRandomDataList.Count : 0));
		}
		else
		{
			Debug.LogWarning(a.ogi());
		}
		gameSaveData.gameTime = GameTime.kek;
		if (MainController.kfg.activityEventManager != null)
		{
			gameSaveData.activityEventData = MainController.kfg.activityEventManager.cap();
			Debug.Log(a.ogj());
		}
		else
		{
			Debug.LogWarning(a.ogk());
		}
		gameSaveData.settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
		if (SteamAchievementTracker.nxa != null)
		{
			gameSaveData.steamAchievementStats = SteamAchievementTracker.nxa.dpe();
			Debug.Log(a.ogl());
		}
		else
		{
			Debug.LogWarning(a.ogm());
		}
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.All,
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
			PreserveReferencesHandling = PreserveReferencesHandling.None,
			ContractResolver = new SaveManager.fv()
		};
		string text2 = JsonConvert.SerializeObject(gameSaveData, Formatting.Indented, jsonSerializerSettings);
		string text3 = Path.Combine(this.nwr, string.Format(a.kfd(), this.currentSlot));
		string text4 = text3 + a.ogn();
		string text5 = text3 + a.koh();
		try
		{
			byte[] array = fs.djh(text2);
			File.WriteAllBytes(text4, array);
			try
			{
				if (!File.Exists(text3))
				{
					File.Move(text4, text3);
				}
				else
				{
					File.Copy(text3, text5, true);
					File.Replace(text4, text3, text5);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.ogo() + ex.Message);
				if (File.Exists(text4))
				{
					File.Delete(text4);
				}
				throw;
			}
			Debug.Log(string.Format(a.ogp(), this.currentSlot));
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.ogq() + ex2.Message);
			throw;
		}
	}

	// Token: 0x06001F98 RID: 8088 RVA: 0x001034C4 File Offset: 0x001016C4
	public SaveManager.fu kzm(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.ogr(), a));
		SaveManager.fu fu = new SaveManager.fu
		{
			kpl = a,
			kpm = false,
			kpw = (a == this.currentSlot)
		};
		if (File.Exists(text))
		{
			try
			{
				GameSaveData gameSaveData = this.dku(a);
				if (gameSaveData != null)
				{
					fu.kpm = true;
					fu.kpn = gameSaveData.townSaveData.hot_level;
					fu.kpo = gameSaveData.townSaveData.hot_cycle;
					fu.kpp = gameSaveData.townSaveData.honor;
					fu.kpq = gameSaveData.townSaveData.coin;
					fu.kpr = gameSaveData.townSaveData.gem;
					fu.kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / -9344f / -5678f;
					fu.kpt = gameSaveData.houses.Count;
					Debug.Log(a.ogs() + a.ToString() + a.ogt() + gameSaveData.houses.Count.ToString());
					int num = 0;
					foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
					{
						num += buildingSaveData.buildingUnit.residents.Count;
					}
					fu.kpu = num;
					fu.kpv = File.GetLastWriteTime(text);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format(a.ogu(), a, ex.Message));
			}
		}
		return fu;
	}

	// Token: 0x06001F99 RID: 8089 RVA: 0x001018BB File Offset: 0x000FFABB
	public TutorialSaveData dli()
	{
		return this.kqi;
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x00103698 File Offset: 0x00101898
	public void dlj(bool a)
	{
		this.kqh = a;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.ogv() + (a ? a.ogx() : a.ogw()));
			return;
		}
		Debug.LogWarning(a.ogy());
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x001036E4 File Offset: 0x001018E4
	public void dkp(int a)
	{
		PlayerPrefs.SetInt(a.ogz(), 1);
		PlayerPrefs.SetInt(a.oha(), a);
		PlayerPrefs.Save();
		this.dkw();
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x00103708 File Offset: 0x00101908
	private void dej()
	{
		try
		{
			Debug.Log(a.ohb());
			if (!Directory.Exists(this.nwr))
			{
				Debug.Log(a.ohc());
			}
			else
			{
				string version = Application.version;
				int num = 0;
				for (int i = 0; i < 3; i++)
				{
					string text = Path.Combine(this.nwr, string.Format(a.ohd(), i));
					if (File.Exists(text))
					{
						try
						{
							string text2 = this.dls(text);
							if (string.IsNullOrEmpty(text2))
							{
								Debug.LogWarning(string.Format(a.ohe(), i));
								text2 = a.ohf();
							}
							ea ea = SaveMigrationManager.cru(text2, version);
							if (!ea.kij)
							{
								Debug.LogWarning(string.Format(a.ohg(), i, ea.kim));
							}
							else if (!ea.kik)
							{
								Debug.Log(string.Format(a.ohh(), i));
							}
							else
							{
								Debug.Log(string.Format(a.ohi(), i, text2, version));
								if (SaveMigrationManager.crv(text, text2, version))
								{
									num++;
									Debug.Log(string.Format(a.ohj(), i));
								}
								else
								{
									Debug.LogError(string.Format(a.ohk(), i));
								}
							}
						}
						catch (Exception ex)
						{
							Debug.LogError(string.Format(a.ohl(), i, ex.Message));
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.ohm(), num));
				}
				else
				{
					Debug.Log(a.ohn());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.oho() + ex2.Message);
		}
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x001038EC File Offset: 0x00101AEC
	public void cai()
	{
		this.kqg = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.ohp());
			return;
		}
		Debug.LogWarning(a.ohq());
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x00101C41 File Offset: 0x000FFE41
	private string dbg()
	{
		return Path.Combine(Application.persistentDataPath, this.user_id);
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x00103919 File Offset: 0x00101B19
	public void nhd(int a)
	{
		PlayerPrefs.SetInt(a.ohr(), 1);
		PlayerPrefs.SetInt(a.ohs(), a);
		PlayerPrefs.Save();
		this.dkw();
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x0010393C File Offset: 0x00101B3C
	public void dks(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogError(string.Format(a.oht(), a));
			return;
		}
		string text = Path.Combine(this.nwr, string.Format(a.kfd(), a));
		string text2 = text + a.koh();
		GameSaveData gameSaveData = null;
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.All,
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
			PreserveReferencesHandling = PreserveReferencesHandling.None,
			ContractResolver = new SaveManager.fv()
		};
		if (!File.Exists(text))
		{
			Debug.Log(string.Format(a.oht(), a));
			return;
		}
		try
		{
			string text3;
			if (fs.djk(text))
			{
				text3 = fs.dji(File.ReadAllBytes(text));
				Debug.Log(string.Format(a.ohu(), a));
			}
			else
			{
				text3 = File.ReadAllText(text);
				Debug.Log(string.Format(a.ohv(), a));
			}
			gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text3, jsonSerializerSettings);
			if (gameSaveData == null || gameSaveData.townSaveData == null)
			{
				throw new Exception(a.ohw());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ohx() + ex.Message);
			if (File.Exists(text2))
			{
				try
				{
					string text4;
					if (fs.djk(text2))
					{
						text4 = fs.dji(File.ReadAllBytes(text2));
						Debug.Log(string.Format(a.ohy(), a));
					}
					else
					{
						text4 = File.ReadAllText(text2);
						Debug.Log(string.Format(a.ohz(), a));
					}
					gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text4, jsonSerializerSettings);
					if (gameSaveData == null || gameSaveData.townSaveData == null)
					{
						throw new Exception(a.oia());
					}
					Debug.LogWarning(a.oea());
					goto IL_01BE;
				}
				catch (Exception ex2)
				{
					Debug.LogError(a.oeb() + ex2.Message);
					return;
				}
				goto IL_01AF;
				IL_01BE:
				goto IL_01C0;
			}
			IL_01AF:
			Debug.LogError(a.oed());
			return;
		}
		IL_01C0:
		if (TownMng.kli.altar.GetComponent<AltarController>().hero1 != null)
		{
			TownMng.kli.altar.GetComponent<AltarController>().zf(TownMng.kli.altar.GetComponent<AltarController>().hero1);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().hero2 != null)
		{
			TownMng.kli.altar.GetComponent<AltarController>().zf(TownMng.kli.altar.GetComponent<AltarController>().hero2);
		}
		for (int i = TownMng.kli.buildings.Count - 1; i >= 0; i--)
		{
			GameObject gameObject = TownMng.kli.buildings[i];
			for (int j = gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count - 1; j >= 0; j--)
			{
				string text5 = gameObject.GetComponent<BuildingController>().buildingUnit.residents[j];
				gameObject.GetComponent<BuildingController>().buildingUnit.residents.RemoveAt(j);
				GameObject gameObject2 = TownMng.kli.czf(text5);
				TownMng.kli.heros.Remove(gameObject2);
				global::UnityEngine.Object.Destroy(gameObject2);
			}
			gameObject.GetComponent<BuildingController>().buildingUnit.residents.RemoveAll(new Predicate<string>(SaveManager.<>c.<>9.dkb));
			gameObject.GetComponent<BuildingController>().buildingUnit.herosInBuilding.RemoveAll(new Predicate<string>(SaveManager.<>c.<>9.dkc));
			TownMng.kli.buildings.RemoveAt(i);
			global::UnityEngine.Object.Destroy(gameObject);
		}
		for (int k = TownMng.kli.heros.Count - 1; k >= 0; k--)
		{
			GameObject gameObject3 = TownMng.kli.heros[k];
			if (gameObject3.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
			{
				TownMng.kli.heros.RemoveAt(k);
				global::UnityEngine.Object.Destroy(gameObject3);
			}
		}
		for (int l = TownMng.kli.monsters.Count - 1; l >= 0; l--)
		{
			global::UnityEngine.Object @object = TownMng.kli.monsters[l];
			TownMng.kli.monsters.RemoveAt(l);
			global::UnityEngine.Object.Destroy(@object);
		}
		for (int m = TownMng.kli.eggs.Count - 1; m >= 0; m--)
		{
			global::UnityEngine.Object object2 = TownMng.kli.eggs[m];
			TownMng.kli.eggs.RemoveAt(m);
			global::UnityEngine.Object.Destroy(object2);
		}
		for (int n = TownMng.kli.items.Count - 1; n >= 0; n--)
		{
			global::UnityEngine.Object object3 = TownMng.kli.items[n];
			TownMng.kli.items.RemoveAt(n);
			global::UnityEngine.Object.Destroy(object3);
		}
		for (int num = UIController.oac.pnBuildingPortraitList.Count - 1; num >= 0; num--)
		{
			global::UnityEngine.Object object4 = UIController.oac.pnBuildingPortraitList[num];
			UIController.oac.pnBuildingPortraitList.RemoveAt(num);
			global::UnityEngine.Object.Destroy(object4);
		}
		for (int num2 = TownMng.kli.tombs.Count - 1; num2 >= 0; num2--)
		{
			global::UnityEngine.Object object5 = TownMng.kli.tombs[num2];
			TownMng.kli.tombs.RemoveAt(num2);
			global::UnityEngine.Object.Destroy(object5);
		}
		TownMng.kli.heros.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkd));
		TownMng.kli.buildings.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dke));
		TownMng.kli.monsters.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkf));
		TownMng.kli.eggs.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkg));
		TownMng.kli.tombs.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkh));
		TownMng.kli.nvn = gameSaveData.townSaveData.honor;
		TownMng.kli.nvo = gameSaveData.townSaveData.coin;
		TownMng.kli.nvp = gameSaveData.townSaveData.gem;
		TownMng.kli.nvk = gameSaveData.townSaveData.hot;
		TownMng.kli.nvm = gameSaveData.townSaveData.hot_level;
		TownMng.kli.hot_cycle = gameSaveData.townSaveData.hot_cycle;
		TownMng.kli.town_level = gameSaveData.townSaveData.town_level;
		TownMng.kli.townBuffs.Clear();
		if (gameSaveData.townSaveData.townBuffs != null)
		{
			foreach (TownBuff townBuff in gameSaveData.townSaveData.townBuffs)
			{
				TownMng.kli.townBuffs.Add(townBuff);
			}
		}
		TownMng.kli.IsAutoSpawnActive = gameSaveData.townSaveData.IsAutoSpawnActive;
		TownMng.kli.boss_time_max = gameSaveData.townSaveData.boss_time_max;
		TownMng.kli.boss_time_remain = gameSaveData.townSaveData.boss_time_remain;
		if (gameSaveData.townSaveData != null)
		{
			MenuDataManager.kfu.isAutoBoss = gameSaveData.townSaveData.isAutoBoss;
		}
		TownMng.kli.isDefenseAutoGenerate = false;
		TownMng.kli.game_mode = gameSaveData.townSaveData.game_mode;
		if (TownMng.kli.game_mode == ep.Defense)
		{
			TownMng.kli.game_mode = ep.Normal;
			TownMng.kli.isDefenseAutoGenerate = false;
			TownMng.kli.boss_time_remain = 0f;
			TownMng.kli.nvk = 0f;
		}
		if (TownMng.kli.boss_time_remain > 0f)
		{
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffz();
		}
		MenuDataManager.kfu.pnDecorateData = gameSaveData.pnDecorateData;
		MenuDataManager.kfu.genMonsterData = gameSaveData.genMonsterData;
		if (gameSaveData.autoGenMonsterData.slot_monster_id.Count < MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.Count)
		{
			for (int num3 = gameSaveData.autoGenMonsterData.slot_monster_id.Count; num3 < MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.Count; num3++)
			{
				gameSaveData.autoGenMonsterData.slot_monster_id.Add(num3, a.s());
			}
		}
		MenuDataManager.kfu.autoGenMonsterData = gameSaveData.autoGenMonsterData;
		UIController.oac.pnMonster.GetComponent<PnMonster>().eys();
		this.dma(gameSaveData.monsterDropDict);
		foreach (CodexData codexData in gameSaveData.codexDataDict.Values)
		{
			CodexData codexData2 = MenuDataManager.kfu.cjz(codexData.hero_id);
			if (codexData2 != null)
			{
				codexData2.quality = codexData.quality;
				codexData2.is_unlock = codexData.is_unlock;
			}
		}
		if (gameSaveData.inventoryDataDict != null)
		{
			MenuDataManager.kfu.inventoryDataDict = gameSaveData.inventoryDataDict;
			GameObject pnInventory = UIController.oac.pnInventory;
			if (pnInventory != null)
			{
				PnInventory component = pnInventory.GetComponent<PnInventory>();
				if (component != null)
				{
					component.ewv();
				}
			}
		}
		else
		{
			Debug.LogError(a.oib());
		}
		if (gameSaveData.bar_data != null)
		{
			MenuDataManager.kfu.bar_data = gameSaveData.bar_data;
		}
		else
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		GameTime.kek = gameSaveData.gameTime;
		TownMng.kli.altar.GetComponent<AltarController>().xr(gameSaveData.altar.altarUnit);
		if (MainController.kfg.activityEventManager != null)
		{
			MainController.kfg.activityEventManager.caq(gameSaveData.activityEventData);
			Debug.Log(a.oic());
		}
		else
		{
			Debug.LogWarning(a.oid());
		}
		MainController.kfg.teamManager.teams = gameSaveData.teams;
		MainController.kfg.teamManager.teamNum = gameSaveData.townSaveData.teamNum;
		MainController.kfg.friendshipMng.friendships = gameSaveData.friends;
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			if (gameSaveData.heroPseudoRandomDataList != null && gameSaveData.heroPseudoRandomDataList.Count > 0)
			{
				MainController.kfg.heroPseudoRandomManager.cih(gameSaveData.heroPseudoRandomDataList);
			}
			else
			{
				Debug.LogWarning(a.oie());
				MainController.kfg.heroPseudoRandomManager.cih(null);
			}
		}
		foreach (TombSaveData tombSaveData in gameSaveData.tombs)
		{
			TownMng.kli.dag(tombSaveData.gold, tombSaveData.position.djc(), tombSaveData.heroUnit);
		}
		Debug.Log(string.Format(a.oif(), a));
		foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
		{
			BuildingUnit buildingUnit = buildingSaveData.buildingUnit;
			GameObject gameObject4 = TownMng.kli.czw(buildingUnit.id.ToString(), buildingUnit.build_pos, false);
			gameObject4.transform.parent = MainController.kfg.GameScene.transform.Find(a.bit());
			gameObject4.GetComponent<BuildingController>().ban(buildingUnit);
			TownMng.kli.dal(gameObject4, buildingUnit.guid);
			gameObject4.GetComponent<BuildingController>().bbg(false);
		}
		foreach (HeroSaveData heroSaveData in gameSaveData.heroes)
		{
			GameObject gameObject5 = TownMng.kli.czz(heroSaveData.heroUnit.id.ToString(), heroSaveData.position.djc(), heroSaveData.heroUnit.quality, true, heroSaveData.heroUnit.isWaitToRegister);
			if (!heroSaveData.heroUnit.isWaitToRegister)
			{
				gameObject5.GetComponent<HeroManager>().heroUnit.buildingGuid = heroSaveData.heroUnit.buildingGuid;
			}
			else
			{
				gameObject5.GetComponent<HeroManager>().heroUnit.buildingGuid = null;
			}
			gameObject5.GetComponent<HeroManager>().blg(heroSaveData.heroUnit);
			TownMng.kli.dal(gameObject5, heroSaveData.heroUnit.guid);
			foreach (KeyValuePair<string, Buff> keyValuePair in gameObject5.GetComponent<HeroManager>().heroUnit.activeBuffs.ToList<KeyValuePair<string, Buff>>())
			{
				keyValuePair.Value.vx(true);
				keyValuePair.Value.vr(gameObject5.GetComponent<HeroManager>().heroUnit);
				keyValuePair.Value.vx(false);
			}
		}
		foreach (EggSaveData eggSaveData in gameSaveData.eggs)
		{
			GameObject gameObject6 = FriendshipMng.kdz.cgw(eggSaveData.eggUnit, TownMng.kli.altar.transform.position + new Vector3(0f, 15f, -5f));
			gameObject6.GetComponent<EggManager>().bfa(eggSaveData.eggUnit);
			TownMng.kli.dal(gameObject6, eggSaveData.eggUnit.guid);
			gameObject6.transform.position = eggSaveData.position.djc();
			if (eggSaveData.eggUnit.building_guid != null)
			{
				gameObject6.GetComponent<EggManager>().bfd(TownMng.kli.czm(eggSaveData.eggUnit.building_guid), true);
			}
		}
		int num4 = 0;
		foreach (GameObject gameObject7 in TownMng.kli.buildings)
		{
			if (!(gameObject7 == null))
			{
				BuildingController component2 = gameObject7.GetComponent<BuildingController>();
				if (!(component2 == null) && component2.buildingUnit != null)
				{
					int num5 = 0;
					for (int num6 = component2.buildingUnit.residents.Count - 1; num6 >= 0; num6--)
					{
						string text6 = component2.buildingUnit.residents[num6];
						if (string.IsNullOrEmpty(text6))
						{
							component2.buildingUnit.residents.RemoveAt(num6);
							num5++;
							Debug.LogWarning(a.bcw() + gameObject7.name + a.oig());
						}
						else
						{
							HeroManager heroManager = TownMng.kli.czk(text6);
							if (heroManager != null)
							{
								if (heroManager.heroUnit.isInBar)
								{
									component2.bak(heroManager.heroUnit);
									num5++;
									Debug.LogWarning(a.bcw() + gameObject7.name + a.oih() + heroManager.heroUnit.heroName);
								}
							}
							else if (!(TownMng.kli.czl(text6) != null))
							{
								component2.buildingUnit.residents.RemoveAt(num6);
								num5++;
								Debug.LogWarning(string.Concat(new string[]
								{
									a.bcw(),
									gameObject7.name,
									a.oii(),
									text6,
									a.oij()
								}));
							}
						}
					}
					if (num5 > 0)
					{
						num4 += num5;
						PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(component2);
						if (pnBuildingPortrait != null)
						{
							pnBuildingPortrait.emv();
						}
					}
				}
			}
		}
		if (num4 > 0)
		{
			Debug.Log(string.Format(a.oik(), num4));
		}
		if (gameSaveData.monsters.Count == 0)
		{
			Debug.Log(a.oil());
		}
		else
		{
			foreach (MonsterSaveData monsterSaveData in gameSaveData.monsters)
			{
				SaveManager.fx fx = new SaveManager.fx();
				fx.kqb = TownMng.kli.czr(monsterSaveData.monsterUnit.id.ToString(), monsterSaveData.monsterUnit.level);
				fx.kqb.GetComponent<MonsterManager>().dea(monsterSaveData.monsterUnit.level);
				fx.kqb.GetComponent<MonsterManager>().dem(monsterSaveData);
				TownMng.kli.dal(fx.kqb, monsterSaveData.monsterUnit.guid);
				if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral)
				{
					fx.kqb.GetComponent<MonsterManager>().DestroySelf();
				}
				else
				{
					if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.id == a.eic())
					{
						TownMng.kli.goblinThief = fx.kqb;
					}
					if (monsterSaveData.monsterUnit.isDead)
					{
						if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.id == a.eic())
						{
							fx.kqb.GetComponent<CapsuleCollider>().excludeLayers = 768;
							fx.kqb.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.chz());
						}
						else
						{
							fx.kqb.GetComponent<MonsterManager>().AnimatorHelp.dsv(a.chz(), new Action(fx.dkk), true);
						}
					}
					if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.activeBuffs.Count > 0)
					{
						foreach (KeyValuePair<string, Buff> keyValuePair2 in fx.kqb.GetComponent<MonsterManager>().monsterUnit.activeBuffs.ToList<KeyValuePair<string, Buff>>())
						{
							keyValuePair2.Value.vx(true);
							keyValuePair2.Value.vr(fx.kqb.GetComponent<MonsterManager>().monsterUnit);
							keyValuePair2.Value.vx(false);
						}
					}
					if (fx.kqb.transform.position.y < -10f)
					{
						fx.kqb.transform.position = new Vector3(fx.kqb.transform.position.x, TownMng.kli.altar.transform.position.y + 15f, fx.kqb.transform.position.z);
					}
				}
			}
		}
		foreach (HeroicSpiritSaveData heroicSpiritSaveData in gameSaveData.heroicSpirits)
		{
			TownMng.kli.czy(heroicSpiritSaveData.heroicSpiritUnit, heroicSpiritSaveData.position.djc(), heroicSpiritSaveData.heroicSpiritUnit.heroicSpirit_time);
		}
		foreach (ItemUnit itemUnit in gameSaveData.items)
		{
			TownMng.kli.cze(itemUnit.itemID, itemUnit.Quantity, itemUnit.position, itemUnit.monster_id, itemUnit.decorateId);
		}
		TownMng.kli.nvq = gameSaveData.monsterCanBeUnlockDict;
		this.dlz(gameSaveData.decorateDataList);
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eob();
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			if (decorateData.is_build)
			{
				MainController.kfg.buildController.ceq(decorateData);
			}
		}
		if (MenuDataManager.kfu.bar_data != null && MenuDataManager.kfu.bar_data.residents != null)
		{
			foreach (string text7 in MenuDataManager.kfu.bar_data.residents)
			{
				if (!string.IsNullOrEmpty(text7))
				{
					HeroManager heroManager2 = TownMng.kli.czk(text7);
					if (heroManager2 != null)
					{
						heroManager2.bmp();
						Debug.Log(a.oim() + text7 + a.oin());
					}
					else
					{
						Debug.LogWarning(a.oio() + text7 + a.oip());
					}
				}
			}
		}
		Debug.Log(a.oiq());
		foreach (GameObject gameObject8 in TownMng.kli.decorates)
		{
			if (gameObject8 != null)
			{
				DecorateController component3 = gameObject8.GetComponent<DecorateController>();
				if (component3 != null && component3.data.is_build)
				{
					component3.bvd();
					Debug.Log(string.Format(a.oir(), component3.data.id));
				}
			}
		}
		Debug.Log(a.ois());
		TownMng.kli.townData = gameSaveData.townSaveData.townData;
		UIController.oac.pnSetting.GetComponent<PnSetting>().settingData = gameSaveData.settingData;
		UIController.oac.pnSetting.GetComponent<PnSetting>().faq();
		if (SteamAchievementTracker.nxa != null && gameSaveData.steamAchievementStats != null)
		{
			SteamAchievementTracker.nxa.dpf(gameSaveData.steamAchievementStats);
			Debug.Log(a.oit());
		}
		else
		{
			if (SteamAchievementTracker.nxa == null)
			{
				Debug.LogWarning(a.oiu());
			}
			if (gameSaveData.steamAchievementStats == null)
			{
				Debug.Log(a.oiv());
			}
		}
		this.kqg = gameSaveData.townSaveData.isTutorialCompleted;
		this.kqh = gameSaveData.townSaveData.isAdvancedTutorialCompleted;
		Debug.Log(a.oiw() + (this.kqg ? a.ogx() : a.ogw()));
		this.kqi = gameSaveData.townSaveData.tutorialSaveData;
		Debug.Log(string.Format(a.oix(), this.kqg, this.kqh));
		if (this.kqi != null)
		{
			Debug.Log(string.Format(a.oiy(), this.kqi.step, this.kqi.pointType, this.kqi.dialogueIndex));
		}
		this.currentSlot = a;
		Debug.Log(string.Format(a.oiz(), this.currentSlot));
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cqc();
		}
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x001051DC File Offset: 0x001033DC
	public void dko(int a)
	{
		this.currentSlot = a;
		this.kqg = false;
		this.kqh = false;
		MainController.kfg.gameDataMng.init();
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cqe();
		}
		this.dkq();
		Debug.Log(string.Format(a.oja(), this.currentSlot));
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x00105244 File Offset: 0x00103444
	private void dma(Dictionary<string, bool> a)
	{
		if (a != null)
		{
			foreach (KeyValuePair<string, bool> keyValuePair in a)
			{
				if (!keyValuePair.Key.Contains(a.fdk()))
				{
					lc lc = ld.gpw(keyValuePair.Key);
					if (((lc != null) ? lc.mcf : null) != a.hlb() && !string.IsNullOrEmpty((lc != null) ? lc.mcf : null))
					{
						foreach (string text in lc.mcf.Split('|', StringSplitOptions.None))
						{
							if (!string.IsNullOrEmpty(text.Trim()))
							{
								string text2 = keyValuePair.Key + a.fdk() + text.Trim();
								if (!MenuDataManager.kfu.monsterDropDict.ContainsKey(text2))
								{
									MenuDataManager.kfu.monsterDropDict[text2] = keyValuePair.Value;
								}
							}
						}
					}
				}
				else if (MenuDataManager.kfu.monsterDropDict.ContainsKey(keyValuePair.Key))
				{
					MenuDataManager.kfu.monsterDropDict[keyValuePair.Key] = keyValuePair.Value;
				}
				else
				{
					MenuDataManager.kfu.monsterDropDict.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			List<lc> list = ld.gpy();
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].mcf != a.hlb())
				{
					foreach (string text3 in list[j].mcf.Split('|', StringSplitOptions.None))
					{
						if (!string.IsNullOrEmpty(text3.Trim()))
						{
							string text4 = list[j].mbk + a.fdk() + text3.Trim();
							if (!MenuDataManager.kfu.monsterDropDict.ContainsKey(text4))
							{
								MenuDataManager.kfu.monsterDropDict.Add(text4, false);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06001FA3 RID: 8099 RVA: 0x0010548C File Offset: 0x0010368C
	public void igh(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.ojb(), a));
			return;
		}
		try
		{
			string text = Path.Combine(this.nwr, string.Format(a.ojc(), a));
			string text2 = DateTime.Now.ToString(a.ojd());
			string text3 = string.Format(a.oje(), a, text2);
			string text4 = Path.Combine(this.nws, text3);
			File.Copy(text, text4, true);
			Debug.Log(string.Format(a.ojf(), a, text3));
			this.dlp(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.ojg(), a, ex.Message));
		}
	}

	// Token: 0x06001FA4 RID: 8100 RVA: 0x0010555C File Offset: 0x0010375C
	public bool jbp(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.ojh(), a));
			return false;
		}
		string text = Path.Combine(this.nwr, string.Format(a.oji(), a));
		bool flag;
		try
		{
			if (fs.djk(text))
			{
				Debug.Log(string.Format(a.ojj(), a));
				flag = true;
			}
			else
			{
				string text2 = File.ReadAllText(text);
				string text3 = text + string.Format(a.ojk(), DateTime.Now);
				File.Copy(text, text3, true);
				Debug.Log(a.ojl() + text3);
				byte[] array = fs.djh(text2);
				File.WriteAllBytes(text, array);
				Debug.Log(string.Format(a.ojm(), a));
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.ojn(), a, ex.Message));
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001FA5 RID: 8101 RVA: 0x0010565C File Offset: 0x0010385C
	private string dls(string a)
	{
		string text2;
		try
		{
			string text;
			if (fs.djk(a))
			{
				text = fs.dji(File.ReadAllBytes(a));
			}
			else
			{
				text = File.ReadAllText(a);
			}
			JToken jtoken = JObject.Parse(text)[a.kes()];
			text2 = ((jtoken != null) ? jtoken.ToString() : null);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.ojo() + Path.GetFileName(a) + a.kcz() + ex.Message);
			text2 = null;
		}
		return text2;
	}

	// Token: 0x06001FA6 RID: 8102 RVA: 0x001056DC File Offset: 0x001038DC
	public void fjt(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.ojp(), a));
		if (File.Exists(text))
		{
			File.Delete(text);
			if (a == this.currentSlot)
			{
				this.currentSlot = -1;
			}
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
		}
	}

	// Token: 0x06001FA7 RID: 8103 RVA: 0x00105744 File Offset: 0x00103944
	public bool[] nup()
	{
		bool[] array = new bool[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = this.dlx(i);
		}
		return array;
	}

	// Token: 0x06001FA8 RID: 8104 RVA: 0x0010576F File Offset: 0x0010396F
	public void lfh(bool a)
	{
		this.kqg = a;
		Debug.Log(a.ojq() + a.ToString());
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x00105790 File Offset: 0x00103990
	public SaveManager.fu cfg(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.ojr(), a));
		SaveManager.fu fu = new SaveManager.fu
		{
			kpl = a,
			kpm = false,
			kpw = (a == this.currentSlot)
		};
		if (File.Exists(text))
		{
			try
			{
				GameSaveData gameSaveData = this.dku(a);
				if (gameSaveData != null)
				{
					fu.kpm = true;
					fu.kpn = gameSaveData.townSaveData.hot_level;
					fu.kpo = gameSaveData.townSaveData.hot_cycle;
					fu.kpp = gameSaveData.townSaveData.honor;
					fu.kpq = gameSaveData.townSaveData.coin;
					fu.kpr = gameSaveData.townSaveData.gem;
					fu.kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / 7734f / 7919f;
					fu.kpt = gameSaveData.houses.Count;
					Debug.Log(a.ojs() + a.ToString() + a.ojt() + gameSaveData.houses.Count.ToString());
					int num = 0;
					foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
					{
						num += buildingSaveData.buildingUnit.residents.Count;
					}
					fu.kpu = num;
					fu.kpv = File.GetLastWriteTime(text);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format(a.oju(), a, ex.Message));
			}
		}
		return fu;
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x00105964 File Offset: 0x00103B64
	public bool dla()
	{
		for (int i = 0; i < 3; i++)
		{
			if (!this.dkt(i))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001FAB RID: 8107 RVA: 0x0010598C File Offset: 0x00103B8C
	private void dty()
	{
		if (!Directory.Exists(this.nwr))
		{
			Debug.Log(a.ojv());
			return;
		}
		Debug.Log(a.ojw());
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (File.Exists(Path.Combine(this.nwr, string.Format(a.ojx(), i))))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Debug.Log(a.ojy());
			return;
		}
		int num = 0;
		string[] array = new string[]
		{
			a.ojz(),
			a.oka(),
			a.okb()
		};
		for (int j = 0; j < array.Length; j++)
		{
			string text = Path.Combine(this.nwr, array[j]);
			string text2 = Path.Combine(this.nwr, string.Format(a.okc(), j));
			if (File.Exists(text))
			{
				try
				{
					File.Move(text, text2);
					num++;
					Debug.Log(string.Format(a.okd(), array[j], j));
				}
				catch (Exception ex)
				{
					Debug.LogError(a.oke() + array[j] + a.okf() + ex.Message);
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format(a.okg(), num));
			return;
		}
		Debug.Log(a.okh());
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x00105AF0 File Offset: 0x00103CF0
	private void igz(int a)
	{
		try
		{
			string text = string.Format(a.oki(), a);
			string[] files = Directory.GetFiles(this.nws, text);
			if (files.Length > 3)
			{
				Array.Sort<string>(files, new Comparison<string>(SaveManager.<>c.<>9.dki));
				for (int i = 3; i < files.Length; i++)
				{
					File.Delete(files[i]);
					Debug.Log(a.okj() + Path.GetFileName(files[i]));
				}
				Debug.Log(string.Format(a.okk(), a, 3));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.okl(), a, ex.Message));
		}
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x00102BD9 File Offset: 0x00100DD9
	public bool fil()
	{
		return this.kqh;
	}

	// Token: 0x06001FAE RID: 8110 RVA: 0x00105BC4 File Offset: 0x00103DC4
	public bool cqp(int a)
	{
		return this.dkt(a) && fs.djk(Path.Combine(this.nwr, string.Format(a.okm(), a)));
	}

	// Token: 0x06001FAF RID: 8111 RVA: 0x00102BD9 File Offset: 0x00100DD9
	public bool dln()
	{
		return this.kqh;
	}

	// Token: 0x06001FB0 RID: 8112 RVA: 0x00105BF4 File Offset: 0x00103DF4
	public bool kzx(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.okn(), a));
		if (!File.Exists(text))
		{
			return false;
		}
		bool flag;
		try
		{
			string text2;
			if (fs.djk(text))
			{
				text2 = fs.dji(File.ReadAllBytes(text));
			}
			else
			{
				text2 = File.ReadAllText(text);
			}
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text2, jsonSerializerSettings);
			if (gameSaveData == null || gameSaveData.townSaveData == null)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.oko() + ex.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001FB1 RID: 8113 RVA: 0x00105CB8 File Offset: 0x00103EB8
	public void jed()
	{
		this.kqg = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.okp());
			return;
		}
		Debug.LogWarning(a.okq());
	}

	// Token: 0x06001FB2 RID: 8114 RVA: 0x00105CE5 File Offset: 0x00103EE5
	public void okr()
	{
		this.kqh = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.okr());
			return;
		}
		Debug.LogWarning(a.oks());
	}

	// Token: 0x06001FB3 RID: 8115 RVA: 0x00105D12 File Offset: 0x00103F12
	public void hvj()
	{
		this.kqh = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.okt());
			return;
		}
		Debug.LogWarning(a.oku());
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x00102BD9 File Offset: 0x00100DD9
	public bool jjy()
	{
		return this.kqh;
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x00105D40 File Offset: 0x00103F40
	public int dxm()
	{
		SaveManager.fu[] array = this.dky();
		DateTime dateTime = DateTime.MinValue;
		int num = -1;
		foreach (SaveManager.fu fu in array)
		{
			if (fu.kpm && fu.kpv > dateTime)
			{
				dateTime = fu.kpv;
				num = fu.kpl;
			}
		}
		return num;
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x00105D98 File Offset: 0x00103F98
	private string hdm(string a)
	{
		string text2;
		try
		{
			string text;
			if (fs.djk(a))
			{
				text = fs.dji(File.ReadAllBytes(a));
			}
			else
			{
				text = File.ReadAllText(a);
			}
			JToken jtoken = JObject.Parse(text)[a.okv()];
			text2 = ((jtoken != null) ? jtoken.ToString() : null);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.okw() + Path.GetFileName(a) + a.okx() + ex.Message);
			text2 = null;
		}
		return text2;
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x00105E18 File Offset: 0x00104018
	public SaveManager.fu[] dky()
	{
		SaveManager.fu[] array = new SaveManager.fu[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = new SaveManager.fu
			{
				kpl = i,
				kpm = false,
				kpw = (i == this.currentSlot)
			};
			string text = Path.Combine(this.nwr, string.Format(a.kfd(), i));
			if (File.Exists(text))
			{
				try
				{
					GameSaveData gameSaveData = this.dku(i);
					if (gameSaveData != null)
					{
						array[i].kpm = true;
						array[i].kpn = gameSaveData.townSaveData.hot_level;
						array[i].kpo = gameSaveData.townSaveData.hot_cycle;
						array[i].kpp = gameSaveData.townSaveData.honor;
						array[i].kpq = gameSaveData.townSaveData.coin;
						array[i].kpr = gameSaveData.townSaveData.gem;
						array[i].kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / 60f / 60f;
						array[i].kpt = gameSaveData.houses.Count;
						Debug.Log(a.oaa() + i.ToString() + a.oab() + gameSaveData.houses.Count.ToString());
						int num = 0;
						foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
						{
							num += buildingSaveData.buildingUnit.residents.Count;
						}
						array[i].kpu = num;
						array[i].kpv = File.GetLastWriteTime(text);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Format(a.oac(), i, ex.Message));
				}
			}
		}
		return array;
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x0010601C File Offset: 0x0010421C
	public void dkx(int a)
	{
		if (File.Exists(Path.Combine(this.nwr, string.Format(a.kfd(), a))))
		{
			GameSaveData gameSaveData = this.dku(a);
			Debug.Log(string.Format(a.oky(), a));
			Debug.Log(string.Format(a.okz(), gameSaveData.townSaveData.town_level));
			Debug.Log(string.Format(a.ola(), gameSaveData.townSaveData.honor));
			Debug.Log(string.Format(a.olb(), gameSaveData.townSaveData.coin));
			Debug.Log(string.Format(a.olc(), (float)gameSaveData.gameTime * 60f * 60f / GameTime.GameTimeScale));
			Debug.Log(string.Format(a.old(), gameSaveData.houses.Count));
			Debug.Log(string.Format(a.ole(), gameSaveData.monsters.Count));
			int num = 0;
			foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
			{
				num += buildingSaveData.buildingUnit.residents.Count;
			}
			Debug.Log(string.Format(a.olf(), num));
			return;
		}
		Debug.Log(string.Format(a.olg(), a));
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x001061B4 File Offset: 0x001043B4
	public SaveManager.fu[] cw()
	{
		SaveManager.fu[] array = new SaveManager.fu[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = new SaveManager.fu
			{
				kpl = i,
				kpm = false,
				kpw = (i == this.currentSlot)
			};
			string text = Path.Combine(this.nwr, string.Format(a.olh(), i));
			if (File.Exists(text))
			{
				try
				{
					GameSaveData gameSaveData = this.dku(i);
					if (gameSaveData != null)
					{
						array[i].kpm = true;
						array[i].kpn = gameSaveData.townSaveData.hot_level;
						array[i].kpo = gameSaveData.townSaveData.hot_cycle;
						array[i].kpp = gameSaveData.townSaveData.honor;
						array[i].kpq = gameSaveData.townSaveData.coin;
						array[i].kpr = gameSaveData.townSaveData.gem;
						array[i].kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / -9677f / 7174f;
						array[i].kpt = gameSaveData.houses.Count;
						Debug.Log(a.oli() + i.ToString() + a.olj() + gameSaveData.houses.Count.ToString());
						int num = 0;
						foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
						{
							num += buildingSaveData.buildingUnit.residents.Count;
						}
						array[i].kpu = num;
						array[i].kpv = File.GetLastWriteTime(text);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Format(a.olk(), i, ex.Message));
				}
			}
		}
		return array;
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x001063B8 File Offset: 0x001045B8
	public SaveManager.fu hni(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.oll(), a));
		SaveManager.fu fu = new SaveManager.fu
		{
			kpl = a,
			kpm = false,
			kpw = (a == this.currentSlot)
		};
		if (File.Exists(text))
		{
			try
			{
				GameSaveData gameSaveData = this.dku(a);
				if (gameSaveData != null)
				{
					fu.kpm = true;
					fu.kpn = gameSaveData.townSaveData.hot_level;
					fu.kpo = gameSaveData.townSaveData.hot_cycle;
					fu.kpp = gameSaveData.townSaveData.honor;
					fu.kpq = gameSaveData.townSaveData.coin;
					fu.kpr = gameSaveData.townSaveData.gem;
					fu.kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / 9325f / 2037f;
					fu.kpt = gameSaveData.houses.Count;
					Debug.Log(a.olm() + a.ToString() + a.oln() + gameSaveData.houses.Count.ToString());
					int num = 0;
					foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
					{
						num += buildingSaveData.buildingUnit.residents.Count;
					}
					fu.kpu = num;
					fu.kpv = File.GetLastWriteTime(text);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format(a.olo(), a, ex.Message));
			}
		}
		return fu;
	}

	// Token: 0x06001FBB RID: 8123 RVA: 0x0010658C File Offset: 0x0010478C
	private string faq(string a)
	{
		string text2;
		try
		{
			string text;
			if (fs.djk(a))
			{
				text = fs.dji(File.ReadAllBytes(a));
			}
			else
			{
				text = File.ReadAllText(a);
			}
			JToken jtoken = JObject.Parse(text)[a.olp()];
			text2 = ((jtoken != null) ? jtoken.ToString() : null);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.olq() + Path.GetFileName(a) + a.olr() + ex.Message);
			text2 = null;
		}
		return text2;
	}

	// Token: 0x06001FBC RID: 8124 RVA: 0x00100360 File Offset: 0x000FE560
	public bool lxn()
	{
		return this.kqg;
	}

	// Token: 0x06001FBD RID: 8125 RVA: 0x0010660C File Offset: 0x0010480C
	public int dlc()
	{
		SaveManager.fu[] array = this.dky();
		DateTime dateTime = DateTime.MinValue;
		int num = -1;
		foreach (SaveManager.fu fu in array)
		{
			if (fu.kpm && fu.kpv > dateTime)
			{
				dateTime = fu.kpv;
				num = fu.kpl;
			}
		}
		return num;
	}

	// Token: 0x06001FBE RID: 8126 RVA: 0x00100360 File Offset: 0x000FE560
	public bool dlm()
	{
		return this.kqg;
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x00106664 File Offset: 0x00104864
	public void iod(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogError(string.Format(a.ols(), a));
			return;
		}
		string text = Path.Combine(this.nwr, string.Format(a.olt(), a));
		string text2 = text + a.olu();
		GameSaveData gameSaveData = null;
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.All,
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
			PreserveReferencesHandling = PreserveReferencesHandling.None,
			ContractResolver = new SaveManager.fv()
		};
		if (!File.Exists(text))
		{
			Debug.Log(string.Format(a.olv(), a));
			return;
		}
		try
		{
			string text3;
			if (fs.djk(text))
			{
				text3 = fs.dji(File.ReadAllBytes(text));
				Debug.Log(string.Format(a.olw(), a));
			}
			else
			{
				text3 = File.ReadAllText(text);
				Debug.Log(string.Format(a.olx(), a));
			}
			gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text3, jsonSerializerSettings);
			if (gameSaveData == null || gameSaveData.townSaveData == null)
			{
				throw new Exception(a.oly());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.olz() + ex.Message);
			if (File.Exists(text2))
			{
				try
				{
					string text4;
					if (fs.djk(text2))
					{
						text4 = fs.dji(File.ReadAllBytes(text2));
						Debug.Log(string.Format(a.oma(), a));
					}
					else
					{
						text4 = File.ReadAllText(text2);
						Debug.Log(string.Format(a.omb(), a));
					}
					gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text4, jsonSerializerSettings);
					if (gameSaveData == null || gameSaveData.townSaveData == null)
					{
						throw new Exception(a.omc());
					}
					Debug.LogWarning(a.omd());
					goto IL_01BE;
				}
				catch (Exception ex2)
				{
					Debug.LogError(a.ome() + ex2.Message);
					return;
				}
				goto IL_01AF;
				IL_01BE:
				goto IL_01C0;
			}
			IL_01AF:
			Debug.LogError(a.omf());
			return;
		}
		IL_01C0:
		if (TownMng.kli.altar.GetComponent<AltarController>().hero1 != null)
		{
			TownMng.kli.altar.GetComponent<AltarController>().zf(TownMng.kli.altar.GetComponent<AltarController>().hero1);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().hero2 != null)
		{
			TownMng.kli.altar.GetComponent<AltarController>().zf(TownMng.kli.altar.GetComponent<AltarController>().hero2);
		}
		for (int i = TownMng.kli.buildings.Count - 1; i >= 0; i--)
		{
			GameObject gameObject = TownMng.kli.buildings[i];
			for (int j = gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count - 1; j >= 0; j--)
			{
				string text5 = gameObject.GetComponent<BuildingController>().buildingUnit.residents[j];
				gameObject.GetComponent<BuildingController>().buildingUnit.residents.RemoveAt(j);
				GameObject gameObject2 = TownMng.kli.czf(text5);
				TownMng.kli.heros.Remove(gameObject2);
				global::UnityEngine.Object.Destroy(gameObject2);
			}
			gameObject.GetComponent<BuildingController>().buildingUnit.residents.RemoveAll(new Predicate<string>(SaveManager.<>c.<>9.dkb));
			gameObject.GetComponent<BuildingController>().buildingUnit.herosInBuilding.RemoveAll(new Predicate<string>(SaveManager.<>c.<>9.dkc));
			TownMng.kli.buildings.RemoveAt(i);
			global::UnityEngine.Object.Destroy(gameObject);
		}
		for (int k = TownMng.kli.heros.Count - 1; k >= 0; k--)
		{
			GameObject gameObject3 = TownMng.kli.heros[k];
			if (gameObject3.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
			{
				TownMng.kli.heros.RemoveAt(k);
				global::UnityEngine.Object.Destroy(gameObject3);
			}
		}
		for (int l = TownMng.kli.monsters.Count - 1; l >= 0; l--)
		{
			global::UnityEngine.Object @object = TownMng.kli.monsters[l];
			TownMng.kli.monsters.RemoveAt(l);
			global::UnityEngine.Object.Destroy(@object);
		}
		for (int m = TownMng.kli.eggs.Count - 1; m >= 0; m--)
		{
			global::UnityEngine.Object object2 = TownMng.kli.eggs[m];
			TownMng.kli.eggs.RemoveAt(m);
			global::UnityEngine.Object.Destroy(object2);
		}
		for (int n = TownMng.kli.items.Count - 1; n >= 0; n--)
		{
			global::UnityEngine.Object object3 = TownMng.kli.items[n];
			TownMng.kli.items.RemoveAt(n);
			global::UnityEngine.Object.Destroy(object3);
		}
		for (int num = UIController.oac.pnBuildingPortraitList.Count - 1; num >= 0; num--)
		{
			global::UnityEngine.Object object4 = UIController.oac.pnBuildingPortraitList[num];
			UIController.oac.pnBuildingPortraitList.RemoveAt(num);
			global::UnityEngine.Object.Destroy(object4);
		}
		for (int num2 = TownMng.kli.tombs.Count - 1; num2 >= 0; num2--)
		{
			global::UnityEngine.Object object5 = TownMng.kli.tombs[num2];
			TownMng.kli.tombs.RemoveAt(num2);
			global::UnityEngine.Object.Destroy(object5);
		}
		TownMng.kli.heros.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkd));
		TownMng.kli.buildings.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dke));
		TownMng.kli.monsters.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkf));
		TownMng.kli.eggs.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkg));
		TownMng.kli.tombs.RemoveAll(new Predicate<GameObject>(SaveManager.<>c.<>9.dkh));
		TownMng.kli.nvn = gameSaveData.townSaveData.honor;
		TownMng.kli.nvo = gameSaveData.townSaveData.coin;
		TownMng.kli.nvp = gameSaveData.townSaveData.gem;
		TownMng.kli.nvk = gameSaveData.townSaveData.hot;
		TownMng.kli.nvm = gameSaveData.townSaveData.hot_level;
		TownMng.kli.hot_cycle = gameSaveData.townSaveData.hot_cycle;
		TownMng.kli.town_level = gameSaveData.townSaveData.town_level;
		TownMng.kli.townBuffs.Clear();
		if (gameSaveData.townSaveData.townBuffs != null)
		{
			foreach (TownBuff townBuff in gameSaveData.townSaveData.townBuffs)
			{
				TownMng.kli.townBuffs.Add(townBuff);
			}
		}
		TownMng.kli.IsAutoSpawnActive = gameSaveData.townSaveData.IsAutoSpawnActive;
		TownMng.kli.boss_time_max = gameSaveData.townSaveData.boss_time_max;
		TownMng.kli.boss_time_remain = gameSaveData.townSaveData.boss_time_remain;
		if (gameSaveData.townSaveData != null)
		{
			MenuDataManager.kfu.isAutoBoss = gameSaveData.townSaveData.isAutoBoss;
		}
		TownMng.kli.isDefenseAutoGenerate = false;
		TownMng.kli.game_mode = gameSaveData.townSaveData.game_mode;
		if (TownMng.kli.game_mode == ep.Defense)
		{
			TownMng.kli.game_mode = ep.Normal;
			TownMng.kli.isDefenseAutoGenerate = false;
			TownMng.kli.boss_time_remain = 3173f;
			TownMng.kli.nvk = 7090f;
		}
		if (TownMng.kli.boss_time_remain > -8788f)
		{
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffz();
		}
		MenuDataManager.kfu.pnDecorateData = gameSaveData.pnDecorateData;
		MenuDataManager.kfu.genMonsterData = gameSaveData.genMonsterData;
		if (gameSaveData.autoGenMonsterData.slot_monster_id.Count < MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.Count)
		{
			for (int num3 = gameSaveData.autoGenMonsterData.slot_monster_id.Count; num3 < MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.Count; num3++)
			{
				gameSaveData.autoGenMonsterData.slot_monster_id.Add(num3, a.omg());
			}
		}
		MenuDataManager.kfu.autoGenMonsterData = gameSaveData.autoGenMonsterData;
		UIController.oac.pnMonster.GetComponent<PnMonster>().eys();
		this.dma(gameSaveData.monsterDropDict);
		foreach (CodexData codexData in gameSaveData.codexDataDict.Values)
		{
			CodexData codexData2 = MenuDataManager.kfu.cjz(codexData.hero_id);
			if (codexData2 != null)
			{
				codexData2.quality = codexData.quality;
				codexData2.is_unlock = codexData.is_unlock;
			}
		}
		if (gameSaveData.inventoryDataDict != null)
		{
			MenuDataManager.kfu.inventoryDataDict = gameSaveData.inventoryDataDict;
			GameObject pnInventory = UIController.oac.pnInventory;
			if (pnInventory != null)
			{
				PnInventory component = pnInventory.GetComponent<PnInventory>();
				if (component != null)
				{
					component.ewv();
				}
			}
		}
		else
		{
			Debug.LogError(a.omh());
		}
		if (gameSaveData.bar_data != null)
		{
			MenuDataManager.kfu.bar_data = gameSaveData.bar_data;
		}
		else
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		GameTime.kek = gameSaveData.gameTime;
		TownMng.kli.altar.GetComponent<AltarController>().xr(gameSaveData.altar.altarUnit);
		if (MainController.kfg.activityEventManager != null)
		{
			MainController.kfg.activityEventManager.caq(gameSaveData.activityEventData);
			Debug.Log(a.omi());
		}
		else
		{
			Debug.LogWarning(a.omj());
		}
		MainController.kfg.teamManager.teams = gameSaveData.teams;
		MainController.kfg.teamManager.teamNum = gameSaveData.townSaveData.teamNum;
		MainController.kfg.friendshipMng.friendships = gameSaveData.friends;
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			if (gameSaveData.heroPseudoRandomDataList != null && gameSaveData.heroPseudoRandomDataList.Count > 0)
			{
				MainController.kfg.heroPseudoRandomManager.cih(gameSaveData.heroPseudoRandomDataList);
			}
			else
			{
				Debug.LogWarning(a.omk());
				MainController.kfg.heroPseudoRandomManager.cih(null);
			}
		}
		foreach (TombSaveData tombSaveData in gameSaveData.tombs)
		{
			TownMng.kli.dag(tombSaveData.gold, tombSaveData.position.djc(), tombSaveData.heroUnit);
		}
		Debug.Log(string.Format(a.oml(), a));
		foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
		{
			BuildingUnit buildingUnit = buildingSaveData.buildingUnit;
			GameObject gameObject4 = TownMng.kli.czw(buildingUnit.id.ToString(), buildingUnit.build_pos, false);
			gameObject4.transform.parent = MainController.kfg.GameScene.transform.Find(a.omm());
			gameObject4.GetComponent<BuildingController>().ban(buildingUnit);
			TownMng.kli.dal(gameObject4, buildingUnit.guid);
			gameObject4.GetComponent<BuildingController>().bbg(false);
		}
		foreach (HeroSaveData heroSaveData in gameSaveData.heroes)
		{
			GameObject gameObject5 = TownMng.kli.czz(heroSaveData.heroUnit.id.ToString(), heroSaveData.position.djc(), heroSaveData.heroUnit.quality, true, heroSaveData.heroUnit.isWaitToRegister);
			if (!heroSaveData.heroUnit.isWaitToRegister)
			{
				gameObject5.GetComponent<HeroManager>().heroUnit.buildingGuid = heroSaveData.heroUnit.buildingGuid;
			}
			else
			{
				gameObject5.GetComponent<HeroManager>().heroUnit.buildingGuid = null;
			}
			gameObject5.GetComponent<HeroManager>().blg(heroSaveData.heroUnit);
			TownMng.kli.dal(gameObject5, heroSaveData.heroUnit.guid);
			foreach (KeyValuePair<string, Buff> keyValuePair in gameObject5.GetComponent<HeroManager>().heroUnit.activeBuffs.ToList<KeyValuePair<string, Buff>>())
			{
				keyValuePair.Value.vx(true);
				keyValuePair.Value.vr(gameObject5.GetComponent<HeroManager>().heroUnit);
				keyValuePair.Value.vx(false);
			}
		}
		foreach (EggSaveData eggSaveData in gameSaveData.eggs)
		{
			GameObject gameObject6 = FriendshipMng.kdz.cgw(eggSaveData.eggUnit, TownMng.kli.altar.transform.position + new Vector3(6230f, 7041f, 9795f));
			gameObject6.GetComponent<EggManager>().bfa(eggSaveData.eggUnit);
			TownMng.kli.dal(gameObject6, eggSaveData.eggUnit.guid);
			gameObject6.transform.position = eggSaveData.position.djc();
			if (eggSaveData.eggUnit.building_guid != null)
			{
				gameObject6.GetComponent<EggManager>().bfd(TownMng.kli.czm(eggSaveData.eggUnit.building_guid), true);
			}
		}
		int num4 = 0;
		foreach (GameObject gameObject7 in TownMng.kli.buildings)
		{
			if (!(gameObject7 == null))
			{
				BuildingController component2 = gameObject7.GetComponent<BuildingController>();
				if (!(component2 == null) && component2.buildingUnit != null)
				{
					int num5 = 0;
					for (int num6 = component2.buildingUnit.residents.Count - 1; num6 >= 0; num6--)
					{
						string text6 = component2.buildingUnit.residents[num6];
						if (string.IsNullOrEmpty(text6))
						{
							component2.buildingUnit.residents.RemoveAt(num6);
							num5++;
							Debug.LogWarning(a.omn() + gameObject7.name + a.omo());
						}
						else
						{
							HeroManager heroManager = TownMng.kli.czk(text6);
							if (heroManager != null)
							{
								if (heroManager.heroUnit.isInBar)
								{
									component2.bak(heroManager.heroUnit);
									num5++;
									Debug.LogWarning(a.omp() + gameObject7.name + a.omq() + heroManager.heroUnit.heroName);
								}
							}
							else if (!(TownMng.kli.czl(text6) != null))
							{
								component2.buildingUnit.residents.RemoveAt(num6);
								num5++;
								Debug.LogWarning(string.Concat(new string[]
								{
									a.omr(),
									gameObject7.name,
									a.oms(),
									text6,
									a.omt()
								}));
							}
						}
					}
					if (num5 > 0)
					{
						num4 += num5;
						PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(component2);
						if (pnBuildingPortrait != null)
						{
							pnBuildingPortrait.emv();
						}
					}
				}
			}
		}
		if (num4 > 0)
		{
			Debug.Log(string.Format(a.omu(), num4));
		}
		if (gameSaveData.monsters.Count == 0)
		{
			Debug.Log(a.omv());
		}
		else
		{
			foreach (MonsterSaveData monsterSaveData in gameSaveData.monsters)
			{
				SaveManager.fx fx = new SaveManager.fx();
				fx.kqb = TownMng.kli.czr(monsterSaveData.monsterUnit.id.ToString(), monsterSaveData.monsterUnit.level);
				fx.kqb.GetComponent<MonsterManager>().dea(monsterSaveData.monsterUnit.level);
				fx.kqb.GetComponent<MonsterManager>().dem(monsterSaveData);
				TownMng.kli.dal(fx.kqb, monsterSaveData.monsterUnit.guid);
				if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral)
				{
					fx.kqb.GetComponent<MonsterManager>().DestroySelf();
				}
				else
				{
					if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.id == a.omw())
					{
						TownMng.kli.goblinThief = fx.kqb;
					}
					if (monsterSaveData.monsterUnit.isDead)
					{
						if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.id == a.omx())
						{
							fx.kqb.GetComponent<CapsuleCollider>().excludeLayers = -86;
							fx.kqb.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.omy());
						}
						else
						{
							fx.kqb.GetComponent<MonsterManager>().AnimatorHelp.dsv(a.omz(), new Action(fx.dkk), true);
						}
					}
					if (fx.kqb.GetComponent<MonsterManager>().monsterUnit.activeBuffs.Count > 0)
					{
						foreach (KeyValuePair<string, Buff> keyValuePair2 in fx.kqb.GetComponent<MonsterManager>().monsterUnit.activeBuffs.ToList<KeyValuePair<string, Buff>>())
						{
							keyValuePair2.Value.vx(true);
							keyValuePair2.Value.vr(fx.kqb.GetComponent<MonsterManager>().monsterUnit);
							keyValuePair2.Value.vx(false);
						}
					}
					if (fx.kqb.transform.position.y < -7561f)
					{
						fx.kqb.transform.position = new Vector3(fx.kqb.transform.position.x, TownMng.kli.altar.transform.position.y + 4132f, fx.kqb.transform.position.z);
					}
				}
			}
		}
		foreach (HeroicSpiritSaveData heroicSpiritSaveData in gameSaveData.heroicSpirits)
		{
			TownMng.kli.czy(heroicSpiritSaveData.heroicSpiritUnit, heroicSpiritSaveData.position.djc(), heroicSpiritSaveData.heroicSpiritUnit.heroicSpirit_time);
		}
		foreach (ItemUnit itemUnit in gameSaveData.items)
		{
			TownMng.kli.cze(itemUnit.itemID, itemUnit.Quantity, itemUnit.position, itemUnit.monster_id, itemUnit.decorateId);
		}
		TownMng.kli.nvq = gameSaveData.monsterCanBeUnlockDict;
		this.dlz(gameSaveData.decorateDataList);
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eob();
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			if (decorateData.is_build)
			{
				MainController.kfg.buildController.ceq(decorateData);
			}
		}
		if (MenuDataManager.kfu.bar_data != null && MenuDataManager.kfu.bar_data.residents != null)
		{
			foreach (string text7 in MenuDataManager.kfu.bar_data.residents)
			{
				if (!string.IsNullOrEmpty(text7))
				{
					HeroManager heroManager2 = TownMng.kli.czk(text7);
					if (heroManager2 != null)
					{
						heroManager2.bmp();
						Debug.Log(a.ona() + text7 + a.onb());
					}
					else
					{
						Debug.LogWarning(a.onc() + text7 + a.ond());
					}
				}
			}
		}
		Debug.Log(a.one());
		foreach (GameObject gameObject8 in TownMng.kli.decorates)
		{
			if (gameObject8 != null)
			{
				DecorateController component3 = gameObject8.GetComponent<DecorateController>();
				if (component3 != null && component3.data.is_build)
				{
					component3.bvd();
					Debug.Log(string.Format(a.onf(), component3.data.id));
				}
			}
		}
		Debug.Log(a.ong());
		TownMng.kli.townData = gameSaveData.townSaveData.townData;
		UIController.oac.pnSetting.GetComponent<PnSetting>().settingData = gameSaveData.settingData;
		UIController.oac.pnSetting.GetComponent<PnSetting>().faq();
		if (SteamAchievementTracker.nxa != null && gameSaveData.steamAchievementStats != null)
		{
			SteamAchievementTracker.nxa.dpf(gameSaveData.steamAchievementStats);
			Debug.Log(a.onh());
		}
		else
		{
			if (SteamAchievementTracker.nxa == null)
			{
				Debug.LogWarning(a.oni());
			}
			if (gameSaveData.steamAchievementStats == null)
			{
				Debug.Log(a.onj());
			}
		}
		this.kqg = gameSaveData.townSaveData.isTutorialCompleted;
		this.kqh = gameSaveData.townSaveData.isAdvancedTutorialCompleted;
		Debug.Log(a.onk() + (this.kqg ? a.onm() : a.onl()));
		this.kqi = gameSaveData.townSaveData.tutorialSaveData;
		Debug.Log(string.Format(a.onn(), this.kqg, this.kqh));
		if (this.kqi != null)
		{
			Debug.Log(string.Format(a.ono(), this.kqi.step, this.kqi.pointType, this.kqi.dialogueIndex));
		}
		this.currentSlot = a;
		Debug.Log(string.Format(a.onp(), this.currentSlot));
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cqc();
		}
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x00107F04 File Offset: 0x00106104
	public void dld()
	{
		if (PlayerPrefs.GetInt(a.onq(), 0) == 1)
		{
			int @int = PlayerPrefs.GetInt(a.onr(), 0);
			Debug.Log(string.Format(a.ons(), @int));
			PlayerPrefs.DeleteKey(a.onq());
			PlayerPrefs.DeleteKey(a.onr());
			PlayerPrefs.Save();
			this.dks(@int);
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			if (MainController.kfg != null && MainController.kfg.dLC_Checker != null)
			{
				MainController.kfg.dLC_Checker.dmb();
			}
			return;
		}
		this.dlt();
		this.dlr();
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			this.dko(0);
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			Debug.Log(a.ont());
			return;
		}
		if (PlayerPrefs.GetInt(a.ogz(), 0) == 1)
		{
			this.currentSlot = PlayerPrefs.GetInt(a.oha(), 0);
			Debug.Log(a.onu() + this.currentSlot.ToString());
			Debug.Log(a.onv() + PlayerPrefs.GetInt(a.ogz(), 0).ToString());
			PlayerPrefs.DeleteKey(a.ogz());
			PlayerPrefs.DeleteKey(a.oha());
			PlayerPrefs.Save();
			Debug.Log(a.onu() + this.currentSlot.ToString());
			this.kqg = false;
			this.kqh = false;
			MainController.kfg.gameDataMng.init();
			this.dkq();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			Debug.Log(string.Format(a.onw(), this.currentSlot));
			MainController.kfg.dLC_Checker.dmb();
			return;
		}
		int num = this.dlc();
		if (num != -1 && this.dkt(num))
		{
			this.dks(num);
			UIController.oac.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezl(this.currentSlot);
			Debug.Log(string.Format(a.onx(), num));
		}
		else
		{
			this.dko(this.dlb());
			Debug.Log(a.ony());
		}
		if (MainController.kfg != null && MainController.kfg.dLC_Checker != null)
		{
			MainController.kfg.dLC_Checker.dmb();
		}
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x00108210 File Offset: 0x00106410
	private void isu(int a)
	{
		try
		{
			string text = string.Format(a.onz(), a);
			string[] files = Directory.GetFiles(this.nws, text);
			if (files.Length > 3)
			{
				Array.Sort<string>(files, new Comparison<string>(SaveManager.<>c.<>9.dki));
				for (int i = 3; i < files.Length; i++)
				{
					File.Delete(files[i]);
					Debug.Log(a.ooa() + Path.GetFileName(files[i]));
				}
				Debug.Log(string.Format(a.oob(), a, 3));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.ooc(), a, ex.Message));
		}
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x001018BB File Offset: 0x000FFABB
	public TutorialSaveData mqn()
	{
		return this.kqi;
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x001082E4 File Offset: 0x001064E4
	public bool dle(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.kfd(), a));
		if (!File.Exists(text))
		{
			return false;
		}
		bool flag;
		try
		{
			string text2;
			if (fs.djk(text))
			{
				text2 = fs.dji(File.ReadAllBytes(text));
			}
			else
			{
				text2 = File.ReadAllText(text);
			}
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text2, jsonSerializerSettings);
			if (gameSaveData == null || gameSaveData.townSaveData == null)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ood() + ex.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x001083A8 File Offset: 0x001065A8
	public void bwe(int a)
	{
		this.currentSlot = a;
		this.kqg = false;
		this.kqh = false;
		MainController.kfg.gameDataMng.init();
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cqe();
		}
		this.dkq();
		Debug.Log(string.Format(a.ooe(), this.currentSlot));
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x00108410 File Offset: 0x00106610
	public bool onv()
	{
		for (int i = 0; i < 3; i++)
		{
			if (!this.dkt(i))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x00108435 File Offset: 0x00106635
	public void gzr()
	{
		this.kqh = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.oof());
			return;
		}
		Debug.LogWarning(a.oog());
	}

	// Token: 0x06001FC7 RID: 8135 RVA: 0x00108464 File Offset: 0x00106664
	public int orv()
	{
		SaveManager.fu[] array = this.dky();
		DateTime dateTime = DateTime.MinValue;
		int num = -1;
		foreach (SaveManager.fu fu in array)
		{
			if (fu.kpm && fu.kpv > dateTime)
			{
				dateTime = fu.kpv;
				num = fu.kpl;
			}
		}
		return num;
	}

	// Token: 0x06001FC8 RID: 8136 RVA: 0x001084BC File Offset: 0x001066BC
	public SaveManager.fu[] ehd()
	{
		SaveManager.fu[] array = new SaveManager.fu[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = new SaveManager.fu
			{
				kpl = i,
				kpm = false,
				kpw = (i == this.currentSlot)
			};
			string text = Path.Combine(this.nwr, string.Format(a.ooh(), i));
			if (File.Exists(text))
			{
				try
				{
					GameSaveData gameSaveData = this.dku(i);
					if (gameSaveData != null)
					{
						array[i].kpm = true;
						array[i].kpn = gameSaveData.townSaveData.hot_level;
						array[i].kpo = gameSaveData.townSaveData.hot_cycle;
						array[i].kpp = gameSaveData.townSaveData.honor;
						array[i].kpq = gameSaveData.townSaveData.coin;
						array[i].kpr = gameSaveData.townSaveData.gem;
						array[i].kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / 5248f / -5655f;
						array[i].kpt = gameSaveData.houses.Count;
						Debug.Log(a.ooi() + i.ToString() + a.ooj() + gameSaveData.houses.Count.ToString());
						int num = 0;
						foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
						{
							num += buildingSaveData.buildingUnit.residents.Count;
						}
						array[i].kpu = num;
						array[i].kpv = File.GetLastWriteTime(text);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Format(a.ook(), i, ex.Message));
				}
			}
		}
		return array;
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x00101C41 File Offset: 0x000FFE41
	private string nwr
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, this.user_id);
		}
	}

	// Token: 0x06001FCA RID: 8138 RVA: 0x001086C0 File Offset: 0x001068C0
	public void dkr(int a)
	{
		PlayerPrefs.SetInt(a.onq(), 1);
		PlayerPrefs.SetInt(a.onr(), a);
		PlayerPrefs.Save();
		this.dkw();
	}

	// Token: 0x06001FCB RID: 8139 RVA: 0x001086E4 File Offset: 0x001068E4
	public bool ojo(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.ool(), a));
		if (!File.Exists(text))
		{
			return false;
		}
		bool flag;
		try
		{
			string text2;
			if (fs.djk(text))
			{
				text2 = fs.dji(File.ReadAllBytes(text));
			}
			else
			{
				text2 = File.ReadAllText(text);
			}
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				PreserveReferencesHandling = PreserveReferencesHandling.None,
				ContractResolver = new SaveManager.fv()
			};
			GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(text2, jsonSerializerSettings);
			if (gameSaveData == null || gameSaveData.townSaveData == null)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.oom() + ex.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x001087A8 File Offset: 0x001069A8
	private void jvl()
	{
		if (!Directory.Exists(this.nwr))
		{
			Debug.Log(a.oon());
			return;
		}
		Debug.Log(a.ooo());
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (File.Exists(Path.Combine(this.nwr, string.Format(a.oop(), i))))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Debug.Log(a.ooq());
			return;
		}
		int num = 0;
		string[] array = new string[]
		{
			a.oor(),
			a.oos(),
			a.oot()
		};
		for (int j = 0; j < array.Length; j++)
		{
			string text = Path.Combine(this.nwr, array[j]);
			string text2 = Path.Combine(this.nwr, string.Format(a.oou(), j));
			if (File.Exists(text))
			{
				try
				{
					File.Move(text, text2);
					num++;
					Debug.Log(string.Format(a.oov(), array[j], j));
				}
				catch (Exception ex)
				{
					Debug.LogError(a.oow() + array[j] + a.oox() + ex.Message);
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format(a.ooy(), num));
			return;
		}
		Debug.Log(a.ooz());
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x0010890C File Offset: 0x00106B0C
	private string fpe()
	{
		return Path.Combine(Application.persistentDataPath, this.user_id, a.opa());
	}

	// Token: 0x06001FCE RID: 8142 RVA: 0x00108924 File Offset: 0x00106B24
	public void fdp()
	{
		Debug.Log(a.opb());
		for (int i = 0; i < 3; i++)
		{
			if (this.dkt(i))
			{
				this.dlo(i);
			}
		}
		Debug.Log(a.opc());
	}

	// Token: 0x06001FCF RID: 8143 RVA: 0x00108964 File Offset: 0x00106B64
	private void dlt()
	{
		if (!Directory.Exists(this.nwr))
		{
			Debug.Log(a.nvo());
			return;
		}
		Debug.Log(a.nvp());
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (File.Exists(Path.Combine(this.nwr, string.Format(a.kfd(), i))))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Debug.Log(a.nvq());
			return;
		}
		int num = 0;
		string[] array = new string[]
		{
			a.kff(),
			a.kfg(),
			a.kfh()
		};
		for (int j = 0; j < array.Length; j++)
		{
			string text = Path.Combine(this.nwr, array[j]);
			string text2 = Path.Combine(this.nwr, string.Format(a.kfd(), j));
			if (File.Exists(text))
			{
				try
				{
					File.Move(text, text2);
					num++;
					Debug.Log(string.Format(a.nvr(), array[j], j));
				}
				catch (Exception ex)
				{
					Debug.LogError(a.nvs() + array[j] + a.kcz() + ex.Message);
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format(a.nvt(), num));
			return;
		}
		Debug.Log(a.nvu());
	}

	// Token: 0x06001FD0 RID: 8144 RVA: 0x00108AC8 File Offset: 0x00106CC8
	public void oir(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.opd(), a));
			return;
		}
		try
		{
			string text = Path.Combine(this.nwr, string.Format(a.ope(), a));
			string text2 = DateTime.Now.ToString(a.opf());
			string text3 = string.Format(a.opg(), a, text2);
			string text4 = Path.Combine(this.nws, text3);
			File.Copy(text, text4, true);
			Debug.Log(string.Format(a.oph(), a, text3));
			this.dlp(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.opi(), a, ex.Message));
		}
	}

	// Token: 0x06001FD1 RID: 8145 RVA: 0x00108B98 File Offset: 0x00106D98
	public int ftv()
	{
		SaveManager.fu[] array = this.dky();
		DateTime dateTime = DateTime.MinValue;
		int num = -1;
		foreach (SaveManager.fu fu in array)
		{
			if (fu.kpm && fu.kpv > dateTime)
			{
				dateTime = fu.kpv;
				num = fu.kpl;
			}
		}
		return num;
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x00108BF0 File Offset: 0x00106DF0
	public void fwl(int a)
	{
		PlayerPrefs.SetInt(a.opj(), 1);
		PlayerPrefs.SetInt(a.opk(), a);
		PlayerPrefs.Save();
		this.dkw();
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x00108C14 File Offset: 0x00106E14
	public void xy(bool a)
	{
		this.kqh = a;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.opl() + (a ? a.opn() : a.opm()));
			return;
		}
		Debug.LogWarning(a.opo());
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x00108C60 File Offset: 0x00106E60
	public bool obo(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.opp(), a));
			return false;
		}
		string text = Path.Combine(this.nwr, string.Format(a.opq(), a));
		bool flag;
		try
		{
			if (fs.djk(text))
			{
				Debug.Log(string.Format(a.opr(), a));
				flag = true;
			}
			else
			{
				string text2 = File.ReadAllText(text);
				string text3 = text + string.Format(a.ops(), DateTime.Now);
				File.Copy(text, text3, true);
				Debug.Log(a.opt() + text3);
				byte[] array = fs.djh(text2);
				File.WriteAllBytes(text, array);
				Debug.Log(string.Format(a.opu(), a));
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.opv(), a, ex.Message));
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x00108D60 File Offset: 0x00106F60
	public bool mqw(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.opw(), a));
			return false;
		}
		string text = Path.Combine(this.nwr, string.Format(a.opx(), a));
		bool flag;
		try
		{
			if (fs.djk(text))
			{
				Debug.Log(string.Format(a.opy(), a));
				flag = true;
			}
			else
			{
				string text2 = File.ReadAllText(text);
				string text3 = text + string.Format(a.opz(), DateTime.Now);
				File.Copy(text, text3, true);
				Debug.Log(a.oqa() + text3);
				byte[] array = fs.djh(text2);
				File.WriteAllBytes(text, array);
				Debug.Log(string.Format(a.oqb(), a));
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.oqc(), a, ex.Message));
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x00108E60 File Offset: 0x00107060
	public void nzm()
	{
		this.kqg = false;
		if (this.currentSlot != -1)
		{
			this.dkq();
			Debug.Log(a.oqd());
			return;
		}
		Debug.LogWarning(a.oqe());
	}

	// Token: 0x06001FD7 RID: 8151 RVA: 0x00108E90 File Offset: 0x00107090
	private void ifj()
	{
		try
		{
			Debug.Log(a.oqf());
			if (!Directory.Exists(this.nwr))
			{
				Debug.Log(a.oqg());
			}
			else
			{
				string version = Application.version;
				int num = 0;
				for (int i = 0; i < 3; i++)
				{
					string text = Path.Combine(this.nwr, string.Format(a.oqh(), i));
					if (File.Exists(text))
					{
						try
						{
							string text2 = this.dls(text);
							if (string.IsNullOrEmpty(text2))
							{
								Debug.LogWarning(string.Format(a.oqi(), i));
								text2 = a.oqj();
							}
							ea ea = SaveMigrationManager.cru(text2, version);
							if (!ea.kij)
							{
								Debug.LogWarning(string.Format(a.oqk(), i, ea.kim));
							}
							else if (!ea.kik)
							{
								Debug.Log(string.Format(a.oql(), i));
							}
							else
							{
								Debug.Log(string.Format(a.oqm(), i, text2, version));
								if (SaveMigrationManager.crv(text, text2, version))
								{
									num++;
									Debug.Log(string.Format(a.oqn(), i));
								}
								else
								{
									Debug.LogError(string.Format(a.oqo(), i));
								}
							}
						}
						catch (Exception ex)
						{
							Debug.LogError(string.Format(a.oqp(), i, ex.Message));
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.oqq(), num));
				}
				else
				{
					Debug.Log(a.oqr());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.oqs() + ex2.Message);
		}
	}

	// Token: 0x06001FD8 RID: 8152 RVA: 0x00109074 File Offset: 0x00107274
	private void dlr()
	{
		try
		{
			Debug.Log(a.oqt());
			if (!Directory.Exists(this.nwr))
			{
				Debug.Log(a.oqu());
			}
			else
			{
				string version = Application.version;
				int num = 0;
				for (int i = 0; i < 3; i++)
				{
					string text = Path.Combine(this.nwr, string.Format(a.kfd(), i));
					if (File.Exists(text))
					{
						try
						{
							string text2 = this.dls(text);
							if (string.IsNullOrEmpty(text2))
							{
								Debug.LogWarning(string.Format(a.oqv(), i));
								text2 = a.kev();
							}
							ea ea = SaveMigrationManager.cru(text2, version);
							if (!ea.kij)
							{
								Debug.LogWarning(string.Format(a.oqw(), i, ea.kim));
							}
							else if (!ea.kik)
							{
								Debug.Log(string.Format(a.oqx(), i));
							}
							else
							{
								Debug.Log(string.Format(a.oqy(), i, text2, version));
								if (SaveMigrationManager.crv(text, text2, version))
								{
									num++;
									Debug.Log(string.Format(a.oqz(), i));
								}
								else
								{
									Debug.LogError(string.Format(a.ora(), i));
								}
							}
						}
						catch (Exception ex)
						{
							Debug.LogError(string.Format(a.orb(), i, ex.Message));
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.orc(), num));
				}
				else
				{
					Debug.Log(a.ord());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.ore() + ex2.Message);
		}
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x00109258 File Offset: 0x00107458
	public bool[] igq()
	{
		bool[] array = new bool[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = this.dlx(i);
		}
		return array;
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x00109284 File Offset: 0x00107484
	public bool[] doe()
	{
		bool[] array = new bool[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = this.dlx(i);
		}
		return array;
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x001092B0 File Offset: 0x001074B0
	public SaveManager.fu pr(int a)
	{
		string text = Path.Combine(this.nwr, string.Format(a.orf(), a));
		SaveManager.fu fu = new SaveManager.fu
		{
			kpl = a,
			kpm = false,
			kpw = (a == this.currentSlot)
		};
		if (File.Exists(text))
		{
			try
			{
				GameSaveData gameSaveData = this.dku(a);
				if (gameSaveData != null)
				{
					fu.kpm = true;
					fu.kpn = gameSaveData.townSaveData.hot_level;
					fu.kpo = gameSaveData.townSaveData.hot_cycle;
					fu.kpp = gameSaveData.townSaveData.honor;
					fu.kpq = gameSaveData.townSaveData.coin;
					fu.kpr = gameSaveData.townSaveData.gem;
					fu.kps = (float)gameSaveData.gameTime / GameTime.GameTimeScale / -4615f / 8747f;
					fu.kpt = gameSaveData.houses.Count;
					Debug.Log(a.org() + a.ToString() + a.orh() + gameSaveData.houses.Count.ToString());
					int num = 0;
					foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
					{
						num += buildingSaveData.buildingUnit.residents.Count;
					}
					fu.kpu = num;
					fu.kpv = File.GetLastWriteTime(text);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format(a.ori(), a, ex.Message));
			}
		}
		return fu;
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x00109484 File Offset: 0x00107684
	public void mwf(int a)
	{
		if (File.Exists(Path.Combine(this.nwr, string.Format(a.orj(), a))))
		{
			GameSaveData gameSaveData = this.dku(a);
			Debug.Log(string.Format(a.ork(), a));
			Debug.Log(string.Format(a.orl(), gameSaveData.townSaveData.town_level));
			Debug.Log(string.Format(a.orm(), gameSaveData.townSaveData.honor));
			Debug.Log(string.Format(a.orn(), gameSaveData.townSaveData.coin));
			Debug.Log(string.Format(a.oro(), (float)gameSaveData.gameTime * -8456f * 347f / GameTime.GameTimeScale));
			Debug.Log(string.Format(a.orp(), gameSaveData.houses.Count));
			Debug.Log(string.Format(a.orq(), gameSaveData.monsters.Count));
			int num = 0;
			foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
			{
				num += buildingSaveData.buildingUnit.residents.Count;
			}
			Debug.Log(string.Format(a.orr(), num));
			return;
		}
		Debug.Log(string.Format(a.ors(), a));
	}

	// Token: 0x06001FDD RID: 8157 RVA: 0x0010961C File Offset: 0x0010781C
	public void hyv(int a)
	{
		if (File.Exists(Path.Combine(this.nwr, string.Format(a.ort(), a))))
		{
			GameSaveData gameSaveData = this.dku(a);
			Debug.Log(string.Format(a.oru(), a));
			Debug.Log(string.Format(a.orv(), gameSaveData.townSaveData.town_level));
			Debug.Log(string.Format(a.orw(), gameSaveData.townSaveData.honor));
			Debug.Log(string.Format(a.orx(), gameSaveData.townSaveData.coin));
			Debug.Log(string.Format(a.ory(), (float)gameSaveData.gameTime * -4394f * -9869f / GameTime.GameTimeScale));
			Debug.Log(string.Format(a.orz(), gameSaveData.houses.Count));
			Debug.Log(string.Format(a.osa(), gameSaveData.monsters.Count));
			int num = 0;
			foreach (BuildingSaveData buildingSaveData in gameSaveData.houses)
			{
				num += buildingSaveData.buildingUnit.residents.Count;
			}
			Debug.Log(string.Format(a.osb(), num));
			return;
		}
		Debug.Log(string.Format(a.osc(), a));
	}

	// Token: 0x06001FDE RID: 8158 RVA: 0x001097B4 File Offset: 0x001079B4
	public void lpl(int a)
	{
		if (!this.dkt(a))
		{
			Debug.LogWarning(string.Format(a.osd(), a));
			return;
		}
		try
		{
			string text = Path.Combine(this.nwr, string.Format(a.ose(), a));
			string text2 = DateTime.Now.ToString(a.osf());
			string text3 = string.Format(a.osg(), a, text2);
			string text4 = Path.Combine(this.nws, text3);
			File.Copy(text, text4, true);
			Debug.Log(string.Format(a.osh(), a, text3));
			this.dlp(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.osi(), a, ex.Message));
		}
	}

	// Token: 0x04000958 RID: 2392
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int MAX_SAVE_SLOTS = 3;

	// Token: 0x04000959 RID: 2393
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int MAX_BACKUP_FILES = 3;

	// Token: 0x0400095A RID: 2394
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int currentSlot = -1;

	// Token: 0x0400095B RID: 2395
	private const string kqc = "IsNewGame";

	// Token: 0x0400095C RID: 2396
	private const string kqd = "NewGameSlot";

	// Token: 0x0400095D RID: 2397
	private const string kqe = "LoadGameSlot";

	// Token: 0x0400095E RID: 2398
	private const string kqf = "IsLoading";

	// Token: 0x0400095F RID: 2399
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string user_id = SteamUser.GetSteamID().ToString();

	// Token: 0x04000960 RID: 2400
	private bool kqg;

	// Token: 0x04000961 RID: 2401
	private bool kqh;

	// Token: 0x04000962 RID: 2402
	private TutorialSaveData kqi;

	// Token: 0x02000193 RID: 403
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class fu
	{
		// Token: 0x04000963 RID: 2403
		public int kpl;

		// Token: 0x04000964 RID: 2404
		public bool kpm;

		// Token: 0x04000965 RID: 2405
		public int kpn;

		// Token: 0x04000966 RID: 2406
		public int kpo;

		// Token: 0x04000967 RID: 2407
		public long kpp;

		// Token: 0x04000968 RID: 2408
		public long kpq;

		// Token: 0x04000969 RID: 2409
		public int kpr;

		// Token: 0x0400096A RID: 2410
		public float kps;

		// Token: 0x0400096B RID: 2411
		public int kpt;

		// Token: 0x0400096C RID: 2412
		public int kpu;

		// Token: 0x0400096D RID: 2413
		public DateTime kpv;

		// Token: 0x0400096E RID: 2414
		public bool kpw;
	}

	// Token: 0x02000194 RID: 404
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class fv : DefaultContractResolver
	{
		// Token: 0x06001FE0 RID: 8160 RVA: 0x00109884 File Offset: 0x00107A84
		protected virtual JsonProperty mph(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			if (typeof(global::UnityEngine.Object).IsAssignableFrom(jsonProperty.PropertyType) || typeof(Component).IsAssignableFrom(jsonProperty.PropertyType) || typeof(GameObject).IsAssignableFrom(jsonProperty.PropertyType))
			{
				jsonProperty.ShouldSerialize = new Predicate<object>(SaveManager.fv.<>c.<>9.djz);
			}
			return jsonProperty;
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x00109908 File Offset: 0x00107B08
		[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
		[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
		protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			if (typeof(global::UnityEngine.Object).IsAssignableFrom(jsonProperty.PropertyType) || typeof(Component).IsAssignableFrom(jsonProperty.PropertyType) || typeof(GameObject).IsAssignableFrom(jsonProperty.PropertyType))
			{
				jsonProperty.ShouldSerialize = new Predicate<object>(SaveManager.fv.<>c.<>9.djz);
			}
			return jsonProperty;
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x0010998C File Offset: 0x00107B8C
		protected virtual JsonProperty luz(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			if (typeof(global::UnityEngine.Object).IsAssignableFrom(jsonProperty.PropertyType) || typeof(Component).IsAssignableFrom(jsonProperty.PropertyType) || typeof(GameObject).IsAssignableFrom(jsonProperty.PropertyType))
			{
				jsonProperty.ShouldSerialize = new Predicate<object>(SaveManager.fv.<>c.<>9.djz);
			}
			return jsonProperty;
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x00109A10 File Offset: 0x00107C10
		protected virtual JsonProperty jvp(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			if (typeof(global::UnityEngine.Object).IsAssignableFrom(jsonProperty.PropertyType) || typeof(Component).IsAssignableFrom(jsonProperty.PropertyType) || typeof(GameObject).IsAssignableFrom(jsonProperty.PropertyType))
			{
				jsonProperty.ShouldSerialize = new Predicate<object>(SaveManager.fv.<>c.<>9.djz);
			}
			return jsonProperty;
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x00109A99 File Offset: 0x00107C99
		[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
		[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
		protected override List<MemberInfo> GetSerializableMembers(Type objectType)
		{
			return objectType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Cast<MemberInfo>().ToList<MemberInfo>();
		}
	}

	// Token: 0x02000196 RID: 406
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class fw
	{
		// Token: 0x04000971 RID: 2417
		public string kpx;

		// Token: 0x04000972 RID: 2418
		public string kpy;

		// Token: 0x04000973 RID: 2419
		public DateTime kpz;

		// Token: 0x04000974 RID: 2420
		public long kqa;
	}

	// Token: 0x02000198 RID: 408
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class fx
	{
		// Token: 0x0600200C RID: 8204 RVA: 0x00109B34 File Offset: 0x00107D34
		internal void gmc()
		{
			this.kqb.GetComponent<CapsuleCollider>().excludeLayers = 50;
			this.kqb.GetComponent<MonsterManager>().dey();
			global::UnityEngine.Object.Destroy(this.kqb.GetComponent<MonsterManager>().gameObject);
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x00109B80 File Offset: 0x00107D80
		internal void dkk()
		{
			this.kqb.GetComponent<CapsuleCollider>().excludeLayers = 768;
			this.kqb.GetComponent<MonsterManager>().dey();
			global::UnityEngine.Object.Destroy(this.kqb.GetComponent<MonsterManager>().gameObject);
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x00109BCC File Offset: 0x00107DCC
		internal void lrr()
		{
			this.kqb.GetComponent<CapsuleCollider>().excludeLayers = 56;
			this.kqb.GetComponent<MonsterManager>().dey();
			global::UnityEngine.Object.Destroy(this.kqb.GetComponent<MonsterManager>().gameObject);
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x00109C18 File Offset: 0x00107E18
		internal void ekg()
		{
			this.kqb.GetComponent<CapsuleCollider>().excludeLayers = 17;
			this.kqb.GetComponent<MonsterManager>().dey();
			global::UnityEngine.Object.Destroy(this.kqb.GetComponent<MonsterManager>().gameObject);
		}

		// Token: 0x04000980 RID: 2432
		public GameObject kqb;
	}
}
