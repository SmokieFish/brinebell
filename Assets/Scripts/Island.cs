using System;
using System.Collections.Generic;

namespace Brinebell
{
    [Serializable] public class Bed
    {
        public int crop = -1, age;
        public bool wet;
        public bool Ready => crop >= 0 && age >= Island.Days[crop];
    }

    [Serializable] public class Errand
    {
        public int giver, recipient, crop, amount, due;
        public bool generated, accepted, delivered;
        public string title;
        public int Price => amount * Island.Price[crop] + 14;
        public string Goods => Island.Food[crop] + " × " + amount;
    }

    [Serializable] public class Resident
    {
        public int affinity = 4, giftDay, harvestDay, waterDay, rewardDay, talked, credit, completed, reactedDay;
        public string recollection = "", comment = "", intent = "", nameNote="", favoriteNote="";
        public List<string> chat = new List<string>(), notes = new List<string>();
        public Errand job;
        public string Bond => affinity >= 35 ? "知己" : affinity >= 18 ? "好友" : affinity >= 8 ? "熟人" : "初识";
        public int Adjust(int delta)
        {
            int before = affinity;
            affinity = Math.Min(50, Math.Max(0, affinity + delta));
            return affinity - before;
        }
        public void Note(string fact, int day)
        {
            notes.Add("第" + day + "天  " + fact);
            if (notes.Count > 10) notes.RemoveAt(0);
        }
    }

