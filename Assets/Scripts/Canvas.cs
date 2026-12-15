using System;
using static Brinebell.Island;

namespace Brinebell
{
    public partial class Tide
    {
        const uint ink=0x493039,dim=0x805847,wood=0x80432e,light=0xfffae3,paper=0xffefc6,cream=0xffdfa1,
            tan=0xe6a45e,teal=0x22645f,sea=0x318978,aqua=0x8dd3ad,deep=0x243b45,red=0xb24536,peach=0xf59a64;
        void Box(float x,float y,float w,float h,uint c,float a=1)=>g.Fill(x,y,w,h,c,a);
        void Icon(string n,float x,float y,float size=32)=>g.Pic(n,x,y,size,size);
        void T(string t,float x,float y,float w,float h,int size=17,uint color=ink,int align=0,bool strong=false,bool wrap=false)
            =>g.Text(t,x,y,w,h,size,color,align,strong,wrap);
        void Mid(string t,float x,float y,float w,float h,int size=17,uint color=ink,bool strong=true)
            =>T(t,x,y,w,h,size,color,1,strong);
        void Shape(int x,int y,int w,int h,uint c,int edge=4,float a=1)
        {
            Box(x+edge,y,w-edge*2,edge,c,a);Box(x,y+edge,w,h-2*edge,c,a);Box(x+edge,y+h-edge,w-2*edge,edge,c,a);
        }
        void Panel(int x,int y,int w,int h,uint fill=paper)
        {
            Shape(x+2,y+5,w,h,0x231d31,7,.35f);
            Shape(x,y,w,h,ink,6);
            Shape(x+3,y+3,w-6,h-6,0xc37840);
            Shape(x+5,y+5,w-10,h-11,0xf6bf6c);
            Shape(x+7,y+7,w-14,h-16,fill,3);
            Box(x+11,y+7,w-22,2,light);
        }
        bool Hover(float x,float y,float w,float h)=>g.mx>=x && g.mx<x+w && g.my>=y && g.my<y+h;
        bool Hit(float x,float y,float w,float h)
        {
            if(!actionLock && g.clicked && Hover(x,y,w,h)){actionLock=true;return true;}
            return false;
        }
        bool Button(int x,int y,int w,int h,string text,bool hot=false,string icon=null,int size=17,bool available=true)
        {
            bool over=available&&Hover(x,y,w,h);
            bool tapped=available&&Hit(x,y,w,h);
            int k=over?-2:0;y+=k;
            Shape(x,y+2,w,h,ink);
            Shape(x,y,w,h,ink);
            Shape(x+2,y+2,w-4,h-4,hot?teal:0xcd8046,3);
            Shape(x+3,y+3,w-6,h-8,!available?0xe2c69a:hot?(over?0x3c9b82:sea):(over?light:cream),2);
            Box(x+6,y+3,w-12,2,hot?aqua:light);
            int left=0;
            if(icon!=null){
                int z=Math.Min(32,h-8);
                Icon(icon,x+(text==""?(w-z)/2:8),y+(h-z)/2-1,z);left=z+5;
            }
            if(text!="")Mid(text,x+left,y-1,w-left,h,size,!available?dim:hot?light:ink);
            if(tapped) Play("select");
            return tapped;
        }
        void Tooltip(string msg,float xx,float yy)
        {
            int w=Math.Min(440,Math.Max(90,18*msg.Length+20));
            int x=(int)Math.Max(4,Math.Min(1148-w,xx-w/2)),y=(int)Math.Max(55,yy-43);
            Shape(x,y,w,34,deep,5,.96f); Mid(msg,x,y,w,34,16,light,false);
        }
        bool Window(string title,string icon,int x,int y,int w,int h)
        {
            Panel(x,y,w,h);Icon(icon,x+22,y+17,36);
            T(title,x+68,y+13,w-150,42,24,ink,0,true);
            Box(x+22,y+60,w-44,2,tan);
            if(Button(x+w-56,y+14,38,34,"×",false,null,23)){Close();return false;}
            return true;
        }

