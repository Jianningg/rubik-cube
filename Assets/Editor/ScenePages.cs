using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

// 各頁的視覺配置與 Inspector 欄位連結。
public static partial class ProjectBuilder
{
    static void MainPage()
    {
        Label("C U B E     L A B", 157, 37, Blue, 0, 900, true);
        Label("魔術方塊", 335, 134, Ink, 0, 1000, true);
        Label("3 × 3     /     立體解謎", 493, 39, Muted);
        CubeAt(945, 790, true, true);
        Go("Start", "開始挑戰", "Info", 0, 1513, 812, Blue, 52);
        Go("Help", "玩法說明", "Help", 0, 1695, 812, Paper);
    }

    static void Info()
    {
        Header("P L A Y E R", "怎麼稱呼你？");
        CubeAt(656, 425, true);
        var info = page.gameObject.AddComponent<InfoPage>();
        Label("玩家姓名", 972, 42, Ink, -310, 250, true);
        Label("最多 10 個字", 972, 33, Muted, 293, 300);
        var field = Card("Name", 0, 1124, 868, 158, Paper);
        field.raycastTarget = true;
        info.input = field.gameObject.AddComponent<InputField>();
        info.input.targetGraphic = field;
        info.input.textComponent = Label("", 960, 50, Ink, 0, 800, false, field.transform);
        info.input.placeholder = Label("輸入姓名或暱稱", 960, 44, Muted, 0, 800, false, field.transform);
        info.input.characterLimit = 10;
        info.input.lineType = InputField.LineType.SingleLine;
        Label("完成後會將姓名和成績送至指定的 Google 表單", 1280, 33, Muted);
        info.confirm = Key("Confirm", "確定", 0, 1500, 868, 139, Blue, 48);
        Go("Home", "回首頁", "Main", 0, 1680, 868, Paper);
        var overlay = Full("Popup", page.parent);
        var shade = overlay.gameObject.AddComponent<Image>();
        shade.color = new Color(0.03f, 0.05f, 0.15f, 0.7f);
        info.popup = overlay.gameObject.AddComponent<Popup>();
        overlay.gameObject.AddComponent<PanelFade>();
        Card("Message", 0, 960, 820, 483, Paper, overlay);
        info.popup.messageText = Label("", 859, 54, Ink, 0, 750, true, overlay);
        info.dismiss = Key("Dismiss", "確定", 0, 1050, 555, 130, Blue, 42, overlay);
        overlay.gameObject.SetActive(false);
    }

    static void Level()
    {
        Header("C H A L L E N G E", "選擇難度");
        Label("打亂步數越多，還原的挑戰越大", 455, 40, Muted);
        var level = page.gameObject.AddComponent<LevelPage>();
        level.easyButton = Key("Easy", "簡易　　　 打亂 2 步", 0, 678, 860, 181, Mint, 49);
        level.mediumButton = Key("Medium", "中等　　　 打亂 4 步", 0, 914, 860, 181, Sun, 49);
        level.hardButton = Key("Hard", "困難　　　 打亂 6 步", 0, 1150, 860, 181, Blue, 49);
        level.learnButton = Key("Learn", "學習模式　／　轉面示範", 0, 1476, 860, 146, Ink, 42);
        Go("Home", "回首頁", "Main", 0, 1670, 860, Paper);
    }

    static void Game()
    {
        CubeAt(577, 714);
        var game = page.gameObject.AddComponent<GameController>();
        game.rotator = cube;
        game.orbit = orbit;
        game.timer = page.gameObject.AddComponent<GameTimer>();
        var swipe = page.gameObject.AddComponent<SwipeInput>();
        swipe.cam = cam;
        swipe.game = game;
        Label("難度", 74, 33, Muted, -338, 260);
        Label("步數", 74, 33, Muted, 0, 260);
        Label("時間", 74, 33, Muted, 338, 260);
        game.levelText = Label("", 148, 53, Blue, -338, 278, true);
        game.moveText = Label("", 148, 53, Ink, 0, 300, true);
        game.timeText = Label("", 148, 53, Ink, 338, 320, true);
        game.statusText = Label("", 1005, 38, Muted);
        game.hintText = Label("", 1005, 46, Blue, 0, 960, true);
        game.leftButton = Key("Left", "向左看", -325, 1139, 303, 116, Paper, 39);
        game.flipButton = Key("Flip", "翻面", 0, 1139, 303, 116, Paper, 39);
        game.rightButton = Key("Right", "向右看", 325, 1139, 303, 116, Paper, 39);
        game.movePanel = Full("Moves", page);
        for (int i = 0; i < 12; i++)
        {
            var move = CubeMove.AllMoves[i];
            Key(move, move, (i / 2 - 2.5f) * 162, 1322 + (i % 2) * 164, 143, 139, i % 2 == 0 ? Blue : Ink, 53,
                game.movePanel);
        }
        for (int i = 0; i < 6; i++)
            Label("上下左右前後"[i].ToString(), 1610, 35, Muted, (i - 2.5f) * 162, 140);
        game.undoButton = Key("Undo", "復原", -325, 1775, 303, 135, Paper);
        game.hintButton = Key("Hint", "提示", 0, 1775, 303, 135, Sun);
        game.restartButton = Key("Restart", "重來", 325, 1775, 303, 135, Paper);
    }

