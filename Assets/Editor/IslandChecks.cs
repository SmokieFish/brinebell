using System;
using System.Reflection;
using UnityEngine;

namespace Brinebell
{
    // 构建时使用全新的临时岛屿。无网络请求，不碰玩家存档。
    public static class IslandChecks
    {
        static int passed;

        static void Check(bool ok, string description)
        {
            if (!ok) throw new Exception("潮铃农场测试未通过 · " + description);
            ++passed;
        }

        public static string Run()
        {
            RunCore();
            SaveData();
            WireFormat();
            return "潮铃农场 · " + passed + " 项回归检查全部通过";
        }

        // 这些测试可以通过 Unity 自带的 Mono 独立执行。
        static int RunCore()
        {
            passed = 0;
            Farming();
            Trading();
            WitnessesAndGifts();
            Conversation();
            GeneratedErrands();
            Deliveries();
            Settings();
            return passed;
        }

        static void Farming()
        {
            var s = Island.NewGame();
            Check(s.IsValid() && s.day == 1 && s.HasHarvest, "第一天即可收成");
            int empty = Array.FindIndex(s.beds, b => b.crop == -1);
            Check(empty >= 0, "新农场留有空地");
            s.seeds[0] = 0;
            s.FieldAction(empty, out var effect);
            Check(effect == "" && s.sown == 0 && s.beds[empty].crop == -1, "没有种子不播种");

            for (int c = 0; c < 3; c++)
            {
                s = Island.NewGame();
                s.selected = c;
                string crop = Island.Food[c];
                int seeds = s.seeds[c], stock = s.stock[c];
                s.FieldAction(empty, out effect);
                var b = s.beds[empty];
                Check(effect == "seed" && s.seeds[c] == seeds - 1 && b.crop == c && s.sown == 1, crop + "播种扣一袋种子");
                s.Sleep();
                Check(s.day == 2 && s.hourMinute == 420 && b.age == 0 && !b.wet, crop + "旱地过夜停长");
                s.FieldAction(empty, out effect);
                Check(effect == "water" && b.wet && b.age == 0, crop + "浇水");
                s.FieldAction(empty, out effect);
                Check(effect == "" && b.wet && b.age == 0, crop + "当天重复浇水不叠加");
                s.Sleep();
                Check(s.day == 3 && s.rain && b.wet && b.age == 1, crop + "雨天自动浇水");
                int days = new[] {2, 3, 4}[c];
                for (int age = 1; age < days; age++)
                {
                    if (!b.wet) s.FieldAction(empty, out effect);
                    Check(b.age == age && !b.Ready, crop + "未提前成熟，第" + age + "天");
                    s.Sleep();
                }
                Check(b.Ready && b.age == days, crop + "按生长周期成熟");
                s.Sleep();
                Check(b.Ready && b.age == days, crop + "成熟后保留到次日");
                s.FieldAction(empty, out effect);
                Check(effect == "pick" && s.harvested == 1 && s.stock[c] == stock + 1, crop + "入库");
                Check(s.beds[empty].crop == -1 && s.beds[empty].age == 0 && !s.beds[empty].wet, crop + "收获后还原空地");
            }

            s = Island.NewGame();
            string topic = s.Topic(2);
            s.Sleep();
            Check(s.Topic(2) != topic, "居民计划随日期变化");
            s.Sleep();
            s.FieldAction(empty, out effect);
            Check(effect == "seed" && s.beds[empty].wet, "雨天播种即时浇水");
            s.Sleep();
            Check(s.Topic(2) == topic && s.beds[empty].age == 1, "计划轮换与雨天生长");
        }