    // 存档只包含可验证的游戏数据。模型的输出始终作为建议处理。
    [Serializable] public class Island
    {
        public const int Threshold = 8;
        public static readonly string[] Food = { "蜜薯", "金麦", "蓝莓" };
        public static readonly int[] Days = { 2, 3, 4 }, Price = { 14, 23, 36 }, Cost = { 5, 8, 12 };
        public static readonly string[] Names = { "麦冬", "岑舟", "织夏" };
        public static readonly string[] Jobs = { "面包师", "守塔人", "染布匠" };
        public static readonly string[] Traits = { "爽朗话多，热爱分享，喜欢被夸手艺", "寡言务实，看重守信和安全，讨厌催促", "细腻好奇，偏爱不同寻常的色彩和想象力" };
        public static readonly int[] Likes = { 1, 0, 2 };
        public static readonly string[] Keepsakes = { "海盐脆饼", "引航铜灯", "靛蓝风旗" };
        public static readonly string[] Benefits = { "每天清晨多一袋金麦种子", "集市的每袋种子便宜 2 金", "每份收成多卖 4 金" };
        static readonly string[,] Topics = {
            { "海盐面包", "渡船早餐", "麦香饼干" },
            { "夜航补给", "守塔便当", "雾夜值班" },
            { "靛蓝染布", "海浪纹样", "帆布拓印" }
        };
        static readonly string[,] Stories = {
            { "我在试海盐面包的新配方。刚出炉时，脆壳会噼啪地唱歌呢！", "明早渡船要开了，我想给船工们备份热腾腾的早餐。", "小饼干烤到什么火候会像麦田一样金黄呢？我得再试一炉。" },
            { "今晚有船靠岸。夜航的补给箱还空着，得赶在涨潮前装好。", "今天轮到我准备守塔的便当。要吃得饱，还得腾得出手来掌舵。", "海雾要来了。轮值的人得吃点热的，才熬得住后半夜。" },
            { "我在染一匹靛蓝布。今天的海水比昨晚又深了一点，你发现了吗？", "我想留下海浪的纹样，退潮时的那一线蓝最难调。", "旧帆布洗好了，想用果浆拓印出潮汐的形状。" }
        };
        static readonly string[] Words = { "面包|饼干|烘焙|早餐|配方|烤炉|麦香|海盐", "灯塔|补给|守塔|值班|夜航|海雾|便当|船员", "染|布|纹样|靛蓝|拓印|调色|颜料|果浆" };
        static readonly string[] Kind = { "分享|好吃|香|好手艺|好棒|厉害|一起吃", "守信|约定|安全|准时|放心|辛苦|保证", "颜色|画|美|色彩|漂亮|想象|灵感|蓝色" };
        public int version = 1, day = 1, coins = 48, selected, sown, harvested, sales, tasks, hourMinute = 450;
        public bool rain, music = true, sound = true;
        public int[] seeds = { 6, 5, 4 }, stock = { 1, 1, 1 };
        public Bed[] beds = new Bed[32];
        public Resident[] folk = { new Resident(), new Resident(), new Resident() };
        public float x = 278, y = 138;
        public string Topic(int i) => Topics[i, (day - 1) % 3];
        public string Story(int i) => Stories[i, (day - 1) % 3];
        public int BuyCost(int c) => Cost[c] - (folk[1].completed > 0 ? 2 : 0);
        public int SellPrice(int c) => Price[c] + (folk[2].completed > 0 ? 4 : 0);
        public bool CanOffer(int i) => folk[i].affinity >= Threshold && folk[i].job == null && folk[i].rewardDay != day;
        public bool HasHarvest { get { foreach (var b in beds) if (b.Ready) return true; return false; } }

        public static Island NewGame()
        {
            var s = new Island();
            for (int j = 0; j < s.beds.Length; j++) s.beds[j] = new Bed();
            // 上一任农场主留下的几行作物，让第一天就能体验收成与送礼。
            int[] at = { 0,1,2,8,9,10,5,6,7,13,14,15,16,17,18,24,25,26,22,23,30,31 };
            int[] crop = {1,1,1,1,1,1,2,2,2,2,2,2,0,0,0,0,0,0,1,1,1,1};
            int[] age = {3,3,2,3,2,2,4,4,4,3,3,2,2,2,1,2,1,1,1,1,0,0};
            for (int n = 0; n < at.Length; n++) s.beds[at[n]] = new Bed { crop = crop[n], age = age[n] };
            return s;
        }

        public bool IsValid()
        {
            if (!(x>=0 && x<=576 && y>=0 && y<=324)) return false;
            if (version != 1 || day < 1 || coins < 0 || selected < 0 || selected > 2 || stock?.Length != 3 ||
                seeds?.Length != 3 || folk?.Length != 3 || beds?.Length != 32 || hourMinute < 420 || hourMinute > 1200) return false;
            foreach (var b in beds) if (b == null || b.crop < -1 || b.crop > 2 || b.age < 0 || b.age > 4) return false;
            for (int i=0; i<3; i++)
            {
                var f=folk[i];
                if (f == null || f.chat == null || f.notes == null || f.affinity < 0 || f.affinity > 50 || stock[i]<0 || seeds[i]<0) return false;
                var q=f.job;
                // Unity 可能将内联的 null 引用反序列化为一个字段全空的实例。
                if(q!=null && q.amount==0 && string.IsNullOrEmpty(q.title) && !q.delivered && !q.accepted) f.job=q=null;
                if(f.chat.Count%2!=0 || f.chat.Count>8 || f.chat.Exists(t=>t==null || t.Length<3)) return false;
                if(q!=null && (q.giver!=i || q.recipient<0 || q.recipient>2 || q.crop<0 || q.crop>2 || q.amount<1 || q.amount>3)) return false;
                if(q!=null && (string.IsNullOrEmpty(q.title) || (q.delivered? !q.accepted||q.due<3||q.due>day+2 : q.due!=0)))return false;
            }
            return true;
        }

        public string FieldAction(int k, out string effect)
        {
            var b = beds[k];
            effect = "";
            if (b.crop < 0)
            {
                if (seeds[selected] <= 0) return "这种种子用完了，去集市补货吧";
                seeds[selected]--; b.crop = selected; b.wet = rain; sown++;
                effect = "seed";
                return Food[selected] + (rain ? "已播种 · 雨水已浇透" : "已播种 · 再点一下浇水");
            }
            if (b.Ready)
            {
                int crop = b.crop;
                stock[crop]++; harvested++; beds[k] = new Bed();
                effect = "pick"; return Food[crop] + "  +1";
            }
            if (b.wet) return "今天已浇过，还需 " + (Days[b.crop] - b.age) + " 天";
            b.wet = true;
            effect = "water"; return Food[b.crop] + " · 已浇水";
        }

        public string Witness(int i, int crop, string action)
        {
            var f=folk[i];
            if (action == "pick" && crop==Likes[i] && f.harvestDay!=day)
            {
                f.harvestDay=day; f.comment="看到你收了我喜欢的"+Food[crop]+"，看起来长得真好。";
                f.Note("看见农夫收获"+Food[crop],day);
            }
            else if (action=="water" && f.waterDay!=day)
            {
                f.waterDay=day; f.comment="刚看你给"+Food[crop]+"浇了水，真细心。";
                f.Note("看见农夫照料"+Food[crop],day);
            }
            else return "";
            return f.Adjust(1)>0 ? Names[i]+" +1" : "";
        }

        public string Trade(int c, bool buy)
        {
            if (buy) {
                if (coins < BuyCost(c)) return "金币不足";
                coins -= BuyCost(c); seeds[c]++; return Food[c]+"种子 +1";
            }
            if (stock[c] < 1) return "背包里没有"+Food[c];
            stock[c]--; coins += SellPrice(c); sales++;
            return "售出"+Food[c]+"  +"+SellPrice(c)+" 金";
        }

        public string Gift(int i, int c)
        {
            var f=folk[i];
            if (f.giftDay==day) return "今天已经收过礼物啦，明天再来吧。";
            if (stock[c]<=0) return "暂时没有"+Food[c]+"。";
            stock[c]--; f.giftDay=day;
            int delta=f.Adjust(c==Likes[i]?4:1);
            f.Note("收到农夫送的"+Food[c],day);
            f.comment="你送我的"+Food[c]+"，我可记着呢。";
            if(c==Likes[i]) f.intent="farm";
            return (c!=Likes[i]?"谢谢你带来的"+Food[c]+"。" : new[]{"这金麦闻着就香！来，我带你看看我最喜欢的配方。","烤蜜薯放在衣袋里，夜里巡塔也不怕冷了。多谢。","蓝莓！把浆汁滴进清水里，像一小片深海。谢谢你。"}[i])+"  好感 +"+delta;
        }

        public string Sleep()
        {
            int dry=0,ready=0;
            foreach(var b in beds)
            {
                if(b.crop<0 || b.Ready) continue;
                if(b.wet) { b.age++; if(b.Ready) ready++; }
                else dry++;
            }
            day++; hourMinute=420; rain=day%5==3 || day%7==0;
            foreach(var b in beds) b.wet=rain && !b.Ready && b.crop>=0;
            foreach(var f in folk) { f.credit=0; f.intent=""; f.comment=""; }
            string extra="";
            if(folk[0].completed>0){ seeds[1]++; extra=" · 麦冬送来金麦种子"; }
            if(coins<BuyCost(0) && seeds[0]+seeds[1]+seeds[2]+stock[0]+stock[1]+stock[2]==0)
            {seeds[0]+=3; extra=" · 村里送来三袋蜜薯种子";}
            return "第 "+day+" 天"+(rain?" · 雨水浇透了田地":" · 晴")+" · "+ready+" 株新成熟"+(dry>0?" · "+dry+" 株缺水停长":"")+extra;
        }

        public string Greeting(int i)
        {
            var f=folk[i]; var q=f.job;
            if(q!=null && q.delivered) return day>=q.due?"你来得正好！托你的福，那件东西终于做好了，快来收下吧。":"上回托你的事我还记得。等到第 "+q.due+" 天，再来找我拿回礼吧。";
            if(q!=null) return (q.accepted?"上次说好的":"我正需要")+q.Goods+"，送到"+(q.recipient==i?"我":Names[q.recipient])+"这里就好。";
            return (f.comment!=""?f.comment:f.affinity>=18?"老朋友，正想着你呢。":"")+Story(i);
        }

        static bool Contains(string t,string words)
        {
            foreach(var w in words.Split('|')) if(t.Contains(w))return true;
            return false;
        }
        static bool Rude(string t) => Contains(t,"闭嘴|滚开|废物|蠢货|没用的|讨厌你|白痴|傻瓜|笨蛋|垃圾");
        public string Context(int i)
        {
            var f=folk[i];var q=f.job;
            string state=q==null?"目前没有委托":q.delivered?"物品已交，第"+q.due+"天可回访":(q.accepted?"已接下":"待确认")+q.title+"，需要"+q.Goods+"送给"+Names[q.recipient];
            return $"你叫{Names[i]}，是海岛的{Jobs[i]}，{Traits[i]}，最喜欢{Food[Likes[i]]}。好感{f.affinity}/50，关系{f.Bond}。\n"+
                $"第{day}天 {hourMinute/60}时，{(rain?"雨":"晴")}。你正在忙{Topic(i)}。{Story(i)}\n"+
                $"真实进度：{state}。允许提议委托：{(CanOffer(i)?"是":"否")}。\n"+
                "你看见的事情与收礼记录："+string.Join("；",f.notes)+"\n农夫曾这样介绍自己："+f.nameNote+" "+f.favoriteNote+
                "\n旧记忆，仅供参考："+f.recollection+"\n最近对话（原话优先）："+string.Join(" / ",f.chat);
        }

        public string Respond(int i, string t, Thought thought, out int change, out bool offered)
        {
            var f=folk[i]; bool permit=CanOffer(i);
            bool rude=Rude(t), relevant=Contains(t,Words[i]) || t.Contains(Topic(i));
            bool friendly=Contains(t,Kind[i]), help=Contains(t,"帮|需要|委托|缺什么|搭把手|订单");
            int opinion=thought!=null?Math.Max(-3,Math.Min(3,thought.warmth)):
                friendly?3:help||relevant?2:Contains(t,"你好|谢谢|喜欢|早安|再见|好呀|开心|问好")?1:0;
            if(rude) opinion=-3;
            if(opinion>0) {
                if(f.chat.Contains("农夫："+t)) opinion=0;
                opinion=Math.Min(opinion,Math.Max(0,5-f.credit));
                f.credit+=opinion;
            }
            change=f.Adjust(opinion); f.talked=day;
            string answer=thought?.reply;
            if(string.IsNullOrEmpty(answer))
            {
                if(rude)answer=new[]{"面包不合口味可以直说。这样讲话，我会难过的。","说话留一点分寸。","颜色有冷暖，话也是。今天就到这里吧。"}[i];
                else if(Contains(t,"我叫什么|我的名字|我的姓名") && !string.IsNullOrEmpty(f.nameNote))answer="你当时介绍自己的话，我还记得。「"+f.nameNote+"」";
                else if(Contains(t,"我喜欢什么|我的爱好|我最喜欢") && !string.IsNullOrEmpty(f.favoriteNote))answer="你跟我说过，「"+f.favoriteNote+"」。";
                else if(Contains(t,"记得|记住|上次") && f.chat.Count>1)answer="我记得你上次说，「"+Short(f.chat[f.chat.Count-2].Substring(3),28)+"」。";
                else if(friendly)answer=new[]{"一听你这么说，我都想再烤一炉了！","能这么想就好。有你在，我放心。","你这么一说，我脑海里已经有了新的颜色。"}[i];
                else if(relevant||help) answer=Greeting(i)+(f.affinity<Threshold?"再多聊聊，等熟悉些就拜托你。":"");
                else if(!string.IsNullOrEmpty(f.comment))answer=f.comment;
                else answer=(f.affinity>=18?"来啦，老朋友。":"")+new[]{"炉火正旺！海风把香味吹到你那儿了吗？","风从海上来。今天的潮水比昨天高了半尺。","我捡了一枚贝壳，里面的光像融化的月亮。"}[i];
            }
            f.intent=rude?"pier":thought?.intent ?? (help?"farm":friendly?"market":"idle");
            if(!Contains(t,"？|?|什么|记得|吗")){
                if(Contains(t,"我叫|我的名字是|请叫我"))f.nameNote=Short(t,36);
                if(Contains(t,"我喜欢|我最喜欢|我爱吃|我的爱好"))f.favoriteNote=Short(t,36);
            }
            if(!string.IsNullOrWhiteSpace(thought?.memory)){
                string recall=thought.memory.Replace("「","").Replace("」","");
                f.recollection=recall.StartsWith("农夫")?Short(recall,35):"农夫说："+Short(t,31);
            }
            bool proposal=permit && !string.IsNullOrWhiteSpace(thought?.questTitle) && thought.crop>=0 && thought.crop<3 && thought.amount>=1 && thought.amount<=3;
            offered=CanOffer(i) && opinion>=0 && !rude && (relevant || help || proposal);
            if(!offered && !string.IsNullOrEmpty(thought?.questTitle))
                answer=rude?"刚才的话让我有点不舒服。我们换个话题吧。":Greeting(i);
            if(offered)
            {
                int target=proposal||((day+i)%2==1)?i:(i+1)%3;
                f.job=new Errand{ giver=i, recipient=target, generated=proposal,
                    title=proposal?Short(thought.questTitle,10):Topic(i)+(target==i?"备料":"捎送"),
                    crop=proposal?thought.crop:Likes[i],amount=proposal?thought.amount:1+(f.completed%3)};
                if(!proposal) answer=(target==i?"正想找你搭把手，能给我带来":"能替我把")+f.job.Goods+
                    (target==i?"吗？":"捎给"+Names[target]+"吗？")+"我想用在"+Topic(i)+"上。";
            }
            f.chat.Add("农夫："+t);f.chat.Add(Names[i]+"："+answer);
            if(f.chat.Count>8)f.chat.RemoveRange(0,2);
            return answer;
        }

        public static string Short(string s,int n) => string.IsNullOrEmpty(s)?"":s.Length<=n?s:s.Substring(0,n-1)+"…";

        public Errand ToDeliver(int i)
        {
            foreach(var f in folk) if(f.job!=null && f.job.accepted && !f.job.delivered && f.job.recipient==i && stock[f.job.crop]>=f.job.amount) return f.job;
            return null;
        }
        public string Deliver(int i)
        {
            var q=ToDeliver(i);
            if(q==null)return "还没有凑齐要交付的物品。";
            stock[q.crop]-=q.amount; coins+=q.Price; tasks++;
            var f=folk[q.giver]; int delta=f.Adjust(6); q.delivered=true; q.due=day+2;
            f.Note("农夫完成了「"+q.title+"」",day);
            if(q.giver!=i){ folk[i].Adjust(2); folk[i].Note("替"+Names[q.giver]+"收到了"+q.Goods,day); }
            return "收到了！报酬 "+q.Price+" 金，"+Names[q.giver]+"好感 +"+delta+"。第 "+q.due+" 天起，记得去找"+Names[q.giver]+"拿回礼。";
        }
        public string Collect(int i)
        {
            var f=folk[i]; var q=f.job;
            if(q==null || !q.delivered || day<q.due)return "还没到回访时间。";
            f.job=null; f.completed++; f.rewardDay=day; int c=Likes[i]; seeds[c]+=3;
            f.Note("给农夫送了回礼「"+Keepsakes[i]+"」",day);
            return new[]{"用上次的配方烤的海盐脆饼，第一份留给你！","用这盏铜灯照路。以后赶夜路也放心。","风旗染好了！把这一片海的蓝带回去吧。"}[i]+
                "  "+Food[c]+"种子 +3"+(f.completed==1?"，从此"+Benefits[i]+"。":"。");
        }
    }
}