        public void Paint()
        {
            actionLock=false;
            DrawIsland();
            if(page==Page.Shore) {HUD();return;}
            if(page==Page.Festival){Lanterns();return;}
            Box(0,0,1152,648,0x172739,.47f);
            switch(page)
            {
                case Page.Talk: Conversation();break;
                case Page.Book: Journal();break;
                case Page.Store: Market();break;
                case Page.Night: Sunset();break;
                case Page.Options: Settings();break;
                case Page.Guide: Help();break;
                case Page.Memories: Memories();break;
            }
        }
        void HUD()
        {
            Panel(16,14,224,53);
            Icon(s.hourMinute>=1080?"moon":s.rain?"rain":"sun",29,22,34);
            T("第 "+s.day+" 天",70,17,84,42,19,ink,0,true);
            string time=(s.hourMinute/60).ToString("00")+":"+(s.hourMinute%60).ToString("00");
            T(time,146,17,77,42,20,teal,1,true);
            Panel(249,14,112,53); Icon("coin",260,23,32); Mid(s.coins.ToString(),289,17,63,42,20);
            if(Button(792,17,102,43,"手账",false,"book"))Open(Page.Book);
            if(Button(902,17,101,43,"休息",false,"moon"))Open(Page.Night);
            if(Button(1011,17,57,43,"",false,"gear"))Open(Page.Options);
            if(Button(1076,17,57,43,"?",false,null,22))Open(Page.Guide);
            if(Hover(1011,17,57,43))Tooltip("模型与设置",1038,110);
            if(Hover(1076,17,57,43))Tooltip("玩法指南",1100,110);
            if(page!=Page.Shore)return;
            string objective=s.harvested==0?"点击金黄的麦穗，收获第一份金麦":s.sown==0?"点击空地播种，再点一次浇水":"点击村民对话，聊聊今天的计划";
            bool any=false;
            for(int i=0;i<3;i++){
                var q=s.folk[i].job;if(q==null)continue;any=true;
                objective=Names[i]+" · "+Progress(q);
                if(q.delivered && s.day>=q.due || q.accepted && !q.delivered && s.stock[q.crop]>=q.amount)break;
            }
            if(!any && s.tasks>0)objective="海岛信物  "+Badges()+" / 3    ·    打开手账查看进度";
            if(!any && Badges()==3)objective="信物集齐 · 点击右侧帆船参加潮灯夜";
            if(saveFailed)objective="存档写入失败，请检查存档目录权限";
            int span=Math.Min(484,Math.Max(290,objective.Length*16+56));
            Shape(576-span/2,20,span,37,deep,6,.94f);
            Icon("bell",586-span/2,25,26);
            Mid(objective,576-span/2+34,19,span-40,38,15,light,false);
            if(Hit(576-span/2,20,span,37))Open(any?Page.Book:Page.Guide);

            for(int c=0;c<3;c++)
            {
                int a=342+c*159;bool sel=c==s.selected;
                if(Button(a,576,152,55,Food[c]+"  ×"+s.seeds[c],sel,"item"+c,18))s.selected=c;
                if(Hover(a,576,152,55))Tooltip(Food[c]+"种子 · 浇水 "+Days[c]+" 天成熟",a+76,570);
                if(sel){Box(a+70,570,12,3,light);Box(a+73,567,6,3,light);}
            }
            if(Button(841,581,126,47,"去集市",false,"coin"))Aim(Shop,271,102);
            Shape(18,580,305,47,deep,5,.94f);
            Icon("can",29,585,33);
            T("点击田地",68,582,90,40,17,0xffdb83,0,true);
            T("播种  /  浇水  /  收获",147,582,168,40,15,light);
            Shape(985,580,150,47,deep,5,.94f);
            Mid(Mode(brain.mode),985,582,150,40,16,light);
            if(Hit(985,580,150,47))Open(Page.Options);
            if(toast>0){
                int n=Math.Min(870,Math.Max(140,notice.Length*18+40));
                Shape(576-n/2,516,n,38,deep,5,.95f);Mid(notice,576-n/2,516,n,38,17,light);
            }
            if(page!=Page.Shore || g.my<70 || g.my>566 || g.mx<0 || g.mx>1152)return;
            if(Badges()==3)Icon("bell",1051,137+R(Sin(4*gameTime)*5),35);
            if(Hover(1008,138,117,166)){
                Tooltip(Badges()==3?"赴约 · 潮灯夜":"集齐三件信物，解锁潮灯夜",1065,149);
                if(Hit(1008,138,117,166)){
                    if(Badges()==3)Aim(Fest,503,205);else Open(Page.Book);
                }
                return;
            }
            for(int i=0;i<3;i++)
            {
                var a=npc[i];
                if(Hover(a.x*2-35,a.y*2-95,70,99)){
                    if(Hit(a.x*2-35,a.y*2-95,70,99))Approach(i);
                    Tooltip("找"+Names[i]+"聊聊 · "+s.Topic(i),2*a.x,2*a.y-93);return;
                }
            }
            if(Hover(472,74,148,118)){
                Tooltip("海湾集市 · 买种子 / 卖收成",546,98);
                if(Hit(472,74,148,118))Aim(Shop,271,102);
                return;
            }
            if(Hover(368,302,384,168)){
                int k=(int)((g.mx-368)/48)+(int)((g.my-302)/42)*8;
                var b=s.beds[k];
                string verb=b.crop<0?"播种 "+Food[s.selected]:b.Ready?"收获 "+Food[b.crop]:Food[b.crop]+(b.wet?" · 已浇 · 还需 "+(Days[b.crop]-b.age)+" 天":" · 浇水");
                int x=BX(k)*2-24,y=BY(k)*2-20;
                for(int j=0;j<4;j++){
                    int u=j%2==0?x:x+45,v=j<2?y:y+38;
                    Box(u,v,3, j<2?11:3,light);Box(u-(j%2)*8,v,11,3,light);
                    if(j>=2)Box(u,v-8,3,8,light);
                }
                Tooltip(verb,x+24,y-6);
                if(Hit(368,302,384,168))Aim(k,BX(k),BY(k)-2);
                return;
            }
            if(Hit(0,70,1152,496))Aim(-1,g.mx/2,g.my/2);
        }
        int Badges(){
            int n=0;foreach(var f in s.folk)if(f.completed>0)n++;return n;
        }
        string Progress(Errand q)
        {
            if(q.delivered)return s.day>=q.due?"可以回访领取回礼":"第 "+q.due+" 天回访";
            if(!q.accepted)return "有一份委托待确认";
            return "送给"+Names[q.recipient]+" "+Food[q.crop]+" "+s.stock[q.crop]+"/"+q.amount;
        }
    }
}