        static void Trading()
        {
            var s = Island.NewGame();
            int money = s.coins, seeds = s.seeds[1];
            s.Trade(1, true);
            Check(s.coins == money - 8 && s.seeds[1] == seeds + 1, "集市买一袋金麦");
            s.Trade(1, false);
            Check(s.stock[1] == 0 && s.sales == 1 && s.coins == money - 8 + 23, "出售收成与种子分别记账");
            s.Trade(1, false);
            Check(s.stock[1] == 0 && s.sales == 1 && s.coins == money + 15, "空背包不能重复出售");
            s.coins = 0;
            s.Trade(1, true);
            Check(s.coins == 0 && s.seeds[1] == seeds + 1, "金币不足不购入");
            Array.Clear(s.seeds, 0, 3);
            Array.Clear(s.stock, 0, 3);
            s.Sleep();
            Check(s.seeds[0] == 3, "资源耗尽可恢复耕作");
        }

        static void WitnessesAndGifts()
        {
            var s = Island.NewGame();
            var baker = s.folk[0];
            s.Witness(0, 0, "pick");
            Check(baker.notes.Count == 0 && baker.affinity == 4, "目击非偏好作物没有额外加成");
            s.Witness(0, 1, "pick");
            s.Witness(0, 1, "pick");
            Check(baker.affinity == 5 && baker.notes.Count == 1 && s.Greeting(0).Contains("金麦"), "偏好收成每日目击一次");
            s.Witness(0, 2, "water");
            s.Witness(0, 1, "water");
            Check(baker.affinity == 6 && baker.notes.Count == 2 && s.Context(0).Contains("蓝莓"), "浇水见闻独立限次并进入模型上下文");
            Check(s.folk[1].notes.Count == 0 && s.folk[1].affinity == 4, "未目击者没有同步记忆");
            s.Sleep();
            s.Witness(0, 2, "water");
            Check(baker.affinity == 7 && baker.notes.Count == 3, "新一天可再次目击");
            for (int j = 0; j < 11; j++) baker.Note("记录" + j, s.day);
            Check(baker.notes.Count == 10 && baker.notes[0].EndsWith("记录1"), "只保留最新十条见闻");

            s = Island.NewGame();
            var keeper = s.folk[1];
            s.stock[0] = 0;
            s.Gift(1, 0);
            Check(keeper.giftDay == 0 && keeper.affinity == 4, "缺货不占用送礼机会");
            s.stock[0] = 2;
            s.Gift(1, 0);
            Check(keeper.affinity == 8 && s.CanOffer(1) && keeper.intent == "farm", "偏好礼物可解锁委托并影响行动");
            s.Gift(1, 0);
            Check(keeper.affinity == 8 && s.stock[0] == 1, "每日只收一份礼物");
            s.Sleep();
            s.Gift(1, 2);
            Check(keeper.affinity == 9 && s.stock[2] == 0, "隔日可送普通礼物");
            Check(keeper.Adjust(100) == 41 && keeper.affinity == 50 && keeper.Bond == "知己", "好感上限与关系称谓");
            Check(keeper.Adjust(-100) == -50 && keeper.affinity == 0 && !s.CanOffer(1), "好感下限与委托资格");
        }

        static void Conversation()
        {
            var s = Island.NewGame();
            s.Respond(2, "这颜色真漂亮", null, out var delta, out var offered);
            Check(delta == 3 && !offered && s.folk[2].intent == "market", "染布匠喜欢聊色彩");
            s.Respond(0, "这颜色真漂亮", null, out delta, out offered);
            Check(delta == 0 && !offered, "相同一句话随性格改变效果");
            s.Respond(2, "这颜色真漂亮", null, out delta, out offered);
            Check(delta == 0, "复读不刷好感");
            s.Respond(2, "真有灵感", null, out delta, out offered);
            Check(delta == 2 && s.folk[2].credit == 5, "单日对话加成封顶");
            s.Respond(2, "我喜欢月亮", null, out delta, out offered);
            Check(delta == 0, "封顶后仍能正常聊天");
            string reply = s.Respond(2, "记得我说什么吗", null, out delta, out offered);
            Check(reply.Contains("喜欢月亮") && s.folk[2].chat.Count == 8, "本地回忆与四轮对话窗口");
            s.Sleep();
            s.Respond(2, "蓝色像海", null, out delta, out offered);
            Check(delta == 3 && s.folk[2].credit == 3, "次日恢复对话加成");
            s.Respond(2, "笨蛋，能帮个忙吗", new Thought { warmth = 999 }, out delta, out offered);
            Check(delta == -3 && !offered && s.folk[2].intent == "pier", "辱骂优先于模型正向评分和委托");
        }

