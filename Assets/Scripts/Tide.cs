using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using static Brinebell.Island;

namespace Brinebell
{
    public partial class Tide
    {
        enum Page { Shore, Talk, Book, Store, Night, Options, Guide, Memories, Festival }
        readonly Surface g;
        Island s;
        Walker me;
        Walker[] npc;
        BrainSettings brain=new BrainSettings(), draft;
        Page page;
        string notice="", response="", draftLine="", source="", lastLine="", note="", configMessage="";
        bool pending, testing, sample, loadedBackup, saveFailed, actionLock, observing;
        int speaking=-1;
        float bubble;
        string remark="";
        int target=-1,who,serial,sceneLine;
        float gameTime, clock, toast, pulse,waiting,arrivalX,arrivalY,dustX,dustY;
        string burst="";
        readonly int[] schedule={0,0,0};
        const int Meet=40, Shop=50, Fest=51;
        public Tide(Surface surface,bool preview=false)
        {
            g=surface;
            sample=preview;
            s=preview?NewGame():Load();
            InitActors();
            g.Music(!preview && s.music);
        }
        void InitActors()
        {
            me=Walker.Open(s.x,s.y)?new Walker(s.x,s.y):new Walker(278,138);
            npc=new[]{new Walker(120,134),new Walker(410,141),new Walker(115,256)};
            for(int i=0;i<3;i++){schedule[i]=-1; Plan(i,true);}
        }
        string FileAt(string name)=>Path.Combine(g.SaveDirectory,name);
        T ReadFile<T>(string name) where T:class
        {
            try{ var path=FileAt(name);return File.Exists(path)?g.Read<T>(File.ReadAllText(path,Encoding.UTF8)):null; }
            catch{return null;}
        }
        Island Load()
        {
            var b=ReadFile<BrainSettings>("connection.json");
            if(b!=null && Mind.Validate(b)==null){brain=b;brain.key="";}
            foreach(var path in new[]{"island.json","island.bak"}){
                var data=ReadFile<Island>(path);
                if(data!=null && data.IsValid()){
                    if(path.EndsWith("bak")){loadedBackup=true;Toast("已恢复上一个存档");}
                    return data;
                }
            }
            return NewGame();
        }
        void WriteFile(string name,object o)
        {
            Directory.CreateDirectory(g.SaveDirectory);
            string path=FileAt(name),tmp=path+".tmp";
            File.WriteAllText(tmp,g.Json(o),new UTF8Encoding(false));
            if(File.Exists(path))File.Replace(tmp,path,name=="island.json"&&!loadedBackup?FileAt("island.bak"):null);
            else File.Move(tmp,path);
        }
        void Save(bool announce=false)
        {
            if(sample)return;
            s.x=me.x;s.y=me.y;
            try{
                WriteFile("island.json",s);loadedBackup=false;saveFailed=false;
                if(announce)Toast("已保存 · 第 "+s.day+" 天");
            }catch{saveFailed=true;Toast("无法保存，请检查存档目录的写入权限");}
        }
        public void Shutdown(){CancelRequest();Save();}
        void Play(string sound){if(s.sound&&!sample && sound!="")g.Sound(sound);}
        void Toast(string t){notice=t;toast=3.0f;}
        void CancelRequest()
        {
            ++serial;
            if(pending||testing||observing)g.Cancel();
            pending=testing=observing=false;
        }
        void Open(Page next)
        {
            CancelRequest();page=next;g.Focus("");me.path.Clear();target=-1;note="";
            if(page==Page.Options) {
                draft=new BrainSettings{mode=brain.mode,url=brain.url,model=brain.model,key=brain.key??"",ambient=brain.ambient};
                configMessage="";
            }
            if(page==Page.Talk){
                response=s.Greeting(who);draftLine="";source="";lastLine="";Play("talk");
                var f=npc[who];f.Face(me.x-f.x,me.y-f.y);
                me.Face(f.x-me.x,f.y-me.y);
                g.Focus("talk");
            }
        }
        void Close()
        {
            if(page==Page.Talk){
                var f=s.folk[who];
                if(f.intent=="idle")npc[who].path.Clear();
                else if(!string.IsNullOrEmpty(f.intent)) Destination(who,f.intent);
            }
            Open(Page.Shore);Save();
        }
        void Destination(int i,string dest,bool instant=false)
        {
            float x,y;
            if(dest=="market"){x=222+49*i;y=111;}
            else if(dest=="pier"){x=455+34*i;y=207;}
            else if(dest=="farm"){x=new[]{160,396,158}[i];y=new[]{172,177,216}[i];}
            else {x=new[]{120,410,115}[i];y=new[]{134,141,256}[i];}
            if(instant)npc[i]=new Walker(x,y);
            else npc[i].MoveTo(x,y);
        }
        static readonly string[,] Stops={{"home","farm","market","pier","home"},{"home","pier","farm","market","home"},{"home","market","pier","farm","home"}};
        void Plan(int i,bool instant=false)
        {
            int m=s.hourMinute;
            int k=m<540?0:m<720?1:m<900?2:m<1080?3:4;
            if(schedule[i]==k)return;
            schedule[i]=k;
            string dest=Stops[i,k];
            if(s.rain && dest=="pier")dest="home";
            if(k==1&&s.folk[i].affinity>=18)dest="farm";
            if(instant&&!string.IsNullOrEmpty(s.folk[i].intent)&&s.folk[i].intent!="idle")dest=s.folk[i].intent;
            else s.folk[i].intent="";
            Destination(i,dest,instant);
        }
        void Send(string msg)
        {
            msg=(msg??"").Trim();
            if(pending||msg.Length==0)return;
            draftLine="";lastLine=msg;waiting=0;note="";pending=true;
            int token=++serial;
            Action<Thought,string> done=(mind,err)=>{
                if(token!=serial || page!=Page.Talk)return;
                pending=false;
                source=mind!=null?"模型回应":brain.mode==0?"离线回应":"离线回应 · "+err;
                response=s.Respond(who,msg,mind,out int delta,out bool offered);
                if(delta!=0)note="好感 "+(delta>0?"+":"")+delta;
                if(offered)note+=(note.Length>0?"  ·  ":"")+"新委托";
                Play(offered?"chime":"talk");Save();g.Focus("talk");
            };
            if(brain.mode==0)done(null,null);
            else g.Ask(brain,s.Context(who),msg,done);
        }
        void TestBrain()
        {
            if(testing)return;
            string issue=Mind.Validate(draft);
            if(issue!=null){configMessage=issue;return;}
            if(draft.mode==0){configMessage="离线模式不需要连接。";return;}
            int token=++serial;testing=true;waiting=0;
            configMessage="正在测试连接…";
            g.Ask(draft,"你是面包师麦冬。今天在试烤面包。允许提议委托：否。","早上好！",(t,e)=>{
                if(token!=serial)return;
                testing=false;configMessage=t!=null?"连接成功 · "+Short(t.reply,27):e;
            });
        }
        void Commit()
        {
            string issue=Mind.Validate(draft);if(issue!=null){configMessage=issue;return;}
            brain=draft;
            try{
                if(!sample)WriteFile("connection.json",new BrainSettings{mode=brain.mode,url=brain.url,model=brain.model,ambient=brain.ambient});
                Close();Toast("已应用对话设置 · "+Mode(brain.mode));
            }catch{configMessage="当前设置已生效，但写入配置文件失败";}
        }
        static string Mode(int n)=>n==1?"本机 Ollama":n==2?"兼容 API":"离线";
        bool Down(string key)=>g.pressed.Contains(key);
        int Axis(string a,string b)=>g.held.Contains(a)||g.held.Contains(b)?1:0;
        public void Tick(float dt)
        {
            dt=Math.Min(.08f,Math.Max(0,dt));
            gameTime+=dt;waiting+=dt;toast-=dt;pulse-=dt;bubble-=dt;
            if(Down("escape")){
                if(pending||testing){CancelRequest();configMessage="已停止测试";source="已取消";draftLine=lastLine;lastLine="";return;}
                if(page!=Page.Shore)Close();else Open(Page.Options);
                return;
            }
            if(page==Page.Talk&&Down("return")){Send(draftLine);return;}
            if(page==Page.Festival&&(Down("return")||Down("space"))){Advance();return;}
            if(page==Page.Book && (Down("j")||Down("tab"))){Close();return;}
            if(page!=Page.Shore)return;
            if(Down("f5")) Save(true);
            if(Down("j")||Down("tab"))Open(Page.Book);
            else if(Down("b"))Open(Page.Store);
            else if(Down("m"))Open(Page.Options);
            if(page!=Page.Shore)return;
            for(int i=0;i<3;i++) if(Down((i+1).ToString())){s.selected=i;Play("select");}
            if((clock+=dt)>=.45f && s.hourMinute<1200){clock=0;s.hourMinute++;if(s.hourMinute==1200)Toast("入夜了 · 点右上角月亮休息，作物才会长大");}
            if(Down("space")||Down("e")) Nearby();
            int h=Axis("d","right")-Axis("a","left"),v=Axis("s","down")-Axis("w","up");
            if(h!=0 || v!=0)target=-1;
            for(int i=0;i<3;i++){
                if(target==Meet+i){npc[i].walking=false;continue;}
                Plan(i); npc[i].Tick(dt*25);
            }
            me.Tick(dt*108,h,v);
            if(target>=0 && me.Distance(arrivalX,arrivalY)<(target>=Meet?23:9)){
                me.path.Clear();me.walking=false;
                int act=target;target=-1;
                if(act==Fest){sceneLine=0;Open(Page.Festival);Play("chime");}
                else if(act==Shop)Open(Page.Store);
                else if(act>=Meet){who=act-Meet;Open(Page.Talk);}
                else UseBed(act);
            }
            else if(target>=0 && me.path.Count==0){target=-1;Toast("走不到那里，再靠近一点试试");}
        }
        void UseBed(int k)
        {
            int crop=s.beds[k].crop;
            var text=s.FieldAction(k,out burst);
            if(burst!=""){
                for(int i=0;i<3;i++){
                    if(npc[i].Distance(BX(k),BY(k))>107)continue;
                    var seen=s.Witness(i,crop,burst);
                    if(seen!=""){
                        text+=" · "+seen;
                        Observe(i);
                    }
                }
                pulse=.65f;dustX=BX(k);dustY=BY(k);Play(burst);Save();
            }
            me.face=0;Toast(text);
        }
        void Observe(int i)
        {
            var f=s.folk[i];
            if(f.reactedDay==s.day || observing || pending || testing)return;
            f.reactedDay=s.day;
            speaking=i;remark=f.comment;bubble=4.5f;
            if(!brain.ambient || brain.mode==0) return;
            // 目击事件最多每人每天一次。打开面板时让出网络请求给面对面的对话。
            int current=++serial;
            observing=true;
            string context="你叫"+Names[i]+"，是"+Jobs[i]+"。"+Traits[i]+"。今天忙着"+s.Topic(i)+"。与农夫关系为"+f.Bond+
                "。真实观察记录："+string.Join("；",f.notes)+"。刚刚发生的事："+f.notes[f.notes.Count-1];
            g.Ask(brain,context,null,(thought,err)=>{
                if(serial!=current)return;
                observing=false;
                if(thought==null||page!=Page.Shore||target==Meet+i)return;
                f.comment=Short(thought.reply,24);speaking=i;remark=f.comment;bubble=5;
                f.intent=thought.intent;
                if(f.intent=="idle")npc[i].path.Clear();else Destination(i,f.intent);
                f.Note("说起田里的事："+f.comment,s.day);
                Save();
            });
        }
        void Aim(int code,float x,float y)
        {
            target=code;arrivalX=x;arrivalY=y;
            me.MoveTo(x,y);
        }
        void Approach(int i)=>Aim(Meet+i,npc[i].x,npc[i].y);
        void Nearby()
        {
            for(int n=0;n<3;n++)if(npc[n].Distance(me.x,me.y)<32){Approach(n);return;}
            if(me.Distance(270,99)<34){Open(Page.Store);return;}
            int best=-1;float min=32;
            for(int k=0;k<32;k++){
                float d=me.Distance(BX(k),BY(k));
                if(d<min){best=k;min=d;}
            }
            if(best>=0)Aim(best,BX(best),BY(best)-2); else Toast("靠近居民或田地互动，也可以直接点击目标");
        }
        void Rest()
        {
            var msg=s.Sleep();bubble=0;
            me=new Walker(278,138);s.x=278;s.y=138;InitActors();
            Close();Play("chime");Toast(msg);
        }
        static int BX(int k)=>196+k%8*24;
        static int BY(int k)=>161+k/8*21;
        // 可重复的展示画面只使用临时数据，不改变玩家的存档。
        public void Showcase(int index)
        {
            sample=true;s=NewGame();brain=new BrainSettings();InitActors();gameTime=1.5f;
            page=Page.Shore;toast=0;g.mx=g.my=-100;
            if(index==1||index==2){
                who=0;Open(Page.Talk);s.Gift(0,1);lastLine="今天的海盐面包还需要什么？我来帮忙吧。";
                response=s.Respond(0,lastLine,null,out _,out _);note="好感 +2  ·  新委托";source="离线回应";
                if(index==2){s.folk[0].job.accepted=true;Open(Page.Book);}
            }
            if(index==3)Open(Page.Options);
            if(index==4)Open(Page.Store);
            if(index==5){s.hourMinute=1180;s.rain=true;for(int j=0;j<3;j++)Plan(j,true);}
            if(index==6){sceneLine=2;Open(Page.Festival);}
        }
    }
}
