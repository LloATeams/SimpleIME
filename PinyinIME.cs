using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeoGwoIME
{
    public class CandidateWord
    {
        public string Text { get; set; } = string.Empty;
        public int Frequency { get; set; }
        public CandidateType Type { get; set; } = CandidateType.Word;

        public CandidateWord(string text, int frequency = 0, CandidateType type = CandidateType.Word)
        {
            Text = text;
            Frequency = frequency;
            Type = type;
        }
    }

    public enum CandidateType
    {
        Word,
        Phrase,
        Symbol,
        English
    }

    public class PinyinIME
    {
        private readonly Dictionary<string, List<CandidateWord>> _dictionary;
        private readonly Dictionary<string, int> _wordFrequency;
        
        private string _composingText = string.Empty;
        private string _pinyinInput = string.Empty;
        private List<CandidateWord> _candidates = new();
        private bool _enabled = true;

        public event EventHandler? CandidatesChanged;
        public event EventHandler? InputChanged;
        public event EventHandler<string>? CommitText;

        public string ComposingText => _composingText;
        public string PinyinInput => _pinyinInput;
        public List<CandidateWord> Candidates => _candidates;
        public bool Enabled
        {
            get => _enabled;
            set
            {
                _enabled = value;
                if (!value) Reset();
            }
        }

        public PinyinIME()
        {
            _dictionary = new Dictionary<string, List<CandidateWord>>();
            _wordFrequency = new Dictionary<string, int>();
            InitializeDictionary();
        }

        private void InitializeDictionary()
        {
            // Common Chinese words dictionary - shortened for brevity
            var commonWords = new Dictionary<string, List<string>>
            {
                {"a", new List<string> {"啊", "阿", "吖", "嗄"}},
                {"ai", new List<string> {"爱", "哎", "矮", "挨", "癌", "艾", "碍"}},
                {"an", new List<string> {"安", "按", "岸", "暗", "案", "俺", "鞍"}},
                {"ang", new List<string> {"昂", "肮", "盎"}},
                {"ao", new List<string> {"奥", "傲", "熬", "凹", "澳", "遨"}},
                {"ba", new List<string> {"把", "吧", "八", "巴", "爸", "拔", "霸", "罢", "芭"}},
                {"bai", new List<string> {"百", "白", "摆", "败", "拜", "柏"}},
                {"ban", new List<string> {"办", "半", "班", "板", "版", "般", "伴", "扮", "颁"}},
                {"bang", new List<string> {"帮", "棒", "邦", "绑", "榜", "磅", "蚌"}},
                {"bao", new List<string> {"报", "保", "包", "宝", "抱", "爆", "薄", "饱", "暴", "豹"}},
                {"bei", new List<string> {"被", "北", "备", "背", "倍", "杯", "贝", "悲", "卑"}},
                {"ben", new List<string> {"本", "奔", "笨", "苯"}},
                {"bi", new List<string> {"比", "必", "笔", "闭", "鼻", "毕", "逼", "碧", "蔽"}},
                {"bian", new List<string> {"边", "变", "便", "编", "遍", "辨", "辩", "贬", "鞭"}},
                {"biao", new List<string> {"表", "标", "彪", "膘", "飙", "镳"}},
                {"bo", new List<string> {"不", "博", "播", "拨", "波", "伯", "玻", "搏", "泊"}},
                {"bu", new List<string> {"不", "步", "部", "布", "补", "捕", "怖", "埔"}},
                {"ca", new List<string> {"擦", "拆", "礤"}},
                {"cai", new List<string> {"才", "采", "菜", "彩", "材", "猜", "踩", "裁"}},
                {"can", new List<string> {"参", "餐", "残", "惭", "灿", "操", "惨"}},
                {"cang", new List<string> {"藏", "仓", "沧", "苍", "舱"}},
                {"cao", new List<string> {"草", "操", "曹", "糙", "槽", "艸"}},
                {"ce", new List<string> {"测", "策", "册", "侧", "厕"}},
                {"cha", new List<string> {"查", "茶", "差", "察", "插", "叉", "茬", "碴"}},
                {"chai", new List<string> {"拆", "柴", "钗", "豺"}},
                {"chan", new List<string> {"产", "单", "颤", "禅", "铲", "蝉", "馋", "缠"}},
                {"chang", new List<string> {"常", "长", "场", "唱", "昌", "尝", "肠", "敞", "畅"}},
                {"chao", new List<string> {"超", "朝", "潮", "炒", "吵", "抄", "巢", "钞"}},
                {"che", new List<string> {"车", "彻", "扯", "撤", "掣"}},
                {"chen", new List<string> {"陈", "沉", "晨", "衬", "辰", "臣", "尘", "忱"}},
                {"cheng", new List<string> {"成", "城", "程", "承", "呈", "诚", "乘", "撑", "澄"}},
                {"chi", new List<string> {"吃", "持", "迟", "赤", "尺", "齿", "斥", "池", "翅", "痴"}},
                {"chong", new List<string> {"重", "冲", "充", "虫", "崇", "宠", "忡"}},
                {"chou", new List<string> {"抽", "愁", "丑", "臭", "仇", "绸", "瞅", "酬"}},
                {"chu", new List<string> {"出", "初", "处", "除", "础", "储", "楚", "厨", "雏"}},
                {"chuan", new List<string> {"传", "川", "船", "穿", "串", "喘", "椽"}},
                {"chuang", new List<string> {"创", "床", "窗", "闯", "疮"}},
                {"chui", new List<string> {"吹", "垂", "炊", "捶", "锤"}},
                {"chun", new List<string> {"春", "纯", "唇", "淳", "蠢", "醇"}},
                {"ci", new List<string> {"次", "此", "词", "辞", "刺", "磁", "慈", "雌", "瓷"}},
                {"cong", new List<string> {"从", "聪", "丛", "匆", "葱", "囱", "淙"}},
                {"cu", new List<string> {"粗", "促", "醋", "簇", "卒"}},
                {"cuan", new List<string> {"窜", "攒", "篡", "蹿", "撺"}},
                {"cui", new List<string> {"脆", "崔", "催", "淬", "翠", "瘁"}},
                {"cun", new List<string> {"村", "存", "寸", "蹲", "忖"}},
                {"cuo", new List<string> {"错", "措", "搓", "挫", "磋", "蹉"}},
                {"da", new List<string> {"大", "打", "达", "答", "搭", "耷", "嗒"}},
                {"dai", new List<string> {"大", "带", "待", "代", "袋", "呆", "逮", "戴"}},
                {"dan", new List<string> {"但", "单", "担", "淡", "胆", "蛋", "旦", "氮", "诞"}},
                {"dang", new List<string> {"当", "党", "档", "挡", "荡", "铛"}},
                {"dao", new List<string> {"到", "道", "导", "倒", "刀", "岛", "捣", "祷"}},
                {"de", new List<string> {"的", "得", "地", "德", "底", "锝"}},
                {"deng", new List<string> {"等", "登", "灯", "邓", "凳", "瞪", "蹬", "噔"}},
                {"di", new List<string> {"地", "第", "的", "提", "低", "底", "滴", "敌", "迪"}},
                {"dian", new List<string> {"点", "电", "店", "典", "殿", "淀", "甸", "垫", "靛"}},
                {"diao", new List<string> {"掉", "调", "吊", "钓", "雕", "刁", "叼", "碉"}},
                {"die", new List<string> {"跌", "爹", "碟", "谍", "叠", "蝶", "迭", "牒"}},
                {"ding", new List<string> {"定", "订", "顶", "钉", "盯", "叮", "锭", "腚"}},
                {"diu", new List<string> {"丢", "铥"}},
                {"dong", new List<string> {"东", "动", "懂", "冬", "洞", "冻", "栋", "咚"}},
                {"dou", new List<string> {"都", "斗", "豆", "逗", "兜", "抖", "陡"}},
                {"du", new List<string> {"都", "度", "读", "独", "毒", "堵", "赌", "杜", "肚"}},
                {"duan", new List<string> {"段", "断", "短", "端", "锻", "缎", "煅"}},
                {"dui", new List<string> {"对", "队", "堆", "兑", "怼"}},
                {"dun", new List<string> {"顿", "吨", "蹲", "盾", "钝", "囤", "炖", "盹"}},
                {"duo", new List<string> {"多", "夺", "朵", "躲", "垛", "跺", "驮"}},
                {"e", new List<string> {"额", "哦", "饿", "恶", "鹅", "俄", "遏", "噩"}},
                {"en", new List<string> {"恩", "嗯"}},
                {"er", new List<string> {"而", "二", "儿", "尔", "耳", "迩", "饵", "洱"}},
                {"fa", new List<string> {"发", "法", "罚", "乏", "伐", "阀", "筏"}},
                {"fan", new List<string> {"反", "范", "饭", "翻", "凡", "烦", "番", "繁", "返"}},
                {"fang", new List<string> {"方", "放", "房", "防", "访", "仿", "芳", "纺", "妨"}},
                {"fei", new List<string> {"非", "飞", "费", "肥", "废", "沸", "啡", "绯", "扉"}},
                {"fen", new List<string> {"分", "份", "粉", "纷", "奋", "愤", "粪", "坟", "芬"}},
                {"feng", new List<string> {"风", "封", "丰", "峰", "锋", "蜂", "疯", "奉", "凤"}},
                {"fo", new List<string> {"佛"}},
                {"fu", new List<string> {"服", "福", "付", "父", "副", "复", "附", "富", "负", "夫"}},
                {"ga", new List<string> {"噶", "嘎", "伽", "尬"}},
                {"gai", new List<string> {"该", "改", "盖", "概", "钙", "芥"}},
                {"gan", new List<string> {"干", "感", "赶", "肝", "甘", "杆", "敢", "赣", "乾"}},
                {"gang", new List<string> {"港", "刚", "钢", "岗", "纲", "杠", "肛", "缸"}},
                {"gao", new List<string> {"高", "告", "搞", "稿", "糕", "膏", "皋", "篙"}},
                {"ge", new List<string> {"个", "各", "歌", "哥", "格", "革", "隔", "戈", "鸽"}},
                {"gei", new List<string> {"给"}},
                {"gen", new List<string> {"根", "跟", "艮"}},
                {"geng", new List<string> {"更", "耕", "梗", "庚", "羹", "哽", "绠"}},
                {"gong", new List<string> {"工", "公", "共", "功", "供", "贡", "攻", "宫", "恭"}},
                {"gou", new List<string> {"够", "狗", "购", "构", "钩", "苟", "垢", "诟"}},
                {"gu", new List<string> {"古", "故", "顾", "姑", "骨", "估", "固", "鼓", "孤"}},
                {"gua", new List<string> {"挂", "刮", "瓜", "寡", "卦", "呱", "栝"}},
                {"guai", new List<string> {"怪", "乖", "拐", "掴"}},
                {"guan", new List<string> {"关", "观", "官", "管", "馆", "惯", "贯", "冠", "罐"}},
                {"guang", new List<string> {"光", "广", "逛", "犷", "胱"}},
                {"gui", new List<string> {"贵", "规", "鬼", "归", "桂", "柜", "硅", "轨", "诡"}},
                {"gun", new List<string> {"滚", "棍", "辊", "磙", "鲧"}},
                {"guo", new List<string> {"过", "国", "果", "锅", "郭", "裹", "聒", "蜾"}},
                {"ha", new List<string> {"哈", "蛤", "呵"}},
                {"hai", new List<string> {"还", "海", "害", "孩", "骸", "咳", "嗨"}},
                {"han", new List<string> {"汉", "含", "喊", "寒", "韩", "旱", "罕", "焊", "函"}},
                {"hang", new List<string> {"行", "航", "杭", "巷", "吭", "绗", "沆"}},
                {"hao", new List<string> {"好", "号", "毫", "豪", "浩", "耗", "皓", "昊", "嚎"}},
                {"he", new List<string> {"和", "何", "合", "河", "呵", "喝", "核", "荷", "赫"}},
                {"hei", new List<string> {"黑", "嘿", "嗨"}},
                {"hen", new List<string> {"很", "恨", "狠", "痕", "哏"}},
                {"heng", new List<string> {"横", "恒", "哼", "亨", "脎"}},
                {"hong", new List<string> {"红", "洪", "宏", "虹", "鸿", "哄", "烘", "讧"}},
                {"hou", new List<string> {"后", "候", "厚", "侯", "喉", "猴", "吼", "候"}},
                {"hu", new List<string> {"户", "护", "胡", "湖", "互", "忽", "呼", "虎", "糊"}},
                {"hua", new List<string> {"化", "话", "华", "花", "划", "画", "滑", "哗", "桦"}},
                {"huai", new List<string> {"坏", "怀", "淮", "槐", "徊", "踝", "坏"}},
                {"huan", new List<string> {"换", "还", "环", "欢", "缓", "幻", "宦", "涣"}},
                {"huang", new List<string> {"黄", "荒", "慌", "皇", "谎", "煌", "凰", "磺", "簧"}},
                {"hui", new List<string> {"会", "回", "汇", "辉", "毁", "灰", "惠", "慧", "悔"}},
                {"hun", new List<string> {"混", "魂", "婚", "浑", "昏", "荤", "阍"}},
                {"huo", new List<string> {"或", "活", "火", "获", "伙", "货", "祸", "霍", "惑"}},
                {"ji", new List<string> {"机", "几", "己", "记", "及", "集", "级", "给", "极", "计"}},
                {"jia", new List<string> {"家", "加", "假", "价", "架", "嘉", "夹", "佳", "嫁"}},
                {"jian", new List<string> {"见", "间", "建", "件", "简", "减", "坚", "监", "兼"}},
                {"jiang", new List<string> {"将", "江", "讲", "奖", "蒋", "疆", "浆", "酱", "僵"}},
                {"jiao", new List<string> {"教", "交", "叫", "较", "角", "脚", "觉", "焦", "郊"}},
                {"jie", new List<string> {"接", "节", "街", "姐", "解", "界", "借", "杰", "洁"}},
                {"jin", new List<string> {"金", "今", "进", "近", "仅", "紧", "尽", "津", "斤"}},
                {"jing", new List<string> {"经", "精", "京", "静", "景", "警", "竟", "井", "竞"}},
                {"jiong", new List<string> {"窘", "炯", "迥", "扃"}},
                {"jiu", new List<string> {"就", "九", "久", "酒", "救", "旧", "究", "纠", "舅"}},
                {"ju", new List<string> {"具", "据", "举", "居", "局", "聚", "菊", "橘", "剧"}},
                {"juan", new List<string> {"卷", "眷", "娟", "捐", "圈"}},
                {"jue", new List<string> {"决", "觉", "绝", "角", "爵", "掘", "诀", "抉", "嚼"}},
                {"jun", new List<string> {"军", "君", "均", "俊", "峻", "菌", "龟", "钧", "骏"}},
                {"ka", new List<string> {"卡", "喀", "咖", "咔", "咯"}},
                {"kai", new List<string> {"开", "凯", "慨", "楷", "揩", "剀"}},
                {"kan", new List<string> {"看", "刊", "砍", "坎", "勘", "侃", "嵌"}},
                {"kang", new List<string> {"康", "抗", "扛", "炕", "慷", "亢", "糠"}},
                {"kao", new List<string> {"考", "靠", "烤", "拷", "栲", "尻"}},
                {"ke", new List<string> {"可", "科", "克", "刻", "客", "课", "颗", "柯", "咳"}},
                {"ken", new List<string> {"肯", "恳", "啃", "垦", "龈"}},
                {"keng", new List<string> {"坑", "吭", "铿"}},
                {"kong", new List<string> {"空", "控", "孔", "恐", "倥"}},
                {"kou", new List<string> {"口", "扣", "抠", "叩", "蔻"}},
                {"ku", new List<string> {"苦", "库", "哭", "酷", "裤", "枯", "窟", "刳"}},
                {"kua", new List<string> {"夸", "跨", "垮", "挎", "胯", "侉"}},
                {"kuai", new List<string> {"快", "块", "会计", "脸", "哙", "浍"}},
                {"kuan", new List<string> {"宽", "款", "髋"}},
                {"kuang", new List<string> {"况", "矿", "框", "狂", "眶", "诓", "邝", "圹"}},
                {"kui", new List<string> {"亏", "愧", "溃", "葵", "魁", "馈", "窥", "匮", "喟"}},
                {"kun", new List<string> {"困", "昆", "坤", "捆", "阃", "髡"}},
                {"kuo", new List<string> {"阔", "括", "扩", "廓", "蛞"}},
                {"la", new List<string> {"拉", "啦", "辣", "腊", "蜡", "垃", "喇", "邋"}},
                {"lai", new List<string> {"来", "赖", "莱", "睐", "癞", "籁", "徕"}},
                {"lan", new List<string> {"兰", "蓝", "烂", "拦", "篮", "懒", "栏", "缆", "滥"}},
                {"lang", new List<string> {"浪", "郎", "朗", "狼", "琅", "榔", "稂", "锒"}},
                {"lao", new List<string> {"老", "劳", "捞", "姥", "牢", "酪", "烙", "耢"}},
                {"le", new List<string> {"了", "乐", "勒", "肋", "仂", "泐"}},
                {"lei", new List<string> {"累", "雷", "泪", "类", "擂", "蕾", "磊", "垒", "嘞"}},
                {"leng", new List<string> {"冷", "棱", "楞", "愣", "塄"}},
                {"li", new List<string> {"里", "理", "力", "立", "李", "历", "利", "例", "离", "礼"}},
                {"lia", new List<string> {"俩"}},
                {"lian", new List<string> {"连", "联", "脸", "练", "恋", "莲", "廉", "链", "怜"}},
                {"liang", new List<string> {"两", "量", "亮", "良", "凉", "梁", "粮", "俩", "靓"}},
                {"liao", new List<string> {"了", "料", "疗", "辽", "聊", "廖", "燎", "僚", "潦"}},
                {"lie", new List<string> {"列", "烈", "猎", "裂", "劣", "冽", "咧", "趔"}},
                {"lin", new List<string> {"林", "临", "邻", "凛", "吝", "琳", "磷", "淋", "鳞"}},
                {"ling", new List<string> {"零", "领", "令", "另", "灵", "龄", "铃", "陵", "伶"}},
                {"liu", new List<string> {"六", "刘", "流", "留", "柳", "硫", "碌", "溜", "浏"}},
                {"long", new List<string> {"龙", "隆", "拢", "笼", "聋", "陇", "垄", "垅", "泷"}},
                {"lou", new List<string> {"楼", "搂", "漏", "露", "陋", "娄", "偻", "蝼"}},
                {"lu", new List<string> {"路", "陆", "露", "卢", "录", "鹿", "鲁", "庐", "炉", "卤"}},
                {"lv", new List<string> {"绿", "律", "旅", "率", "吕", "铝", "履", "屡", "氯"}},
                {"luan", new List<string> {"乱", "卵", "鸾", "脔", "滦", "娈"}},
                {"lue", new List<string> {"略", "掠", "锊"}},
                {"lun", new List<string> {"论", "轮", "伦", "沦", "仑", "纶", "囵"}},
                {"luo", new List<string> {"落", "罗", "洛", "逻", "裸", "络", "烙", "骆", "锣"}},
                {"ma", new List<string> {"吗", "妈", "马", "麻", "骂", "码", "抹", "蟆"}},
                {"mai", new List<string> {"买", "卖", "麦", "迈", "脉", "埋", "霾"}},
                {"man", new List<string> {"慢", "满", "曼", "漫", "瞒", "蛮", "蔓", "馒", "谩"}},
                {"mang", new List<string> {"忙", "盲", "芒", "茫", "莽", "蟒", "漭"}},
                {"mao", new List<string> {"毛", "冒", "猫", "帽", "矛", "茂", "贸", "茅", "卯"}},
                {"me", new List<string> {"么", "麼"}},
                {"mei", new List<string> {"没", "每", "美", "妹", "梅", "煤", "媒体", "枚", "眉"}},
                {"men", new List<string> {"们", "门", "闷", "扪", "焖", "钔"}},
                {"meng", new List<string> {"梦", "盟", "蒙", "猛", "孟", "锰", "萌", "瞑", "懵"}},
                {"mi", new List<string> {"米", "迷", "密", "蜜", "秘", "咪", "眯", "幂", "靡"}},
                {"mian", new List<string> {"面", "免", "棉", "眠", "缅", "冕", "勉", "腼", "渑"}},
                {"miao", new List<string> {"秒", "苗", "描", "妙", "庙", "瞄", "渺", "藐", "缪"}},
                {"mie", new List<string> {"灭", "蔑", "乜", "蠛"}},
                {"min", new List<string> {"民", "敏", "闽", "抿", "悯", "泯", "珉", "皿"}},
                {"ming", new List<string> {"明", "名", "命", "鸣", "铭", "冥", "盟", "瞑", "酩"}},
                {"miu", new List<string> {"谬"}},
                {"mo", new List<string> {"莫", "末", "没", "模", "摸", "墨", "膜", "摩", "魔"}},
                {"mou", new List<string> {"某", "牟", "眸", "侔", "鍪", "蛑"}},
                {"mu", new List<string> {"目", "母", "木", "墓", "幕", "牧", "穆", "亩", "模"}},
                {"na", new List<string> {"那", "拿", "哪", "纳", "娜", "呐", "钠", "捺", "肭"}},
                {"nai", new List<string> {"乃", "奶", "耐", "奈", "鼐", "佴", "艿"}},
                {"nan", new List<string> {"男", "南", "难", "喃", "楠", "赧", "腩", "囡"}},
                {"nang", new List<string> {"囊", "囔", "馕"}},
                {"nao", new List<string> {"脑", "闹", "恼", "挠", "瑙", "淖", "孬", "呶"}},
                {"ne", new List<string> {"呢", "哪", "呐", "讷"}},
                {"nei", new List<string> {"内", "哪", "那", "馁"}},
                {"nen", new List<string> {"嫩", "恁"}},
                {"neng", new List<string> {"能"}},
                {"ni", new List<string> {"你", "尼", "泥", "呢", "拟", "逆", "匿", "腻", "倪"}},
                {"nian", new List<string> {"年", "念", "碾", "粘", "捻", "撵", "拈", "蔫", "鲶"}},
                {"niang", new List<string> {"娘", "酿", "孃"}},
                {"niao", new List<string> {"鸟", "尿", "溺", "袅", "茑", "嬲"}},
                {"nie", new List<string> {"捏", "聂", "孽", "涅", "啮", "镊", "镍", "蹑"}},
                {"nin", new List<string> {"您", "恁"}},
                {"ning", new List<string> {"宁", "凝", "拧", "柠", "狞", "泞", "咛", "甯"}},
                {"niu", new List<string> {"牛", "扭", "纽", "拗", "妞", "忸", "狃", "杻"}},
                {"nong", new List<string> {"农", "浓", "弄", "脓", "侬", "哝"}},
                {"nu", new List<string> {"奴", "怒", "努", "弩", "胬", "孥"}},
                {"nv", new List<string> {"女", "钕", "衄"}},
                {"nuan", new List<string> {"暖", "餰"}},
                {"nue", new List<string> {"虐", "疟", "谑"}},
                {"nuo", new List<string> {"诺", "挪", "懦", "糯", "傩", "搦"}},
                {"o", new List<string> {"哦", "噢", "喔"}},
                {"ou", new List<string> {"欧", "偶", "呕", "鸥", "藕", "沤", "区"}},
                {"pa", new List<string> {"怕", "爬", "帕", "啪", "趴", "琶", "扒", "耙"}},
                {"pai", new List<string> {"派", "拍", "排", "牌", "哌", "俳"}},
                {"pan", new List<string> {"盘", "判", "叛", "盼", "畔", "潘", "攀", "磐", "爿"}},
                {"pang", new List<string> {"旁", "胖", "庞", "膀", "磅", "彷", "滂", "逎"}},
                {"pao", new List<string> {"跑", "炮", "泡", "刨", "袍", "咆", "疱", "狍"}},
                {"pei", new List<string> {"配", "培", "陪", "赔", "呸", "沛", "裴", "旆"}},
                {"pen", new List<string> {"盆", "喷", "湓"}},
                {"peng", new List<string> {"朋", "碰", "彭", "棚", "蓬", "捧", "砰", "烹", "澎"}},
                {"pi", new List<string> {"批", "皮", "匹", "痞", "屁", "僻", "疲", "劈", "啤"}},
                {"pian", new List<string> {"片", "篇", "偏", "骗", "便", "骈", "胼", "蹁"}},
                {"piao", new List<string> {"票", "飘", "漂", "瓢", "朴", "嫖", "莩", "瞟"}},
                {"pie", new List<string> {"撇", "瞥", "丿", "苤"}},
                {"pin", new List<string> {"品", "贫", "拼", "频", "嫔", "拚", "姘", "榀"}},
                {"ping", new List<string> {"平", "评", "屏", "乒", "萍", "苹", "凭", "瓶", "冯"}},
                {"po", new List<string> {"破", "迫", "坡", "颇", "泼", "泊", "魄", "朴", "繁"}},
                {"pou", new List<string> {"剖", "掊", "裒", "抔"}},
                {"pu", new List<string> {"普", "扑", "铺", "葡", "仆", "曝", "瀑", "莆", "蒲"}},
                {"qi", new List<string> {"其", "起", "期", "气", "企", "七", "器", "奇", "齐", "汽"}},
                {"qia", new List<string> {"恰", "掐", "洽", "伽", "拤", "髂"}},
                {"qian", new List<string> {"前", "千", "签", "钱", "潜", "浅", "迁", "谦", "纤", "乾"}},
                {"qiang", new List<string> {"强", "墙", "枪", "抢", "腔", "呛", "蔷", "羌", "戕"}},
                {"qiao", new List<string> {"桥", "巧", "敲", "悄", "俏", "窍", "翘", "锹", "硗"}},
                {"qie", new List<string> {"且", "切", "窃", "怯", "茄", "惬", "妾", "挈", "锲"}},
                {"qin", new List<string> {"亲", "琴", "勤", "侵", "秦", "芹", "擒", "禽", "噙"}},
                {"qing", new List<string> {"青", "清", "情", "请", "轻", "庆", "倾", "卿", "氢"}},
                {"qiong", new List<string> {"穷", "琼", "穹", "茕", "邛", "蛩", "筇"}},
                {"qiu", new List<string> {"求", "球", "秋", "邱", "囚", "酋", "疏", "虬", "蚯"}},
                {"qu", new List<string> {"去", "区", "取", "曲", "趣", "渠", "驱", "屈", "躯"}},
                {"quan", new List<string> {"全", "权", "泉", "圈", "劝", "犬", "券", "颧", "蜷"}},
                {"que", new List<string> {"却", "确", "缺", "雀", "鹊", "瘸", "阕", "悫"}},
                {"qun", new List<string> {"群", "裙", "麇", "逡"}},
                {"ran", new List<string> {"然", "燃", "染", "冉", "苒", "髯"}},
                {"rang", new List<string> {"让", "嚷", "壤", "攘", "瓤"}},
                {"rao", new List<string> {"绕", "饶", "扰", "娆", "桡"}},
                {"re", new List<string> {"热", "若", "惹", "喏"}},
                {"ren", new List<string> {"人", "认", "任", "仁", "忍", "刃", "壬", "韧", "纴"}},
                {"reng", new List<string> {"扔", "仍", "坈"}},
                {"ri", new List<string> {"日", "驲", "氜", "衵"}},
                {"rong", new List<string> {"容", "荣", "融", "绒", "溶", "熔", "戎", "茸", "蓉"}},
                {"rou", new List<string> {"肉", "揉", "柔", "蹂", "鞣", "禸"}},
                {"ru", new List<string> {"如", "入", "儒", "乳", "汝", "辱", "褥", "蠕", "濡"}},
                {"ruan", new List<string> {"软", "阮", "朊"}},
                {"rui", new List<string> {"瑞", "锐", "睿", "蕊", "芮", "枘", "蜹"}},
                {"run", new List<string> {"润", "闰"}},
                {"ruo", new List<string> {"若", "弱", "偌", "箬", "挐"}},
                {"sa", new List<string> {"撒", "洒", "萨", "挲", "洒", "仨", "卅"}},
                {"sai", new List<string> {"赛", "塞", "腮", "噻", "鳃"}},
                {"san", new List<string> {"三", "散", "叁", "伞", "丧", "毵", "毶"}},
                {"sang", new List<string> {"桑", "丧", "嗓", "颡", "磉", "鎟"}},
                {"sao", new List<string> {"扫", "骚", "嫂", "梢", "埽", "缫", "臊"}},
                {"se", new List<string> {"色", "涩", "瑟", "啬", "铯", "穑"}},
                {"sen", new List<string> {"森"}},
                {"seng", new List<string> {"僧", "鬙"}},
                {"sha", new List<string> {"沙", "杀", "啥", "纱", "傻", "厦", "煞", "砂", "莎"}},
                {"shai", new List<string> {"晒", "筛", "色", "酾"}},
                {"shan", new List<string> {"山", "删", "闪", "善", "扇", "陕", "珊", "杉", "擅"}},
                {"shang", new List<string> {"上", "商", "伤", "赏", "尚", "裳", "汤", "墒", "绱"}},
                {"shao", new List<string> {"少", "绍", "烧", "哨", "稍", "邵", "韶", "勺", "苕"}},
                {"she", new List<string> {"社", "设", "舌", "射", "折", "舍", "涉", "慑", "奢"}},
                {"shen", new List<string> {"什", "身", "深", "神", "审", "甚", "肾", "沈", "申", "伸"}},
                {"sheng", new List<string> {"生", "声", "升", "胜", "省", "盛", "圣", "乘", "牲", "晟"}},
                {"shi", new List<string> {"是", "时", "十", "事", "实", "市", "世", "使", "史", "始"}},
                {"shou", new List<string> {"手", "受", "收", "首", "守", "寿", "授", "售", "瘦", "兽"}},
                {"shu", new List<string> {"书", "树", "数", "术", "属", "输", "述", "舒", "殊", "蔬"}},
                {"shua", new List<string> {"刷", "耍", "唰", "誃"}},
                {"shuai", new List<string> {"摔", "帅", "衰", "甩", "蟀"}},
                {"shuan", new List<string> {"栓", "拴", "涮", "闩"}},
                {"shuang", new List<string> {"双", "爽", "霜", "孀", "骦", "鷞"}},
                {"shui", new List<string> {"水", "税", "睡", "谁", "蜕"}},
                {"shun", new List<string> {"顺", "瞬", "吮", "舜", "橓"}},
                {"shuo", new List<string> {"说", "数", "硕", "朔", "烁", "铄", "妁", "蒴"}},
                {"si", new List<string> {"四", "思", "司", "私", "死", "丝", "斯", "撕", "寺", "似"}},
                {"song", new List<string> {"送", "松", "宋", "颂", "耸", "讼", "诵", "忪", "悚"}},
                {"sou", new List<string> {"搜", "艘", "嗽", "擞", "嗖", "叟", "溲", "飕", "馊"}},
                {"su", new List<string> {"速", "素", "诉", "苏", "俗", "宿", "塑", "肃", "粟", "酥"}},
                {"suan", new List<string> {"算", "酸", "蒜", "狻"}},
                {"sui", new List<string> {"岁", "随", "碎", "虽", "尿", "绥", "遂", "隧", "穗"}},
                {"sun", new List<string> {"孙", "损", "笋", "隼", "飧", "荪", "狲"}},
                {"suo", new List<string> {"所", "索", "锁", "莎", "梭", "嗦", "蓑", "羧", "娑"}},
                {"ta", new List<string> {"他", "她", "它", "塔", "踏", "塌", "獭", "挞", "闼"}},
                {"tai", new List<string> {"太", "台", "态", "抬", "泰", "胎", "苔", "酞", "肽"}},
                {"tan", new List<string> {"谈", "弹", "叹", "探", "坦", "碳", "滩", "贪", "摊", "痰"}},
                {"tang", new List<string> {"糖", "汤", "堂", "唐", "躺", "烫", "塘", "淌", "膛", "趟"}},
                {"tao", new List<string> {"套", "讨", "逃", "桃", "淘", "涛", "掏", "陶", "洮", "叨"}},
                {"te", new List<string> {"特", "忒", "惔", "脦"}},
                {"teng", new List<string> {"疼", "腾", "藤", "誊", "滕", "縢"}},
                {"ti", new List<string> {"体", "提", "题", "踢", "替", "梯", "涕", "剔"}},
                {"tian", new List<string> {"天", "田", "添", "填", "甜", "舔", "恬", "佺", "窕"}},
                {"tiao", new List<string> {"条", "调", "跳", "挑", "眺", "迢", "笤", "龆", "粜"}},
                {"tie", new List<string> {"铁", "贴", "帖", "餮", "萜"}},
                {"ting", new List<string> {"听", "停", "庭", "亭", "艇", "廷", "霆", "烃"}},
                {"tong", new List<string> {"同", "通", "统", "痛", "铜", "童", "桶", "筒", "桐"}},
                {"tou", new List<string> {"头", "投", "透", "偷", "钭", "綉"}},
                {"tu", new List<string> {"图", "土", "突", "徒", "途", "涂", "吐", "兔", "屠", "秃"}},
                {"tuan", new List<string> {"团", "湍", "抟", "彖", "疃"}},
                {"tui", new List<string> {"推", "退", "腿", "颓", "蜕", "煺", "偎"}},
                {"tun", new List<string> {"吞", "屯", "囤", "钝", "豚", "炖", "饨", "臀"}},
                {"tuo", new List<string> {"托", "脱", "拖", "拓", "妥", "椭", "陀", "驮", "驼"}},
                {"wa", new List<string> {"挖", "瓦", "娃", "哇", "蛙", "洼", "娲", "嗗"}},
                {"wai", new List<string> {"外", "歪", "崴", "喎"}},
                {"wan", new List<string> {"完", "万", "晚", "玩", "湾", "碗", "挽", "宛", "婉", "腕"}},
                {"wang", new List<string> {"王", "望", "网", "往", "忘", "亡", "汪", "枉", "旺"}},
                {"wei", new List<string> {"为", "位", "未", "委", "卫", "围", "伟", "威", "维", "微"}},
                {"wen", new List<string> {"文", "问", "闻", "温", "稳", "蚊", "纹", "吻", "紊"}},
                {"weng", new List<string> {"嗡", "翁", "蓊", "聬"}},
                {"wo", new List<string> {"我", "握", "卧", "沃", "蜗", "涡", "斡", "肟", "龌"}},
                {"wu", new List<string> {"无", "五", "物", "务", "武", "舞", "伍", "午", "污", "误"}},
                {"xi", new List<string> {"西", "系", "习", "喜", "洗", "席", "细", "希", "息", "悉"}},
                {"xia", new List<string> {"下", "夏", "吓", "峡", "侠", "瞎", "霞", "辖", "暇", "狭"}},
                {"xian", new List<string> {"现", "先", "线", "显", "县", "限", "险", "鲜", "宪", "献"}},
                {"xiang", new List<string> {"想", "向", "象", "像", "相", "响", "香", "乡", "项", "降"}},
                {"xiao", new List<string> {"小", "校", "笑", "消", "效", "萧", "晓", "孝", "肖", "宵"}},
                {"xie", new List<string> {"些", "写", "谢", "解", "鞋", "斜", "协", "血", "胁", "携"}},
                {"xin", new List<string> {"心", "新", "信", "辛", "欣", "薪", "鑫", "芯", "锌", "昕"}},
                {"xing", new List<string> {"行", "性", "星", "型", "兴", "姓", "省", "醒", "腥", "刑"}},
                {"xiong", new List<string> {"熊", "雄", "凶", "胸", "兄", "匈", "汹", "恟"}},
                {"xiu", new List<string> {"修", "秀", "休", "羞", "宿", "臭", "朽", "绣", "咻", "馐"}},
                {"xu", new List<string> {"需", "须", "徐", "许", "续", "序", "叙", "旭", "蓄", "吁"}},
                {"xuan", new List<string> {"选", "宣", "旋", "悬", "玄", "券", "轩", "喧", "渲染"}},
                {"xue", new List<string> {"学", "雪", "血", "穴", "削", "薛", "谑", "踅", "泶"}},
                {"xun", new List<string> {"寻", "讯", "迅", "训", "逊", "巡", "询", "循", "勋", "熏"}},
                {"ya", new List<string> {"压", "牙", "呀", "鸭", "芽", "雅", "押", "哑", "亚", "讶"}},
                {"yan", new List<string> {"眼", "演", "严", "言", "颜", "盐", "燕", "延", "沿"}},
                {"yang", new List<string> {"样", "阳", "养", "洋", "杨", "羊", "氧", "仰", "央", "映"}},
                {"yao", new List<string> {"要", "药", "摇", "腰", "邀", "咬", "耀", "妖", "幺", "姚"}},
                {"ye", new List<string> {"也", "业", "夜", "叶", "页", "爷", "野", "液", "椰", "咽"}},
                {"yi", new List<string> {"一", "以", "意", "义", "已", "亿", "易", "艺", "议", "医"}},
                {"yin", new List<string> {"因", "银", "音", "引", "印", "饮", "阴", "隐", "寅", "尹"}},
                {"ying", new List<string> {"应", "英", "影", "营", "迎", "赢", "颖", "映", "硬"}},
                {"yo", new List<string> {"哟", "唷"}},
                {"yong", new List<string> {"用", "永", "勇", "涌", "泳", "拥", "雍", "庸", "咏", "俑"}},
                {"you", new List<string> {"有", "由", "又", "友", "右", "油", "游", "优", "幼", "尤"}},
                {"yu", new List<string> {"于", "与", "预", "育", "域", "语", "雨", "余", "鱼"}},
                {"yuan", new List<string> {"元", "原", "园", "远", "员", "圆", "援", "缘", "源", "袁"}},
                {"yue", new List<string> {"月", "越", "约", "乐", "岳", "悦", "阅", "钥", "跃", "禽"}},
                {"yun", new List<string> {"云", "运", "员", "允", "孕", "养", "韵", "蕴", "晕", "陨"}},
                {"za", new List<string> {"杂", "咱", "砸", "扎", "匝", "咂"}},
                {"zai", new List<string> {"在", "再", "载", "灾", "栽", "宰", "崽", "菑"}},
                {"zan", new List<string> {"咱", "赞", "暂", "攒", "簪", "糌", "瓒", "錾"}},
                {"zang", new List<string> {"脏", "葬", "藏", "赃", "驵", "奘"}},
                {"zao", new List<string> {"早", "造", "遭", "糟", "枣", "澡", "皂", "噪", "燥", "躁"}},
                {"ze", new List<string> {"则", "责", "泽", "择", "侧", "咋", "啧", "帻", "赜"}},
                {"zei", new List<string> {"贼", "蠈"}},
                {"zen", new List<string> {"怎", "谮"}},
                {"zeng", new List<string> {"增", "曾", "赠", "憎", "缯", "甑", "罾"}},
                {"zha", new List<string> {"炸", "扎", "渣", "闸", "眨", "乍", "诈", "柞", "札"}},
                {"zhai", new List<string> {"宅", "窄", "债", "寨", "砦", "瘵"}},
                {"zhan", new List<string> {"站", "战", "占", "展", "盏", "崭", "粘", "瞻", "谵", "辗"}},
                {"zhang", new List<string> {"张", "长", "章", "掌", "涨", "帐", "障", "胀", "仗", "丈"}},
                {"zhao", new List<string> {"着", "找", "照", "招", "朝", "赵", "召", "罩", "兆", "昭"}},
                {"zhe", new List<string> {"这", "着", "者", "折", "浙", "辙", "遮", "蛰", "哲"}},
                {"zhen", new List<string> {"真", "镇", "针", "振", "震", "珍", "阵", "政", "诊", "枕"}},
                {"zheng", new List<string> {"正", "政", "证", "整", "争", "征", "郑", "挣", "睁", "筝"}},
                {"zhi", new List<string> {"之", "知", "至", "制", "只", "直", "治", "指", "支", "志"}},
                {"zhong", new List<string> {"中", "重", "种", "终", "众", "钟", "忠", "仲", "肿", "冢"}},
                {"zhou", new List<string> {"周", "州", "洲", "粥", "轴", "肘", "帚", "咒", "骤", "诌"}},
                {"zhu", new List<string> {"主", "住", "注", "著", "驻", "朱", "珠", "猪", "祝", "竹"}},
                {"zhua", new List<string> {"抓", "挝", "爪", "檛"}},
                {"zhuai", new List<string> {"拽", "专"}},
                {"zhuan", new List<string> {"专", "转", "传", "赚", "撰", "篆", "獐"}},
                {"zhuang", new List<string> {"装", "庄", "撞", "壮", "妆", "桩", "奘"}},
                {"zhui", new List<string> {"追", "坠", "缀", "揣", "椎", "锥", "骓", "隹"}},
                {"zhun", new List<string> {"准", "淳", "窀"}},
                {"zhuo", new List<string> {"桌", "捉", "卓", "灼", "浊", "酌", "琢", "茁", "啄", "镯"}},
                {"zi", new List<string> {"自", "子", "字", "资", "紫", "姿", "滋", "仔", "兹", "咨"}},
                {"zong", new List<string> {"总", "宗", "综", "纵", "棕", "踪", "粽", "枞"}},
                {"zou", new List<string> {"走", "奏", "揍", "诹", "陬", "楱"}},
                {"zu", new List<string> {"组", "足", "族", "租", "阻", "祖", "卒", "俎", "诅"}},
                {"zuan", new List<string> {"钻", "纂", "缵", "躜", "攥"}},
                {"zui", new List<string> {"最", "嘴", "罪", "醉", "咀", "蕞"}},
                {"zun", new List<string> {"尊", "遵", "鳟", "樽", "蹲"}},
                {"zuo", new List<string> {"作", "做", "坐", "座", "左", "佐", "柞", "唑", "祚"}},
            };

            foreach (var entry in commonWords)
            {
                var candidates = entry.Value.Select((word, index) => 
                    new CandidateWord(word, 100 - index * 5, CandidateType.Word)).ToList();
                _dictionary[entry.Key] = candidates;
            }

            // Common phrases
            var phrases = new Dictionary<string, List<string>>
            {
                {"zhongguo", new List<string> {"中国", "种过", "中郭"}},
                {"zhongwen", new List<string> {"中文", "肿文", "中问"}},
                {"shijie", new List<string> {"世界", "时街", "石阶"}},
                {"tianqi", new List<string> {"天气", "田七", "填齐"}},
                {"diannao", new List<string> {"电脑", "电恼", "店脑"}},
                {"shouji", new List<string> {"手机", "收机", "守己"}},
                {"beijing", new List<string> {"北京", "背景"}},
                {"shanghai", new List<string> {"上海", "伤海", "商海"}},
                {"weixin", new List<string> {"微信", "微星", "唯心"}},
                {"zhineng", new List<string> {"只能", "职能", "只能"}},
                {"fuzhi", new List<string> {"复制", "附则", "赋值"}},
                {"xiaoguo", new List<string> {"效果", "小过", "校郭"}},
                {"wenti", new List<string> {"问题", "稳题", "文题"}},
                {"shijian", new List<string> {"时间", "实践", "事件"}},
                {"banfa", new List<string> {"办法", "半发", "扮法"}},
                {"zhidao", new List<string> {"知道", "指导", "制导"}},
                {"xiaochu", new List<string> {"消除", "小厨", "晓除"}},
                {"jieshu", new List<string> {"结束", "接书", "街属"}},
            };

            foreach (var entry in phrases)
            {
                _dictionary[entry.Key] = entry.Value
                    .Select((word, index) => new CandidateWord(word, 90 - index * 5, CandidateType.Phrase))
                    .ToList();
            }

            // Common English words
            var englishWords = new Dictionary<string, List<string>>
            {
                {"hello", new List<string> {"hello", "HELLO", "Hello"}},
                {"world", new List<string> {"world", "WORLD", "World"}},
                {"ok", new List<string> {"OK", "ok", "Ok"}},
                {"yes", new List<string> {"YES", "yes", "Yes"}},
                {"no", new List<string> {"NO", "no", "No"}},
                {"me", new List<string> {"me", "ME", "Me"}},
                {"i", new List<string> {"I", "i", "ɪ"}},
                {"the", new List<string> {"the", "THE", "The"}},
                {"is", new List<string> {"is", "IS", "are"}},
                {"you", new List<string> {"you", "YOU", "You"}},
                {"that", new List<string> {"that", "THAT", "That"}},
                {"and", new List<string> {"and", "AND", "And"}},
            };

            foreach (var entry in englishWords)
            {
                _dictionary[entry.Key] = entry.Value
                    .Select((word, index) => new CandidateWord(word, 50, CandidateType.English))
                    .ToList();
            }
        }

        public void ProcessKey(char key)
        {
            if (!Enabled) return;

            // Handle space - select first candidate
            if (key == ' ')
            {
                if (_candidates.Count > 0)
                {
                    CommitCandidate(0);
                }
                return;
            }

            // Handle backspace
            if (key == '\b')
            {
                if (_pinyinInput.Length > 0)
                {
                    _pinyinInput = _pinyinInput.Remove(_pinyinInput.Length - 1);
                    UpdateCandidatesForPinyin();
                    InputChanged?.Invoke(this, EventArgs.Empty);
                }
                else if (_composingText.Length > 0)
                {
                    _composingText = _composingText.Remove(_composingText.Length - 1);
                    InputChanged?.Invoke(this, EventArgs.Empty);
                }
                return;
            }

            // Handle escape - reset
            if (key == '\x1B')
            {
                Reset();
                return;
            }

            // Only process letters for pinyin
            if (char.IsLetter(key))
            {
                _pinyinInput += key.ToString().ToLower();
                UpdateCandidatesForPinyin();
                InputChanged?.Invoke(this, EventArgs.Empty);
            }
            else if (char.IsPunctuation(key) || char.IsDigit(key))
            {
                // Directly input punctuation or numbers as characters
                _composingText += key.ToString();
                InputChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void SelectCandidate(int index)
        {
            if (index >= 0 && index < _candidates.Count)
            {
                CommitCandidate(index);
            }
        }

        private void CommitCandidate(int index)
        {
            var candidate = _candidates[index];
            var textToCommit = _composingText + candidate.Text;
            
            // Update frequency
            if (_wordFrequency.ContainsKey(candidate.Text))
                _wordFrequency[candidate.Text]++;
            else
                _wordFrequency[candidate.Text] = 1;

            // Fire commit event with text to send
            CommitText?.Invoke(this, textToCommit);

            Reset();
        }

        private void UpdateCandidatesForPinyin()
        {
            _candidates.Clear();

            if (string.IsNullOrEmpty(_pinyinInput))
            {
                CandidatesChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            // Search for matching pinyin
            var pinyin = _pinyinInput.ToLower();
            
            // Exact match
            if (_dictionary.TryGetValue(pinyin, out var exactMatches))
            {
                _candidates.AddRange(exactMatches);
            }

            // Prefix match
            foreach (var key in _dictionary.Keys)
            {
                if (key.StartsWith(pinyin) && key != pinyin)
                {
                    var prefixMatches = _dictionary[key]
                        .Where(c => !_candidates.Any(c2 => c2.Text == c.Text))
                        .Take(3)
                        .ToList();
                    _candidates.AddRange(prefixMatches);
                }
            }

            // Sort by frequency
            _candidates = _candidates
                .OrderByDescending(c => c.Frequency)
                .ThenBy(c => c.Text.Length)
                .Take(9)
                .ToList();

            CandidatesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Reset()
        {
            _composingText = string.Empty;
            _pinyinInput = string.Empty;
            _candidates.Clear();
            InputChanged?.Invoke(this, EventArgs.Empty);
            CandidatesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetEnglishMode(bool english)
        {
            // Toggle between Chinese and English input mode
            Reset();
        }

        public string GetComposingText()
        {
            if (string.IsNullOrEmpty(_pinyinInput))
                return _composingText;
            return _composingText + _pinyinInput;
        }
    }
}