        static void GeneratedErrands()
        {
            var s = Island.NewGame();
            var f = s.folk[0];
            var model = new Thought {
                reply = "能给我带两份蓝莓吗？", warmth = 99, intent = "market",
                memory = "农夫想尝新口味。", questTitle = "蓝莓夹心酥", crop = 2, amount = 2
            };
            s.Respond(0, "我想尝尝新口味", model, out var delta, out var offered);
            Check(!offered && f.job == null && delta == 3, "模型不能越过好感门槛或单轮上限");
            Check(f.intent == "market" && s.Context(0).Contains(model.memory), "模型行动和记忆进入下一轮");
            f.Adjust(1);
            foreach (var bad in new[] {
                new Thought { questTitle = "非法作物", crop = -1, amount = 1 },
                new Thought { questTitle = "非法作物", crop = 3, amount = 1 },
                new Thought { questTitle = "负数", amount = -1 },
                new Thought { questTitle = "空单", amount = 0 },
                new Thought { questTitle = "超量", amount = int.MaxValue },
                new Thought { questTitle = "   ", amount = 1 }
            })
            {
                s.Respond(0, "岛上的风", bad, out delta, out offered);
                Check(!offered && f.job == null, "拒绝非法提案 " + bad.questTitle + "/" + bad.crop);
            }
            string answer = s.Respond(0, "给我推荐一道新品吧", model, out delta, out offered);
            var q = f.job;
            Check(offered && q != null && q.generated && !q.accepted && answer == model.reply, "无关键词时模型可独立提议");
            Check(q.title == model.questTitle && q.crop == 2 && q.amount == 2 && q.recipient == 0, "模型单的标题、品种、数量与收件人");
            s.Respond(0, "再聊聊面包", model, out delta, out offered);
            Check(!offered && f.job == q, "不覆盖现有委托");
            q.accepted = true;
            s.Deliver(0);
            Check(!q.delivered && s.stock[2] == 1 && s.tasks == 0, "库存不足不部分扣除");
            s.stock[2]++;
            s.Deliver(0);
            Check(q.delivered && s.stock[2] == 0 && s.tasks == 1 && q.Price == 86, "模型交付按受控数量和单价结算");
        }

        static void Deliveries()
        {
            for (int i = 0; i < 3; i++)
            {
                var s = Island.NewGame();
                var f = s.folk[i];
                int c = Island.Likes[i];
                string name = Island.Names[i];
                s.Respond(i, s.Topic(i), null, out _, out var offered);
                Check(!offered && f.job == null, name + "未熟识时不能靠话题接单");
                s.Gift(i, c);
                s.Respond(i, "说说" + s.Topic(i), null, out _, out offered);
                var q = f.job;
                Check(offered && q != null && !q.generated && q.giver == i && q.crop == c, name + "今日话题触发委托");
                int recipient = i == 1 ? 2 : i;
                Check(q.recipient == recipient, name + (recipient == i ? "本人收货" : "转交给织夏"));
                s.stock[c] = 2;
                s.Deliver(recipient);
                Check(!q.delivered && s.stock[c] == 2 && s.tasks == 0, name + "需主动确认接单");
                q.accepted = true;
                s.Deliver((recipient + 1) % 3);
                Check(!q.delivered && s.ToDeliver(recipient) == q, name + "不能交错人");
                int money = s.coins, affinity = f.affinity, seeds = s.seeds[c];
                s.Deliver(recipient);
                Check(q.delivered && q.due == 3 && s.coins == money + q.Price && s.stock[c] == 1, name + "交付扣货并记录回访日");
                Check(f.affinity == affinity + 6 && s.tasks == 1 && !s.CanOffer(i), name + "完成好感与委托锁定");
                if (recipient != i) Check(s.folk[recipient].affinity == 6 && s.folk[recipient].notes.Count == 1, "跑腿收件人也记住玩家");
                s.Deliver(recipient);
                Check(s.coins == money + q.Price && s.stock[c] == 1 && s.tasks == 1, name + "同一单不重复结算");
                s.Sleep();
                s.Collect(i);
                Check(f.completed == 0 && s.seeds[c] == seeds && f.job == q, name + "回访未到期不发奖");
                s.Sleep();
                s.Collect(i);
                Check(f.completed == 1 && f.job == null && s.seeds[c] == seeds + 3 && !s.CanOffer(i), name + "回礼与当日冷却");
                s.Collect(i);
                Check(f.completed == 1 && s.seeds[c] == seeds + 3, name + "同一份回礼无法重领");
                s.Sleep();
                Check(s.CanOffer(i), name + "次日能再次接单");
                if (i == 0) Check(s.seeds[1] == seeds + 4, "面包师每天多送一袋金麦");
                if (i == 1) Check(s.BuyCost(0) == 3 && s.BuyCost(2) == 10, "守塔人永久购种折扣");
                if (i == 2) Check(s.SellPrice(0) == 18 && s.SellPrice(2) == 40, "染布匠永久售价加成");
            }
        }

