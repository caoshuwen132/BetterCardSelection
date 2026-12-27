using System.Collections.Generic;
using UnityEngine;
using HarmonyLib;
using System.Reflection;

namespace CSW.PinHover {
static class PinSettings {
    const string Pref="CSW.PinHover.Key";
    static readonly KeyCode[] keys=(KeyCode[])System.Enum.GetValues(typeof(KeyCode));
    static ConfirmDialogScreen listening;
    static ModsScreen menu;
    internal static KeyCode Key {get; private set;}
    static bool Chinese { get { return (Localization.GetCurrentLanguageCode() ?? "").StartsWith("zh"); } }
    static string T(string zh,string en) { return Chinese ? zh : en; }
    internal static void Load() {
        var key=(KeyCode)PlayerPrefs.GetInt(Pref,0);
        Key=Keyboard(key) ? key : KeyCode.None;
    }
    static bool Keyboard(KeyCode key) {
        return key>KeyCode.None && key<KeyCode.Mouse0 && System.Enum.IsDefined(typeof(KeyCode),key);
    }
    [HarmonyPatch(typeof(ModsScreen),"BuildDisplay")]
    static class ModList {
        static readonly FieldInfo rows=AccessTools.Field(typeof(ModsScreen),"displayedMods");
        static bool warned;
        [HarmonyPriority(Priority.Last)]
        static void Postfix(ModsScreen __instance) {
            KButton pending=null;
            try {
                var entries=rows==null ? null : rows.GetValue(__instance) as System.Collections.IList;
                if (entries==null) throw new System.InvalidOperationException("Missing displayedMods");
                AddOptions(__instance,entries,ref pending);
            } catch (System.Exception ex) {
                if (pending) Object.Destroy(pending.gameObject);
                if (!warned) Debug.LogWarning("[PinHover] Options button skipped: "+ex);
                warned=true;
            }
        }
        static void AddOptions(ModsScreen screen, System.Collections.IList entries, ref KButton pending) {
            var mods=Global.Instance.modManager.mods;
            foreach (object row in entries) {
                if (row==null) continue;
                var index=(int)AccessTools.Field(row.GetType(),"mod_index").GetValue(row);
                if (index<0 || index>=mods.Count || mods[index].staticID!="CSW.PinHover") continue;
                var rect=(RectTransform)AccessTools.Field(row.GetType(),"rect_transform").GetValue(row);
                if (!rect) continue;
                var refs=rect.GetComponent<HierarchyReferences>();
                if (!refs) continue;
                var label=refs.GetReference<LocText>("Version");
                var source=refs.GetReference<KButton>("ManageButton");
                if (!label || !source) continue;
                var version=label.transform;
                if (!version.parent || version.parent.Find("PinHoverOptions")) return;
                var button=pending=Object.Instantiate(source,version.parent,false);
                button.name="PinHoverOptions";
                button.transform.SetSiblingIndex(version.GetSiblingIndex()+1);
                button.ClearOnClick();
                button.isInteractable=true;
                button.onClick+=delegate { Open(screen); };
                button.GetComponentInChildren<LocText>(true).text=T("选项","Options");
                var layout=button.GetComponent<UnityEngine.UI.LayoutElement>();
                if (!layout) layout=button.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                layout.minWidth=layout.preferredWidth=Chinese ? 60f : 90f;
                layout.flexibleWidth=0;
                button.gameObject.SetActive(true);
                pending=null;
                return;
            }
        }
    }
    static ConfirmDialogScreen Dialog() {
        return (ConfirmDialogScreen)KScreenManager.Instance.StartScreen(
            ScreenPrefabs.Instance.ConfirmDialogScreen.gameObject,menu.gameObject);
    }
    static void Close() {
        listening=null;
        menu=null;
    }
    static void Save(KeyCode key) {
        Key=key;
        PlayerPrefs.SetInt(Pref,(int)key);
        PlayerPrefs.Save();
        Close();
    }
    static string Warning(KeyCode key) {
        var names=new List<string>();
        var bindings=GameInputMapping.GetBindingEntries();
        if (bindings==null) return T("\n暂时无法检查快捷键冲突。","\nBindings unavailable.");
        foreach(var b in bindings) {
            if ((int)b.mKeyCode!=(int)key) continue;
            string id="STRINGS.INPUT_BINDINGS."+(b.mGroup ?? "").ToUpperInvariant()+"."+b.mAction.ToString().ToUpperInvariant();
            string name=Strings.HasKey(id) ? (string)Strings.Get(id) : b.mAction.ToString();
            if (b.mModifier!=Modifier.None) name=b.mModifier+" + "+key+" ("+name+")";
            if (!names.Contains(name)) names.Add(name);
        }
        if (names.Count==0) return "";
        return T("\n<color=#FF9955>快捷键冲突或共用按键</color>  ","\n<color=#FF9955>Shared game key</color>  ")+
            string.Join(", ",names.ToArray())+T("\n游戏操作可能同时触发。","\nGame actions may also trigger.");
    }
    static void Open(ModsScreen parent) {
        menu=parent;
        string current=Key==KeyCode.None ? T("双击右键","Double right-click") : Key+Warning(Key);
        listening=null;
        Dialog().PopupConfirmDialog(T("当前方式  ","Current  ")+current+
            T("\n\n单击右键收起卡片。","\n\nRight-click to dismiss cards."),
            BeginCapture,Close,T("使用双击右键","Double right-click"),delegate { Save(KeyCode.None); },
            "Better Card Selection",T("点击更改快捷键","Change shortcut"),T("关闭","Close"),null);
    }
    static void BeginCapture() {
        listening=Dialog();
        listening.PopupConfirmDialog(T("请按下想用的键盘按键。","Press the key you want to use."),
            delegate { Open(menu); },Close,null,null,"Better Card Selection",
            T("返回","Back"),T("关闭","Close"),null);
    }
    static readonly FieldInfo editing=AccessTools.Field(typeof(KScreen),"_isEditing");
    static readonly FieldInfo stack=AccessTools.Field(typeof(KScreenManager),"screenStack");
    static readonly FieldInfo disabled=AccessTools.Field(typeof(KScreenManager),"inputDisabled");
    static int lastReasonFrame=-1;
    internal static void Skipped(string reason) {
        if (lastReasonFrame==Time.frameCount) return;
        lastReasonFrame=Time.frameCount;
        Debug.Log("[PinHover] "+Key+" skipped: "+reason);
    }
    internal static bool Pressed() {
        if (Key==KeyCode.None || !Input.GetKeyDown(Key)) return false;
        string reason=BlockedReason();
        if (reason!=null) { Skipped(reason); return false; }
        return true;
    }
    static bool OtherModifier(KeyCode left,KeyCode right) {
        return ModifierHeld(Key,left,right,Input.GetKey(left),Input.GetKey(right));
    }
    static bool ModifierHeld(KeyCode key,KeyCode left,KeyCode right,bool leftDown,bool rightDown) {
        return (key!=left && leftDown) || (key!=right && rightDown);
    }
    static string BlockedReason() {
        if (Input.GetMouseButton(1)) return "right mouse held";
        if (OtherModifier(KeyCode.LeftControl,KeyCode.RightControl) ||
            OtherModifier(KeyCode.LeftShift,KeyCode.RightShift) ||
            OtherModifier(KeyCode.LeftAlt,KeyCode.RightAlt)) return "modifier held";
        if (!KInputManager.isFocused || (disabled!=null && (bool)disabled.GetValue(null))) return "input disabled";
        if (menu && menu.IsScreenActive()) return "mod options";
        if (PauseScreen.Instance && PauseScreen.Instance.IsScreenActive()) return "pause menu";
        var screens=stack!=null && KScreenManager.Instance ?
            stack.GetValue(KScreenManager.Instance) as List<KScreen> : null;
        if (screens!=null) {
            foreach(var screen in screens) {
                if (!screen || !screen.IsScreenActive()) continue;
                if (screen is ConfirmDialogScreen || (editing!=null && (bool)editing.GetValue(screen)))
                    return screen.GetType().Name;
            }
        }
        return null;
    }
    // Leave all unrelated keyboard, mouse and release events in dispatch order.
    static void FilterCapture(List<KInputEvent> events, KeyCode key, BindingEntry[] bindings) {
        if (bindings==null) return;
        for(int i=events.Count-1;i>=0;i--) {
            var button=events[i] as KButtonEvent;
            if (button==null || button.Type!=InputEventType.KeyDown ||
                button.IsAction(Action.MouseLeft) || button.IsAction(Action.MouseRight)) continue;
            var action=button.GetAction();
            foreach(var binding in bindings) {
                if ((int)binding.mKeyCode!=(int)key || binding.mAction!=action) continue;
                events.RemoveAt(i);
                break;
            }
        }
    }
    internal static bool Capture(List<KInputEvent> events) {
        if (!listening || !listening.gameObject.activeInHierarchy) return false;
        if (Application.isFocused && Input.anyKeyDown) {
            foreach(var key in keys) {
                if (key<=KeyCode.None || key>=KeyCode.Mouse0 || !Input.GetKeyDown(key)) continue;
                FilterCapture(events,key,GameInputMapping.GetBindingEntries());
                var old=listening;
                listening=null;
                old.Deactivate();
                string warning=Warning(key);
                Dialog().PopupConfirmDialog(T("固定卡片  ","Pin cards  ")+key+warning,
                    delegate { Save(key); },Close,T("点击更改快捷键","Change shortcut"),BeginCapture,
                    "Better Card Selection",warning.Length==0 ? T("保存","Save") : T("仍然绑定","Bind anyway"),T("关闭","Close"),null);
                break;
            }
        }
        return true;
    }
}
}
