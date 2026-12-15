using System;
using static Brinebell.Island;

namespace Brinebell
{
    public partial class Tide
    {
        static readonly string[] Openers={"新出炉的面包真香，你的手艺真好！","巡夜辛苦了。要注意安全，我说到做到。","你调的蓝色好美，像海面上的月光。"};
        static readonly string[] Style={"热心 · 爱分享","沉稳 · 重承诺","细腻 · 爱色彩"};
        static readonly uint[] Card={0xfab66b,0x93d1d1,0xc3b3db};
        void Portrait(int i,int x,int y,int sz)
        {
            Shape(x,y,sz,sz,ink,6);
            Shape(x+3,y+3,sz-6,sz-6,Card[i],5);
            Spark(x+17,y+21,5,light,.8f);Spark(x+sz-16,y+sz-38,4,light,.8f);
            g.Pic("face"+(i+1),x+4,y+4,sz-8,sz-8);
        }
        void Say(string line)
        {
            response=line;lastLine="";source="";note="";Save();
        }
        void Conversation()
        {
            int i=who;
            var f=s.folk[i];var q=f.job;
            // 居民对话保留人物附近的天空和屋顶。
            Panel(91,132,970,490);
            Portrait(i,119,164,166);
            Mid(Names[i],114,340,176,35,25);
            Mid(Jobs[i]+"  /  "+f.Bond,110,377,183,27,17,teal);
            Mid(Style[i],112,407,178,28,16,dim,false);
            Icon("heart",147,448,27);
            T(f.affinity+" / 50",183,445,100,30,19,red,0,true);
            Shape(130,483,143,12,0xd79963,3);Box(132,485,139*f.affinity/50f,8,red);
            if(Button(126,518,150,40,"往来记录",false,"book")){Open(Page.Memories);return;}
            if(Button(126,565,150,35,"告别",false,null,16)){Close();return;}
            Box(306,157,2,438,tan);
            T("今日 · "+s.Topic(i),332,153,311,35,22,ink,0,true);
            T(note,600,154,270,33,16,red,2,true);
            if(Button(989,151,43,35,"×",false,null,22)){Close();return;}
            Shape(328,199,704,139,light);
            if(lastLine!="")T("我   "+Short(lastLine,33),347,205,668,28,16,dim);
            if(pending)
            {
                Mid(Names[i]+"在想"+new string('·',1+(int)(waiting*2)%3),347,236,660,51,21,teal);
                Mid("等待 "+(int)waiting+" 秒    ·    首次载入本机模型可能较慢",347,286,660,30,15,dim,false);
            }else{
                T(response,347,lastLine!=""?235:206,666,lastLine!=""?76:99,18,ink,0,false,true);
                T(source!=""?source:Mode(brain.mode),345,311,664,22,13,dim,2);
            }
            if(pending)
            {
                if(Button(333,356,195,40,"本次用离线回答"))
                {
                    CancelRequest();
                    response=s.Respond(i,lastLine,null,out int n,out bool offered);
                    source="离线回应";note=(n>0?"+":"")+n+(offered?" · 新委托":"");Save();
                }
                if(Button(543,356,125,40,"取消等待")){CancelRequest();draftLine=lastLine;lastLine="";source="已取消";}
                return;
            }
            var deliver=s.ToDeliver(i);
            Shape(328,350,704,61,0xf4d9a1);
            if(deliver!=null)
            {
                Icon("item"+deliver.crop,339,364,31);
                T(Names[deliver.giver]+"的委托   "+deliver.title+"  ·  "+deliver.Goods,383,352,459,54,17,ink,0,true);
                if(Button(845,360,174,40,"交付  +"+deliver.Price+" 金",true)){Say(s.Deliver(i));Play("chime");return;}
            }
            else if(q==null)
            {
                bool gave=f.giftDay==s.day;
                T(gave?"今日已经送过礼":("送礼  ·  偏爱"+Food[Likes[i]]),343,355,198,45,17,dim,0,true);
                for(int c=0;c<3;c++)
                {
                    if(Button(542+c*161,360,151,40,Food[c]+" ×"+s.stock[c],false,"item"+c,16,!gave&&s.stock[c]>0))
                    {Say(s.Gift(i,c));Play("pick");return;}
                }
            }
            else if(!q.accepted)
            {
                T((q.generated?"即兴委托":"话题委托")+"   "+q.title,344,352,425,28,17,teal,0,true);
                T("交给"+Names[q.recipient]+"   "+q.Goods+"   /   "+q.Price+" 金 · 好感 +6",344,379,419,27,15);
                if(Button(780,360,110,40,"婉拒")){
                    f.job=null;Say("好呀，这次就不麻烦你了。");return;
                }
                if(Button(902,360,119,40,"接下委托",true)){
                    q.accepted=true;f.Note("农夫接下「"+q.title+"」",s.day);
                    Say("说好啦！把"+q.Goods+"交给"+Names[q.recipient]+"就行。手账里也有记录。");Play("chime");return;
                }
            }
            else if(q.delivered && s.day>=q.due){
                T("回礼备好了    ·    "+Keepsakes[i],345,353,469,53,18,teal,0,true);
                if(Button(838,360,180,40,"收下回礼",true,"bell")){Say(s.Collect(i));Play("chime");return;}
            }
            else T("「"+q.title+"」    "+Progress(q),345,354,665,49,17,teal,0,true);
            if(Button(330,425,161,39,"聊聊喜好",false,null,16)){Send(Openers[i]);return;}
            if(Button(503,425,245,39,"问问"+s.Topic(i),false,null,16)){Send("今天的"+s.Topic(i)+"准备得怎么样？有我能帮忙的地方吗？");return;}
            if(Button(760,425,269,39,"还记得我说过什么吗？",false,null,16)){Send("还记得我上次说过什么吗？");return;}
            T(f.affinity<Threshold?"好感达到 8 后，聊到今天的计划就有机会收到委托。":
                q!=null?"可以继续聊天，未完成的委托会留在手账里。":f.rewardDay==s.day?"今天已收到回礼，明天再来聊聊吧。":"已经熟悉了。问问今天的计划，或者让对方说说需要什么。",331,474,689,34,16,dim);
            Shape(329,516,563,53,dim);
            draftLine=g.Edit("talk",draftLine,332,519,557,47,120);
            if(Button(904,517,125,49,"发送",true)){Send(draftLine);return;}
            T("输入你想说的话，按回车发送",333,571,494,28,14,dim);
            T(draftLine.Length+" / 120",793,571,92,28,14,dim,2);
        }