        static void Settings()
        {
            Check(Mind.Validate(new BrainSettings()) == null, "本机 Ollama 默认配置");
            var cfg = new BrainSettings {mode = 2, url = "https://example.org/v1/chat/completions"};
            Check(Mind.Validate(cfg) == null, "兼容服务完整路径");
            cfg.url = "http://localhost:8000/v1";
            Check(Mind.Validate(cfg) == null, "本机兼容服务");
            cfg.url = "http://example.org/v1";
            Check(Mind.Validate(cfg) != null, "拒绝远程明文传输");
            cfg.url = "https://example.org/v1?token=test";
            Check(Mind.Validate(cfg) != null, "拒绝地址中的凭证参数");
            cfg.url = "https://example.org/v1";
            cfg.key = "bad\r\nheader";
            Check(Mind.Validate(cfg) != null, "拒绝密钥中的换行");
            cfg.mode = 1;
            Check(Mind.Validate(cfg) != null, "本机模式不访问远程");
        }

        static Island RoundTrip(Island island)
        {
            var loaded = JsonUtility.FromJson<Island>(JsonUtility.ToJson(island));
            Check(loaded != null && loaded.IsValid(), "JSON 岛屿存档往返有效");
            return loaded;
        }

        static void SaveData()
        {
            var s = RoundTrip(Island.NewGame());
            Check(Array.TrueForAll(s.folk, f => f.job == null), "空委托存档读回无伪任务");
            int empty = Array.FindIndex(s.beds, b => b.crop == -1);
            s.FieldAction(empty, out _);
            s.FieldAction(empty, out _);
            s.folk[1].Adjust(4);
            s.Respond(1, "夜航补给有什么打算", null, out _, out _);
            s.folk[1].job.accepted = true;
            s.Deliver(2);
            s.Gift(2, 2);
            s.Respond(2, "海水今天是什么颜色", new Thought {
                reply = "像浸透了蓝莓。", memory = "农夫问起海水。", questTitle = "潮汐色样", amount = 3, crop = 2
            }, out _, out _);
            var copy = RoundTrip(s);
            Check(copy.beds[empty].wet && copy.seeds[0] == s.seeds[0] && copy.tasks == 1 && copy.coins == s.coins, "种植与交付账目往返");
            Check(copy.folk[0].job == null && copy.folk[1].job.delivered && copy.folk[1].job.due == 3, "空委托与已交付单并存");
            Check(copy.folk[2].job.generated && !copy.folk[2].job.accepted && copy.folk[2].job.amount == 3, "待确认模型委托往返");
            Check(copy.folk[2].chat.Count == 2 && copy.folk[2].notes.Count == 2 && copy.Context(2).Contains("农夫问起海水"), "聊天、见闻和记忆往返");
            copy.Sleep();
            copy.Sleep();
            copy.Collect(1);
            Check(copy.BuyCost(1) == 6 && copy.folk[1].completed == 1, "重新加载后仍能按期回访");
            copy.folk[2].job.crop = 3;
            Check(!copy.IsValid(), "存档拒绝越界委托");
            s.folk[1].chat[0] = "";
            Check(!s.IsValid(), "存档拒绝无法回忆的损坏对话");
            s.folk[1].chat[0] = "农夫：夜航补给有什么打算";
            s.stock[0] = -1;
            Check(!s.IsValid(), "存档拒绝负库存");
            const string token = "dummy-private-test-value";
            var cfg = new BrainSettings {mode = 2, url = "https://example.org/v1", model = "test", key = token};
            string json = JsonUtility.ToJson(cfg);
            var read = JsonUtility.FromJson<BrainSettings>(json);
            Check(!json.Contains(token) && !json.Contains("\"key\"") && string.IsNullOrEmpty(read.key), "密钥不写入配置");
            Check(read.model == cfg.model && read.url == cfg.url && read.mode == 2, "保留非敏感连接选项");
            var old=Island.NewGame();
            old.Respond(1,"我叫木槿",null,out _,out _);
            old.Respond(1,"我喜欢热牛奶",null,out _,out _);
            for(int j=0;j<6;j++)old.Respond(1,"海风很暖。",null,out _,out _);
            old=RoundTrip(old);
            Check(old.Context(1).Contains("木槿") && old.Context(1).Contains("热牛奶"),"近期对话滚动后仍保留个人介绍");
            Check(!old.Context(0).Contains("热牛奶"),"未参与谈话的角色不知道个人偏好");
            Check(old.Respond(1,"你还记得我叫什么吗？",null,out _,out _).Contains("木槿"),"跨存档的名字回忆");
            old.Respond(0,"晚安",new Thought{reply="好梦！",memory="「麦冬说」我想烤面包。"},out _,out _);
            Check(old.folk[0].recollection=="农夫说：晚安","丢弃错记说话人的模型摘要");
        }