    static void Result()
    {
        Header("C O M P L E T E", "還原成功！");
        CubeAt(625, 399, true);
        var result = page.gameObject.AddComponent<ResultPage>();
        result.player = Label("", 917, 53, Ink, 0, 900, true);
        result.level = Label("", 1007, 38, Blue, 0, 900, true);
        Card("Stats", 0, 1204, 870, 214, Paper);
        Label("步數", 1158, 35, Muted, -206, 330);
        Label("完成時間", 1158, 35, Muted, 206, 330);
        result.moves = Label("", 1242, 57, Ink, -206, 400, true);
        result.time = Label("", 1242, 57, Ink, 206, 400, true);
        result.hints = Label("", 1395, 40, Ink);
        result.status = Label("", 1491, 36, Muted);
        result.uploader = page.gameObject.AddComponent<GoogleFormUploader>();
        Go("Home", "回首頁", "Main", -219, 1692, 409, Paper);
        Go("Level", "回關卡", "Level", 219, 1692, 409, Blue);
    }

    static void Learn()
    {
        CubeAt(535, 624);
        var learn = page.gameObject.AddComponent<LearnPage>();
        learn.cube = cube;
        learn.orbit = orbit;
        learn.title = Label("", 126, 68, Ink, 0, 980, true);
        learn.left = Key("Left", "向左看", -342, 934, 272, 110, Paper, 38);
        learn.right = Key("Right", "向右看", 342, 934, 272, 110, Paper, 38);
        learn.step = Label("", 934, 39, Blue, 0, 380, true);
        learn.formula = Label("", 1090, 49, Ink, 0, 1030, true);
        learn.body = Label("", 1270, 39, Muted, 0, 1020, false, null, 223);
        learn.previous = Key("Previous", "上一頁", -359, 1497, 242, 128, Paper, 38);
        learn.demo = Key("Demo", "示範", 0, 1497, 430, 128, Blue);
        learn.next = Key("Next", "下一頁", 359, 1497, 242, 128, Paper, 38);
        learn.reset = Key("Reset", "重置方塊", -249, 1693, 463, 135, Mint);
        Go("Home", "回首頁", "Main", 249, 1693, 463, Paper);
    }

    static void Help()
    {
        var help = page.gameObject.AddComponent<HelpPager>();
        help.pages = new GameObject[2];
        for (int i = 0; i < 2; i++)
        {
            var sheet = Full("Guide" + i, page);
            help.pages[i] = sheet.gameObject;
            Label($"0{i+1}    /    02", 120, 35, Blue, 0, 900, true, sheet);
            Label(i == 0 ? "轉動方塊" : "找到下一步", 255, 74, Ink, 0, 900, true, sheet);
            var shot = Box("Screenshot", sheet, 0, 815, 484, 860).gameObject.AddComponent<RawImage>();
            shot.texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/Guide{i}.png");
            shot.raycastTarget = false;
            string body =
                i == 0
                    ? "沿著外層色塊滑動，或按字母轉面。\n正對該面看，U 表示上面順時針轉 90°，\nU' 則是逆時針。中間層不能滑動。"
                    : "換視角後，字母也會跟著改變。\n按「提示」查看下一步，再按對應字母。\n「復原」只退回你的操作，也會計步。";
            Label(body, 1436, 39, Ink, 0, 990, false, sheet, 230);
        }
        help.prevButton = Key("Previous", "上一頁", -228, 1710, 424, 140, Paper);
        help.nextButton = Key("Next", "下一頁", 228, 1710, 424, 140, Blue);
        help.nextLabel = help.nextButton.GetComponentInChildren<Text>();
    }

    static void Cloud()
    {
        Header("D E V E L O P E R", "表單連線測試");
        var test = page.gameObject.AddComponent<GoogleTestPage>();
        test.uploader = page.gameObject.AddComponent<GoogleFormUploader>();
        test.status = Label("測試  /  簡易  /  1 步  /  1 秒", 850, 40, Ink);
        test.send = Key("Send", "送出測試", 0, 1120, 800, 144, Blue);
    }
}