        void Journal()
        {
            if(!Window("海岛手账","book",124,54,904,540))return;
            T("信物   "+Badges()+" / 3      已交付   "+s.tasks+" 份",525,66,409,43,17,teal,2,true);
            for(int i=0;i<3;i++)
            {
                int y=133+i*123;
                var f=s.folk[i];var q=f.job;
                Shape(151,y,850,113,i==1?0xffe6b5:light,6);
                Portrait(i,163,y+10,92);
                T(Names[i]+"  ·  "+Jobs[i],272,y+9,232,30,19,ink,0,true);
                Icon("heart",271,y+46,22);T(f.affinity+"   "+f.Bond,302,y+39,143,34,16,red,0,true);
                T("偏爱"+Food[Likes[i]],273,y+72,156,31,16,dim);
                T(q==null?"今日  /  "+s.Topic(i):q.title+(q.generated?"  ·  即兴":""),455,y+10,390,31,18,teal,0,true);
                T(q==null?(f.affinity<8?"送礼或谈心，好感达到 8 可接委托":f.rewardDay==s.day?"今天已回访":"聊聊今天的计划，试试主动帮忙"):Progress(q),455,y+42,397,30,16);
                T(f.completed>0?Keepsakes[i]+" · "+Benefits[i]:"待收集  /  "+Keepsakes[i],455,y+72,390,26,15,dim);
                if(Button(856,y+14,127,39,"去找"+Names[i],true,null,16)){Close();Approach(i);return;}
                if(Button(856,y+61,127,36,"往来记录",false,null,15)){who=i;Open(Page.Memories);return;}
            }
            T("背包",156,512,73,53,19,ink,0,true);
            for(int c=0;c<3;c++){
                Icon("item"+c,225+c*159,522,32);
                T(Food[c]+" ×"+s.stock[c],269+c*159,514,106,47,17);
            }
            if(Button(746,520,247,41,"保存进度并返回",true)){Close();Toast(saveFailed?"存档写入失败":"进度已保存");}
        }