        // 对真实的两种协议解析入口放入本地响应样本。避免为测试公开网络层内部 API。
        static void WireFormat()
        {
            var method = typeof(Mind).GetMethod("Decode", BindingFlags.Static | BindingFlags.NonPublic);
            if (method == null) throw new Exception("未找到模型响应解析入口");
            var sample = new Thought {reply = "这是蓝莓的颜色。", warmth = 100, memory = new string('蓝', 72),
                intent = "pier", questTitle = "染坊的新布", crop = 2, amount = 2};
            string content = JsonUtility.ToJson(sample).Replace("\"", "\\\"");
            string ollama = "{\"message\":{\"content\":\"" + content + "\"}}";
            var t = (Thought)method.Invoke(null, new object[] {ollama, true});
            Check(t != null && t.reply == sample.reply && t.intent == "pier" && t.amount == 2, "本机模型协议解析");
            Check(t.warmth == 3 && t.memory.Length <= 35, "模型数值与记忆长度限制");
            sample.intent = "unknown";
            sample.crop = 999;
            sample.warmth = -999;
            content = JsonUtility.ToJson(sample).Replace("\"", "\\\"");
            string compatible = "{\"choices\":[{\"message\":{\"content\":\"<think>...</think>\u0060\u0060\u0060json" + content + "\u0060\u0060\u0060\"}}]}";
            t = (Thought)method.Invoke(null, new object[] {compatible, false});
            Check(t != null && t.reply == sample.reply && t.warmth == -3, "兼容协议可解析带代码块的正文");
            Check(t.intent == "idle" && t.amount == 0 && t.questTitle == "", "未知行动和越界委托清空");
            Check(method.Invoke(null, new object[] {"{\"choices\":[]}", false}) == null, "空回答交给离线逻辑处理");
        }
    }
}
