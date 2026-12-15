using System;
using static Brinebell.Island;

namespace Brinebell
{
    public partial class Tide
    {
        void Settings()
        {
            if(!Window("对话与设置","gear",169,41,814,562))return;
            for(int j=0;j<3;j++)
            {
                if(Button(199+254*j,122,243,43,Mode(j),draft.mode==j,null,17,!testing)&&j!=draft.mode)
                {
                    draft=j==2?new BrainSettings{mode=2,url="https://api.openai.com/v1",model="",key="",ambient=false}:new BrainSettings{mode=j,key=""};
                    configMessage="";g.Focus("");
                }
            }
            if(draft.mode!=0)
            {
                T("服务地址",204,188,123,36,17,ink,0,true);
                T("模型名称",204,241,123,36,17,ink,0,true);
                string url=Entry("address",draft.url,338,187,610,38,512);
                if(url!=draft.url){draft.key="";draft.url=url;configMessage="地址已变更，请重新填写密钥。";}
                draft.model=Entry("model",draft.model,338,239,610,38,160);
                if(draft.mode==2){
                    T("API Key",204,293,124,36,17,ink,0,true);
                    draft.key=Entry("secret",draft.key,338,291,610,38,512,true);
                    T("密钥只在本次游戏中使用。发言、近期对话与角色记忆会送到所填服务。",203,338,749,32,15,red);
                }else{
                    T("本机模型通过 Ollama 对话，无需密钥。首次加载可能需要一点时间。",204,287,742,37,16,dim);
                    T("连接失败时会自动使用离线回应。",204,327,710,35,16,dim);
                }
                if(Button(199,382,156,40,testing?"停止测试":"测试连接")){
                    if(testing){CancelRequest();configMessage="已停止测试";}else TestBrain();
                }
                T(Short(configMessage,35),370,374,582,57,15,teal,0,true,true);
            }
            else{
                T("离线对话",207,193,680,38,21,teal,0,true);
                T("居民会使用各自的性格与话题规则回应。送礼、目击行为、好感、委托、回访和存档都可以照常进行。",207,236,714,85,18,ink,0,false,true);
                T("切换到模型模式后，可以让居民理解自由输入、决定去向并提出新的委托。",207,328,717,71,17,dim,0,false,true);
            }
            Box(199,442,751,2,tan);
            if(Button(199,463,163,40,"音乐  "+(s.music?"开":"关"),s.music)){
                s.music=!s.music;g.Music(s.music);
            }
            if(Button(375,463,163,40,"音效  "+(s.sound?"开":"关"),s.sound))s.sound=!s.sound;
            if(draft.mode!=0 && Button(551,463,222,40,"目击时调用模型  "+(draft.ambient?"开":"关"),draft.ambient,null,16,!testing))
                draft.ambient=!draft.ambient;
            if(draft.mode!=0 && Hover(551,463,222,40))Tooltip("每位居民每天最多主动调用一次",661,461);
            if(Button(786,463,163,40,"玩法指南")){Open(Page.Guide);return;}
            if(Button(199,529,212,44,"保存并退出游戏")){Save();if(!saveFailed)g.Quit();else configMessage="无法保存，未退出。";}
            if(Button(736,529,213,44,"应用设置",true,null,17,!testing))Commit();
        }
        string Entry(string id,string val,int x,int y,int w,int h,int max,bool pw=false)
        {
            Shape(x-2,y-2,w+4,h+4,dim,3);
            return g.Edit(id,val??"",x,y,w,h,max,pw);
        }

        void Help()
        {
            if(!Window("潮铃农场   /   来岛第一天","bell",161,44,830,556))return;
            string[] headings={"照料田地","结识居民","接下委托","收集信物"};
            string[] copy={
                "选中下方的种子，点田地播种、浇水或收获。晴天每天浇一次，雨天自动浇。点击右上角月亮过夜。去黄白条纹摊位买卖。",
                "点击居民，输入想说的话，也可以选现成的话题。附近的居民能看到你的劳动。每人每天可收一份礼物，送所爱能加 4 点好感。",
                "好感满 8 点，聊起对方当天的计划。接单后把指定收成送给任务卡上的人。交货两天后再找委托人，亲手收下回礼。",
                "三件信物分别带来种子、折扣和售卖加成。全部集齐后，点海上的帆船，去码头和朋友们一起过潮灯夜。"
            };
            for(int i=0;i<4;i++){
                int y=125+i*87;
                Shape(187,y,778,79,i%2==0?light:0xffe6b6);
                Icon(new[]{"can","heart","book","bell"}[i],200,y+20,36);
                T(headings[i],246,y+17,112,43,19,teal,0,true);
                T(copy[i],355,y+3,591,72,16,ink,0,false,true);
            }
            T("WASD 移动    E 互动    1–3 选种    B 集市    J 手账    F5 保存    Esc 返回",194,475,770,42,16,dim,1);
            if(Button(192,529,215,42,"对话与设置",false,"gear"))Open(Page.Options);
            if(Button(742,529,214,42,"回到农场",true))Close();
        }
    }
}
