using System;
using System.Collections.Generic;
using UnityEngine;

namespace Brinebell
{
    // 新工程仅需一个空场景，也可把该组件手动挂在场景对象上。
    public sealed class BrinebellGame : MonoBehaviour
    {
        Tide tide;
        UnitySurface view;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(FindFirstObjectByType<BrinebellGame>()==null) new GameObject("潮铃农场").AddComponent<BrinebellGame>();
        }

        void Awake()
        {
            Application.targetFrameRate=60;
            var cam=Camera.main;
            if(cam==null) cam=new GameObject("Sea Camera",typeof(Camera)).GetComponent<Camera>();
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color32(35,47,57,255);
            if(FindFirstObjectByType<AudioListener>()==null) cam.gameObject.AddComponent<AudioListener>();
            view=new UnitySurface(this);
            bool proof=Array.IndexOf(Environment.GetCommandLineArgs(),"-brinebellProof")>=0;
            tide=new Tide(view,proof || Array.IndexOf(Environment.GetCommandLineArgs(),"-brinebellDemo")>=0);
            Input.imeCompositionMode=IMECompositionMode.On;
            if(proof)StartCoroutine(Capture());
        }
        System.Collections.IEnumerator Capture()
        {
            Application.runInBackground=true;
            var path=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../Screenshots"));
            System.IO.Directory.CreateDirectory(path);
            yield return null;
            for(int i=0;i<7;i++)
            {
                tide.Showcase(i);
                yield return null;
                yield return new WaitForEndOfFrame();
                var img=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
                img.ReadPixels(new Rect(0,0,img.width,img.height),0,0);
                img.Apply();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(path,"shot"+i+".png"),img.EncodeToPNG());
                Destroy(img);
            }
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-brinebellCheckLocal")>=0)
            {
                var island=Island.NewGame();
                island.Gift(0,1);
                yield return StartCoroutine(Mind.Ask(new BrainSettings(),island.Context(0),"试烤海盐面包缺什么？我想帮忙。",(t,e)=>{
                    if(t==null)Debug.LogError("LOCAL ERROR "+e);
                    else Debug.Log("LOCAL PASS "+JsonUtility.ToJson(t));
                }));
                yield return StartCoroutine(Mind.Ask(new BrainSettings(),"你是面包师麦冬。最爱金麦。你在路边看到农夫收获金麦。",null,(t,e)=>{
                    if(t==null)Debug.LogError("WITNESS ERROR "+e);
                    else Debug.Log("WITNESS PASS "+JsonUtility.ToJson(t));
                }));
            }
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-brinebellCheckCompat")>=0)
            {
                var test=new BrainSettings{mode=2,url="http://127.0.0.1:18116/v1",model="test",key="dummy-loopback-probe"};
                yield return StartCoroutine(Mind.Ask(test,"仅用于本机回归测试。","你好",(t,e)=>{
                    if(t==null || t.reply!="海风正好")Debug.LogError("COMPAT ERROR "+e);
                    else Debug.Log("COMPAT PASS");
                }));
            }
            Debug.Log("Brinebell proof finished");
            Application.Quit();
        }
        void Update()
        {
            view.Poll();
            tide.Tick(Math.Min(.08f,Time.unscaledDeltaTime));
        }
        void OnGUI()
        {
            if(tide==null)return;
            var saved=GUI.matrix;
            view.Begin();
            tide.Paint();
            view.End();
            GUI.matrix=saved;
        }
        void OnApplicationQuit() => tide?.Shutdown();
    }

    sealed class UnitySurface: Surface
    {
        readonly BrinebellGame host;
        readonly AudioSource music, fx;
        readonly Font font;
        readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        readonly Dictionary<int,GUIStyle> fonts=new Dictionary<int,GUIStyle>();
        readonly Dictionary<KeyCode,string> keys=new Dictionary<KeyCode,string>{
            {KeyCode.W,"w"},{KeyCode.A,"a"},{KeyCode.S,"s"},{KeyCode.D,"d"},
            {KeyCode.UpArrow,"up"},{KeyCode.DownArrow,"down"},{KeyCode.LeftArrow,"left"},{KeyCode.RightArrow,"right"},
            {KeyCode.Alpha1,"1"},{KeyCode.Alpha2,"2"},{KeyCode.Alpha3,"3"},
            {KeyCode.E,"e"},{KeyCode.J,"j"},{KeyCode.B,"b"},{KeyCode.M,"m"},
            {KeyCode.Space,"space"},{KeyCode.Escape,"escape"},{KeyCode.F5,"f5"},
            {KeyCode.Return,"return"},{KeyCode.KeypadEnter,"return"},{KeyCode.Tab,"tab"}};
        GUIStyle entry;
        string nextFocus;
        float scale,ox,oy;
        public UnitySurface(BrinebellGame owner)
        {
            host=owner;
            font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","Microsoft YaHei UI","SimHei","PingFang SC","Noto Sans CJK SC","Arial"},18);
            foreach(var t in Resources.LoadAll<Texture2D>("Art")) { t.filterMode=FilterMode.Point;art[t.name]=t; }
            foreach(var c in Resources.LoadAll<AudioClip>("Sound"))clips[c.name]=c;
            music=owner.gameObject.AddComponent<AudioSource>();fx=owner.gameObject.AddComponent<AudioSource>();
            music.loop=true; music.volume=.29f; fx.volume=.60f;
            if(clips.TryGetValue("seaside",out var bg))music.clip=bg;
        }
        public override string SaveDirectory=>Application.persistentDataPath;
        public override string Json(object o)=>JsonUtility.ToJson(o,true);
        public override T Read<T>(string text)=>JsonUtility.FromJson<T>(text);
        public override void Quit() {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        public override void Music(bool on)
        {
            if(on && !music.isPlaying && music.clip!=null)music.Play();
            if(!on)music.Stop();
        }
        public override void Sound(string name){ if(clips.TryGetValue(name,out var c)) fx.PlayOneShot(c); }
        public override void Ask(BrainSettings settings,string context,string text,Action<Thought,string> done)
            =>host.StartCoroutine(Mind.Ask(settings,context,text,done));
        public override void Cancel()=>Mind.Cancel();
        static Color Ink(uint c,float a=1)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(a*255));
        public void Poll()
        {
            held.Clear();pressed.Clear();
            foreach(var kv in keys) {
                if(Input.GetKey(kv.Key))held.Add(kv.Value);
                if(Input.GetKeyDown(kv.Key))pressed.Add(kv.Value);
            }
            if(!string.IsNullOrEmpty(Input.compositionString))pressed.Remove("return");
        }
        public void Begin()
        {
            scale=Math.Min(Screen.width/1152f,Screen.height/648f);
            ox=(Screen.width-1152*scale)*.5f; oy=(Screen.height-648*scale)*.5f;
            GUI.matrix=Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,new Vector3(scale,scale,1));
            var e=Event.current;
            Vector3 pointer=Input.mousePosition;
            mx=(pointer.x-ox)/scale;my=(Screen.height-pointer.y-oy)/scale;
            clicked=e.type==EventType.MouseDown && e.button==0;
        }
        public void End()
        {
            if(nextFocus!=null && Event.current.type==EventType.Repaint)
            { GUI.FocusControl(nextFocus);nextFocus=null; }
            clicked=false;
        }
        public override void Fill(float x,float y,float w,float h,uint color,float alpha=1)
        {
            if(Event.current.type!=EventType.Repaint||w<=0||h<=0)return;
            GUI.color=Ink(color,alpha); GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        }
        public override void Pic(string name,float x,float y,float w,float h,int col=0,int row=0,int cols=1,int rows=1,float alpha=1)
        {
            if(Event.current.type!=EventType.Repaint||!art.TryGetValue(name,out var tex))return;
            GUI.color=new Color(1,1,1,alpha);
            GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),tex,new Rect((float)col/cols,(rows-row-1f)/rows,1f/cols,1f/rows));
            GUI.color=Color.white;
        }
        public override void Text(string text,float x,float y,float w,float h,int size,uint color,int align=0,bool bold=false,bool wrap=false)
        {
            if(Event.current.type!=EventType.Repaint||string.IsNullOrEmpty(text))return;
            int id=size*100+10*align+(bold?2:0)+(wrap?1:0);
            if(!fonts.TryGetValue(id,out var style)) {
                style=new GUIStyle{font=font,fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,wordWrap=wrap,
                    richText=false,clipping=TextClipping.Clip,alignment=align==1?TextAnchor.MiddleCenter:align==0?TextAnchor.MiddleLeft:TextAnchor.MiddleRight};
                fonts[id]=style;
            }
            style.normal.textColor=Ink(color);
            GUI.Label(new Rect(x,y,w,h),text,style);
        }
        public override void Focus(string id)=>nextFocus=id;
        public override string Edit(string id,string value,int x,int y,int w,int h,int maxLength,bool password=false)
        {
            if(entry==null)
            {
                entry=new GUIStyle{font=font,fontSize=17,alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,richText=false,padding=new RectOffset(8,8,2,2)};
                entry.normal.textColor=entry.focused.textColor=entry.hover.textColor=entry.active.textColor=Ink(0x432e32);
            }
            Fill(x,y,w,h,0xfffcf4);
            GUI.SetNextControlName(id);
            if(GUI.GetNameOfFocusedControl()==id) Input.compositionCursorPos=new Vector2(ox+scale*(x+12),oy+scale*(y+h));
            var area=new Rect(x,y,w,h);
            var prior=GUI.skin.settings.cursorColor;
            GUI.skin.settings.cursorColor=Ink(0x432e32);
            string result=password?GUI.PasswordField(area,value??"",'•',maxLength,entry):GUI.TextField(area,value??"",maxLength,entry);
            GUI.skin.settings.cursorColor=prior;
            return result;
        }
    }
}