        void Memories()
        {
            int i=who;var f=s.folk[i];
            if(!Window(Names[i]+"的往来记录","book",156,48,840,552))return;
            T(Traits[i],184,121,773,35,17,teal,0,true);
            T("最近的谈话",186,164,593,30,18,dim,0,true);
            Shape(182,200,788,186,light);
            int k=Math.Max(0,f.chat.Count-6);
            if(f.chat.Count==0)Mid("还没有聊过天",190,211,763,155,17,dim,false);
            else for(int j=k;j<f.chat.Count;j++) T(Short(f.chat[j],44),196,206+(j-k)*29,760,28,16,j%2==0?teal:ink);
            T("亲历的事情",186,397,593,29,18,dim,0,true);
            for(int j=0;j<Math.Min(3,f.notes.Count);j++)T(f.notes[f.notes.Count-j-1],186,430+j*28,750,28,16);
            if(f.notes.Count==0)T("还没有共同的经历",186,432,730,35,16,dim);
            if(Button(183,536,141,40,"回到手账"))Open(Page.Book);
            if(Button(764,535,203,42,"去找"+Names[i],true)){Close();Approach(i);}
        }

        void Market()
        {
            if(!Window("海湾集市","coin",149,76,854,491))return;
            T("余额   "+s.coins+" 金",657,88,263,42,19,teal,2,true);
            T("选好种子再回田里，点空地播种。卖掉的收成不能再送给居民。",182,147,790,40,17,dim);
            for(int c=0;c<3;c++)
            {
                int y=198+94*c;
                Shape(179,y,794,82,light);
                Icon("item"+c,199,y+14,53);
                T(Food[c],272,y+6,194,41,20,ink,0,true);
                T("浇水 "+Days[c]+" 天成熟",273,y+43,193,29,16,dim);
                T("种子  "+s.seeds[c],451,y+8,126,33,17);
                T("收成  "+s.stock[c],451,y+41,126,33,17);
                if(Button(577,y+19,178,43,"买种子   "+s.BuyCost(c)+" 金",true,null,17,s.coins>=s.BuyCost(c)))
                {note=s.Trade(c,true);s.selected=c;Save();Play("pick");}
                if(Button(769,y+19,181,43,"卖收成   "+s.SellPrice(c)+" 金",false,null,17,s.stock[c]>0))
                {note=s.Trade(c,false);Save();Play("pick");}
            }
            T(note==""?"每次交易一份":note,185,493,474,41,17,teal,0,true);
            if(Button(775,494,189,42,"回到农场",true))Close();
        }
        void Sunset()
        {
            if(!Window("休息到明早","moon",286,169,580,310))return;
            int growing=0,dry=0;
            foreach(var b in s.beds) if(b.crop!=-1 && !b.Ready){if(b.wet)growing++;else dry++;}
            T("今晚有 "+growing+" 株作物会生长。",320,249,520,39,20,teal,0,true);
            T(dry>0?"还有 "+dry+" 株缺水，今晚会暂停生长。":"已经成熟的作物可以留到明早再收。",320,295,515,32,17,dry>0?red:ink);
            T("委托会保留，明天又是送礼的好日子。",320,333,510,30,17,dim);
            if(Button(324,397,225,47,"再待一会"))Close();
            if(Button(575,397,251,47,"睡到第 "+(s.day+1)+" 天",true,"moon"))Rest();
        }
    }
}
