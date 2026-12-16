# 3D 魔術方塊 MVP 實作計畫

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 做出一個 1080 × 1920（9:16 比例）、可在 Android 執行的 3D 魔術方塊 App：Main／Help／Info／Level／Game／Result（＋Learn）完整流程，完成時寫入 Google 表單。

**Architecture:** 以 3D 物件為準。27 個小方塊就是狀態，所有轉動都走 `CubeRotator.RequestMove`。可以單獨測試的邏輯（轉面記號、打亂、視角換算、Undo／提示、滑動換算、時間格式、姓名檢查）寫成純 C# static 方法，用 EditMode 測試驗證；MonoBehaviour 只負責接線和動畫。跨場景資料用 static class `GameData`。

**Tech Stack:** Unity 2022.3.62f3 LTS、Built-in RP、UnityEngine.UI（舊版 Text／InputField／Button）、舊版 Input Manager、UnityWebRequest + WWWForm、Unity Test Framework（範本內建，EditMode／NUnit）、Git + GitHub。

**Spec:** `docs/2026-12-16-rubik-cube-mvp-design.md`（Task 1 之前暫放在 `~/Desktop/RubikCube-docs/`）

## Global Constraints

- Unity 2022.3.62f3、3D (Built-In Render Pipeline) 範本；Active Input Handling = Input Manager (Old)
- 不另外安裝套件（DOTween、Input System、Addressables 等都不裝）；範本內建的 Test Framework 可以用
- 畫面 1080×1920 直式：Canvas Scaler = Scale With Screen Size、Reference Resolution 1080×1920、Match 0.5；Default Orientation = Portrait
- Android：Minimum API Level 26 以上、Scripting Backend IL2CPP、Target Architectures 只勾 ARM64
- Asset Serialization = Force Text；使用官方 Unity .gitignore
- 場景名稱固定：`Main` `Help` `Info` `Level` `Game` `Result` `Learn` `GoogleTest`
- 程式要在課堂程度講得清楚：不用 LINQ 鏈式寫法、不用 async/await（改用 Coroutine）；每個類別開頭用中文註解說明用途，核心邏輯逐段註解；回覆和註解一律用台灣繁體中文
- Claude 無法操作 Unity 編輯器：每個任務交付時都要附「編輯器操作步驟」（建立哪些物件、掛哪個腳本、Inspector 哪個欄位拖什麼），並寫明「怎麼確認它成功了」。能用程式完成的就不要讓使用者手動拖
- 除錯時先請使用者貼 Console 錯誤訊息或截圖，不要用猜的
- Google 表單的 formResponse 網址和 entry ID 不可以自己編
- 方塊根物件 `Cube` 固定在世界原點、旋轉為零；會動的只有攝影機支架
- 世界面：U=+Y、D=-Y、R=+X、L=-X、F=-Z、B=+Z；只用 12 種外層四分之一轉
- 失敗訊息文字固定為：`上傳失敗，請確認網路`
- 每個任務做完就 commit；push 到 GitHub 之前先問過使用者

## Review Focus

1. **連點按鈕，或滑動和按鈕同時操作**：轉動中的請求一律忽略，方塊不會錯位 → Task 6 Step 5、Task 15 Step 5 的手動檢查（EditMode 跑不了 Coroutine，所以這項只能在 Play 模式手動測）
2. **網路很慢或沒有網路時進入 Result**：最多 10 秒就顯示 `上傳失敗，請確認網路`，兩顆按鈕從頭到尾都能按 → Task 2 的 `www.timeout = 10`，以及 Task 13 Step 3 的飛航模式檢查
3. **姓名只輸入空白，或名字很長**：空白會跳 Popup；最多 10 個字 → Task 12 的 `IsValidName` 測試與 InputField 的 Character Limit
4. **沒有可以 Undo 的步驟時按 Undo、已經完成還按提示或轉面**：都不動作，也不報錯 → Task 14 的 MoveHistory 測試，以及 Task 9 的 Solved 狀態鎖定
5. **在 Result 按「回關卡」再玩一次**：步數、時間、提示次數都從 0 開始 → Task 10 的 `ResetRound` 測試，以及 Task 13 Step 2

---

## 檔案結構

```
~/Desktop/RubikCube/                  Unity 專案根目錄
  CLAUDE.md                           使用者的 CLAUDE.md（Task 1 放入，並改成 2022.3）
  docs/                               設計文件與本計畫
  Assets/
    Scenes/                           8 個場景
    Scripts/
      Common/   GameData.cs SceneLoader.cs SceneButton.cs UIButtonAnim.cs UIAutoAnim.cs PanelFade.cs Popup.cs
      Cloud/    GoogleFormConfig.cs GoogleFormUploader.cs GoogleTestPage.cs
      Cube/     CubeMove.cs Sticker.cs CubeBuilder.cs CubeSolvedChecker.cs CubeRotator.cs CubeScrambler.cs
                ViewMapper.cs CameraOrbit.cs GameTimer.cs MoveHistory.cs SwipeMath.cs SwipeInput.cs GameController.cs
      UI/       InfoPage.cs LevelPage.cs ResultPage.cs HelpPager.cs
      Learn/    LessonData.cs LearnPage.cs
    Editor/Tests/                     EditMode 測試（Assembly-CSharp-Editor）
    Art/        Kenney/ Fonts/ Backgrounds/
```

各檔案的職責：
- `CubeMove`、`ViewMapper`、`SwipeMath`、`MoveHistory`、`CubeScrambler.Generate`、`CubeSolvedChecker.IsSolved`（陣列版）、`GameTimer.Format`、`InfoPage.IsValidName` 都是純邏輯，全部有 EditMode 測試。
- `CubeBuilder` 和 `CubeRotator` 可以在 EditMode 測試裡用 `animate=false` 真的建出方塊、真的轉動來驗證。
- `GameController` 只負責接線（按鈕 → 換算 → 轉動 → 計步 → 判斷完成），用 Play 模式手動檢查。

---

## 階段一：打通雲端與手機（12/16～17）

### Task 1：建立專案、設定、版本控制、測試環境

**Files:**
- Create: `~/Desktop/RubikCube/`（使用者在 Unity Hub 建立）、`.gitignore`、`docs/`、`CLAUDE.md`
- Test: `Assets/Editor/Tests/SmokeTests.cs`

**Interfaces:**
- Produces：專案路徑 `~/Desktop/RubikCube`、能執行的 EditMode Test Runner、git repo

- [ ] **Step 1：使用者在 Unity Hub 建立專案**：編輯器 2022.3.62f3、範本 3D (Built-In Render Pipeline)、名稱 `RubikCube`、位置 `~/Desktop`
- [ ] **Step 2：Claude 執行**：`git init`；放入官方 Unity .gitignore（github/gitignore 的 `Unity.gitignore`），另外加一行 `Builds/`；把 `~/Desktop/RubikCube-docs/` 的兩份文件搬到 `docs/`；放入 CLAUDE.md，並把第 3 節改成 2022.3.62f3、第 8 和 11 節改成「一個人負責，時程見 docs」
- [ ] **Step 3：使用者在編輯器設定**：
  - Project Settings → Editor → Asset Serialization = Force Text
  - Player → Resolution and Presentation → Default Orientation = Portrait
  - Player → Other Settings → Active Input Handling = Input Manager (Old)、Minimum API Level = 26、Scripting Backend = IL2CPP、Target Architectures 只勾 ARM64
  - File → Build Settings → Switch Platform 切到 Android
  - Game 視窗新增 1080×1920 解析度
- [ ] **Step 4：寫冒煙測試** `Assets/Editor/Tests/SmokeTests.cs`

```csharp
public class SmokeTests {
    [NUnit.Framework.Test]
    public void TestRunner_Works() { NUnit.Framework.Assert.AreEqual(2, 1 + 1); }
}
```

- [ ] **Step 5：驗證**：Window → General → Test Runner → EditMode → Run All。預期：`TestRunner_Works` 顯示綠色
  - 如果 Test Runner 裡看不到這個測試：在 `Assets/Scripts/` 建 `RubikCube.asmdef`，在 `Assets/Editor/Tests/` 建 `RubikCube.Tests.asmdef`（只勾 Editor 平台、引用 `RubikCube`、Optional Unity References 勾 Test Assemblies），再跑一次
- [ ] **Step 6：Commit**：`chore: 建立 Unity 2022.3 專案與設定`。問過使用者後，用 `gh repo create` 建立 GitHub repo（private）並 push

### Task 2：Google 表單、上傳器、GoogleTest 場景

**Files:**
- Create: `Assets/Scripts/Cloud/GoogleFormConfig.cs`、`GoogleFormUploader.cs`、`GoogleTestPage.cs`、`Assets/Scenes/GoogleTest.unity`

**Interfaces:**
- Produces：
  - `public static class GoogleFormConfig { public const string FormResponseUrl, EntryName, EntryLevel, EntryMoves, EntrySeconds; }`
  - `public class GoogleFormUploader : MonoBehaviour { public void Send(string playerName, string level, int moves, int seconds, System.Action<bool, string> onDone) }`：onDone 的參數是（是否成功, 要顯示的訊息）

- [ ] **Step 1：使用者建立 Google 表單**：4 個「簡答」欄位（姓名、難度、步數、完成時間（秒）），不設回答驗證；關掉「收集電子郵件地址」「限制每人只能回覆一次」，以及任何需要登入的設定。用「取得預先填入的連結」拿到 4 個 `entry.xxxxx`，把表單網址的 `viewform` 換成 `formResponse`，貼給 Claude
- [ ] **Step 2：實作 `GoogleFormConfig`**：只放使用者提供的值
- [ ] **Step 3：實作 `GoogleFormUploader.Send`**：
  - 先檢查 `Application.internetReachability == NotReachable`，是的話直接 `onDone(false, "上傳失敗，請確認網路")`
  - 否則用 Coroutine：`WWWForm` 加入 4 個欄位 → `UnityWebRequest.Post` → `www.timeout = 10` → `yield return www.SendWebRequest()`
  - `www.result == Success` 時回傳 `(true, "上傳成功")`，其他情況回傳 `(false, "上傳失敗，請確認網路")`
  - 用 `using` 釋放 `www`
- [ ] **Step 4：實作 `GoogleTestPage`**：Start 時用 `onClick.AddListener` 綁定按鈕；按下後狀態文字顯示 `上傳中…`，並送出 `("測試", "簡易", 1, 1)`；收到結果後顯示 onDone 的訊息
- [ ] **Step 5：交付編輯器步驟**：建 GoogleTest 場景、Canvas（照 Global Constraints 設定）、一顆 Button、一個 Text，以及一個掛了 `GoogleFormUploader` 和 `GoogleTestPage` 的空物件，並把欄位拖好
- [ ] **Step 6：驗證**：
  - 按 Play，再按按鈕。預期：狀態文字變成 `上傳成功`，Google 表單的回覆分頁多一筆「測試／簡易／1／1」
  - 關掉電腦的 Wi-Fi 再按一次。預期：顯示 `上傳失敗，請確認網路`，畫面沒有卡住
- [ ] **Step 7：Commit**：`feat: Google 表單上傳與測試場景`

### Task 3：APK 裝上手機，並在手機上寫入

**Files:** 只改專案設定

- [ ] **Step 1：使用者準備手機**：打開開發人員選項和 USB 偵錯，用線接上 Mac
- [ ] **Step 2：Build Settings**：
  - Scenes In Build 只放 GoogleTest
  - 在 Player Settings 設好 Company Name 和 Product Name（例如 `魔術方塊`）
  - 確認 Preferences → External Tools 的 JDK、SDK、NDK 都勾選「Installed with Unity」
- [ ] **Step 3：Build And Run**：輸出 `Builds/RubikCube.apk`
- [ ] **Step 4：驗證**：手機上 App 開起來是直式；按按鈕後顯示 `上傳成功`，表單也多一筆。失敗的話請使用者貼 Unity Console 的錯誤訊息，不要用猜的
- [ ] **Step 5：Commit**：`chore: Android 打包設定`；在 CLAUDE.md 第 12 節勾選完成的項目

---

## 階段二：方塊核心（12/18～20，12/20 晚上是停損點）

### Task 4：轉面記號 CubeMove

**Files:**
- Create: `Assets/Scripts/Cube/CubeMove.cs`
- Test: `Assets/Editor/Tests/CubeMoveTests.cs`

**Interfaces:**
- Produces（`public static class CubeMove`）：
  - `string[] AllMoves` = `{"U","U'","D","D'","L","L'","R","R'","F","F'","B","B'"}`
  - `string Inverse(string move)`
  - `char FaceOf(string move)`、`bool IsPrime(string move)`
  - `int AxisOf(string move)`：0 = X（L/R）、1 = Y（U/D）、2 = Z（F/B）
  - `Vector3 FaceNormal(char face)`：U→(0,1,0)、D→(0,-1,0)、R→(1,0,0)、L→(-1,0,0)、F→(0,0,-1)、B→(0,0,1)
  - `char FaceFromNormal(Vector3 n)`：看絕對值最大的分量決定是哪一面
  - `string Make(char face, bool prime)`
  - `List<string> ParseFormula(string formula)`：用空白分隔；`X2` 展開成兩個 `X`；看不懂的記號直接略過

- [ ] **Step 1：寫測試**

```csharp
[Test] public void Inverse_FlipsPrime() { Assert.AreEqual("R'", CubeMove.Inverse("R")); Assert.AreEqual("U", CubeMove.Inverse("U'")); }
[Test] public void AxisOf_GroupsOppositeFaces() { Assert.AreEqual(CubeMove.AxisOf("L"), CubeMove.AxisOf("R'")); Assert.AreNotEqual(CubeMove.AxisOf("U"), CubeMove.AxisOf("F")); }
[Test] public void FaceFromNormal_RoundsNoisyVector() { Assert.AreEqual('F', CubeMove.FaceFromNormal(new Vector3(0.01f, -0.02f, -0.99f))); }
[Test] public void FaceNormal_RoundTrips() { foreach (char f in "UDLRFB") Assert.AreEqual(f, CubeMove.FaceFromNormal(CubeMove.FaceNormal(f))); }
[Test] public void ParseFormula_ExpandsDouble() { CollectionAssert.AreEqual(new[] {"R","U","U","R'"}, CubeMove.ParseFormula("R U2 R'")); }
```

- [ ] **Step 2：在 Test Runner 執行**。預期：編譯錯誤，找不到 `CubeMove`
- [ ] **Step 3：實作 `CubeMove`**
- [ ] **Step 4：在 Test Runner 執行**。預期：全部通過
- [ ] **Step 5：Commit**：`feat: 轉面記號工具 CubeMove`

### Task 5：生成方塊與判斷完成

**Files:**
- Create: `Assets/Scripts/Cube/Sticker.cs`、`CubeBuilder.cs`、`CubeSolvedChecker.cs`
- Test: `Assets/Editor/Tests/CubeBuildTests.cs`

**Interfaces:**
- Consumes：`CubeMove.FaceNormal`、`CubeMove.FaceFromNormal`
- Produces：
  - `public class Sticker : MonoBehaviour { public int colorId; }`：0～5 依序對應 U D L R F B
  - `public static class CubeBuilder { public static List<Transform> Build(Transform root) }`：在 root 底下建 27 個小方塊，回傳小方塊的清單
  - `public static class CubeSolvedChecker { public static bool IsSolved(Vector3[] normals, int[] colorIds); public static bool IsSolved(Transform root); public static Vector3 StickerNormal(Transform sticker) }`

決定事項：
- 小方塊：`CreatePrimitive(Cube)`，縮放 0.95，顏色 (0.1,0.1,0.1)，名稱 `Cubie_x_y_z`，`localPosition` 是整數座標
- 貼紙：`CreatePrimitive(Cube)` 壓扁成 0.85×0.85×0.05，作為小方塊的子物件，放在朝外方向 0.5 的位置，保留 BoxCollider（滑動要用）；只有外露的面才產生（也就是該軸座標等於 ±1）
- 顏色：U 白、D 黃、L 橘、R 紅、F 綠、B 藍。用 `renderer.material.color` 設定，不用 `Shader.Find`，避免 Android 打包時 shader 被剔除
- 貼紙法線 = （貼紙的世界座標 − 所屬小方塊的世界座標），再用 `FaceFromNormal` 四捨五入，不依賴貼紙本身的朝向

- [ ] **Step 1：寫測試**

```csharp
[Test] public void Build_Makes27CubiesAnd54Stickers() { var root = new GameObject("Cube").transform; var c = CubeBuilder.Build(root); Assert.AreEqual(27, c.Count); Assert.AreEqual(54, root.GetComponentsInChildren<Sticker>().Length); Object.DestroyImmediate(root.gameObject); }
[Test] public void NewCube_IsSolved() { var root = new GameObject("Cube").transform; CubeBuilder.Build(root); Assert.IsTrue(CubeSolvedChecker.IsSolved(root)); Object.DestroyImmediate(root.gameObject); }
[Test] public void IsSolved_FalseWhenOneFaceMixed() { var n = new[] { Vector3.up, Vector3.up }; Assert.IsFalse(CubeSolvedChecker.IsSolved(n, new[] { 0, 1 })); Assert.IsTrue(CubeSolvedChecker.IsSolved(n, new[] { 2, 2 })); }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作**這三個類別
- [ ] **Step 4：執行**。預期：全部通過
- [ ] **Step 5：Commit**：`feat: 程式生成方塊與判斷完成`

### Task 6：轉面 CubeRotator

**Files:**
- Create: `Assets/Scripts/Cube/CubeRotator.cs`
- Test: `Assets/Editor/Tests/CubeRotatorTests.cs`

**Interfaces:**
- Consumes：`CubeBuilder.Build`、`CubeMove.*`、`CubeSolvedChecker.IsSolved(Transform)`
- Produces（`public class CubeRotator : MonoBehaviour`，掛在 `Cube` 根物件上）：
  - `public float turnSeconds = 0.2f;`
  - `public List<Transform> cubies;`
  - `public bool IsBusy { get; private set; }`
  - `public System.Action<string> MoveFinished;`：每一步（包括瞬間轉）完成後呼叫，參數是世界面記號
  - `public bool RequestMove(string worldMove, bool animate)`：忙碌中回傳 false，而且什麼都不做；`animate=false` 時當場轉完
  - `public static void Snap(Transform t)`

決定事項：
- 旋轉角度：順時針（不帶 `'`）= 繞「朝外的面法線」轉 **+90°**；帶 `'` 就轉 −90°。在 Unity 的左手座標系裡，繞朝外法線正轉，從外面看就是順時針（已經用「U 會把 F 的貼紙轉到 L」「R 會把 F 的貼紙轉到 U」驗算過）
- 選層：`Mathf.RoundToInt(Vector3.Dot(cubie.localPosition, normal)) == 1`
- 樞紐：`Cube` 底下的子物件 `Pivot`。每一步的流程：Pivot 歸零 → 掛上 9 塊 → 旋轉（Coroutine 用 `Quaternion.Slerp` 跑 turnSeconds，或瞬間設定）→ 拆回 `Cube` 底下 → 每塊各做一次 `Snap`
- `Snap` 不能用四捨五入 Euler 角的方式（遇到萬向鎖會出錯）。做法如下：

```csharp
t.localPosition = new Vector3(Mathf.Round(p.x), Mathf.Round(p.y), Mathf.Round(p.z));
Vector3 f = RoundToAxis(t.localRotation * Vector3.forward);
Vector3 u = RoundToAxis(t.localRotation * Vector3.up);
t.localRotation = Quaternion.LookRotation(f, u);
```

- [ ] **Step 1：寫測試**（全部用 `animate=false`）

```csharp
[Test] public void EveryMove_FourTimes_ReturnsSolved() { foreach (var m in CubeMove.AllMoves) { var r = NewCube(); for (int i = 0; i < 4; i++) r.RequestMove(m, false); Assert.IsTrue(CubeSolvedChecker.IsSolved(r.transform), m); Kill(r); } }
[Test] public void MoveThenInverse_ReturnsSolved() { foreach (var m in CubeMove.AllMoves) { var r = NewCube(); r.RequestMove(m, false); Assert.IsFalse(CubeSolvedChecker.IsSolved(r.transform), m); r.RequestMove(CubeMove.Inverse(m), false); Assert.IsTrue(CubeSolvedChecker.IsSolved(r.transform), m); Kill(r); } }
[Test] public void U_MovesFrontStickersToLeft() { var r = NewCube(); r.RequestMove("U", false); Transform cubie = FindCubieAt(r, new Vector3(-1, 1, 0)); Sticker s = FindStickerFacing(cubie, Vector3.left); Assert.AreEqual(4, s.colorId); Kill(r); }
[Test] public void Sequence_ThenReverseInverse_ReturnsSolved() { var seq = new[] {"R","U","F'","L","D","B'"}; var r = NewCube(); foreach (var m in seq) r.RequestMove(m, false); for (int i = seq.Length - 1; i >= 0; i--) r.RequestMove(CubeMove.Inverse(seq[i]), false); Assert.IsTrue(CubeSolvedChecker.IsSolved(r.transform)); Kill(r); }
[Test] public void Snap_FixesFloatDrift() { var t = new GameObject().transform; t.localPosition = new Vector3(0.9999f, -1.0001f, 0.0002f); t.localRotation = Quaternion.Euler(89.97f, 0.02f, 180.01f); CubeRotator.Snap(t); Assert.AreEqual(new Vector3(1, -1, 0), t.localPosition); Assert.AreEqual(0f, Quaternion.Angle(t.localRotation, Quaternion.Euler(90, 0, 180)), 0.01f); Object.DestroyImmediate(t.gameObject); }
```

測試檔裡的輔助方法：
- `NewCube()`：建 `Cube` 物件 → `AddComponent<CubeRotator>()` → `cubies = CubeBuilder.Build(...)`
- `Kill(r)`：`DestroyImmediate`
- `FindCubieAt(r, pos)`：找 `localPosition` 等於 pos 的小方塊
- `FindStickerFacing(cubie, dir)`：找 `StickerNormal` 等於 dir 的貼紙

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作 `CubeRotator`**
- [ ] **Step 4：執行**。預期：全部通過
- [ ] **Step 5：手動檢查（Review Focus 1）**：建一個暫時場景，放 `Cube` 和一顆暫時按鈕，按鈕呼叫 `RequestMove("U", true)`。Play 時連點 10 次。預期：每次只轉 90°、沒有錯位、Console 沒有錯誤，動畫看起來是平滑的
- [ ] **Step 6：Commit**：`feat: CubeRotator 轉面與四捨五入`

### Task 7：打亂 CubeScrambler

**Files:**
- Create: `Assets/Scripts/Cube/CubeScrambler.cs`
- Test: `Assets/Editor/Tests/ScramblerTests.cs`

**Interfaces:**
- Consumes：`CubeMove.AllMoves`、`CubeMove.AxisOf`、`CubeRotator.RequestMove`、`CubeSolvedChecker.IsSolved(Transform)`
- Produces（`public static class CubeScrambler`）：
  - `List<string> Generate(int count, System.Random rng)`：相鄰兩步一定不同軸
  - `List<string> ScrambleCube(CubeRotator rotator, int count, System.Random rng)`：瞬間套用；如果結果剛好是完成狀態，就倒轉回去重新產生；回傳實際用到的步驟

- [ ] **Step 1：寫測試**（`NewCube`／`Kill` 跟 Task 6 一樣）

```csharp
[Test] public void Generate_HasRequestedLength() { foreach (int n in new[] {2,4,6}) Assert.AreEqual(n, CubeScrambler.Generate(n, new System.Random(1)).Count); }
[Test] public void Generate_AdjacentMovesDifferentAxis() { for (int seed = 0; seed < 200; seed++) { var s = CubeScrambler.Generate(6, new System.Random(seed)); for (int i = 1; i < s.Count; i++) Assert.AreNotEqual(CubeMove.AxisOf(s[i-1]), CubeMove.AxisOf(s[i])); } }
[Test] public void ScrambleCube_NeverSolved() { for (int seed = 0; seed < 50; seed++) { var r = NewCube(); CubeScrambler.ScrambleCube(r, 2, new System.Random(seed)); Assert.IsFalse(CubeSolvedChecker.IsSolved(r.transform)); Kill(r); } }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作**
- [ ] **Step 4：執行**。預期：全部通過
- [ ] **Step 5：Commit**：`feat: 打亂規則（相鄰不同軸）`

### Task 8：視角與換算 ViewMapper、CameraOrbit

**Files:**
- Create: `Assets/Scripts/Cube/ViewMapper.cs`、`CameraOrbit.cs`
- Test: `Assets/Editor/Tests/ViewMapperTests.cs`

**Interfaces:**
- Consumes：`CubeMove.FaceNormal`、`FaceFromNormal`、`FaceOf`、`IsPrime`、`Make`
- Produces：
  - `public static class ViewMapper { string RelativeToWorld(string relMove, Quaternion rig); string WorldToRelative(string worldMove, Quaternion rig); }`：
    - 相對面的法線在支架本地座標裡，定義跟世界面相同（F = −Z = 朝向攝影機）
    - 世界法線 = `rig * 本地法線`，再四捨五入
    - `'` 原樣保留，因為純旋轉不會改變順時針或逆時針
  - `public class CameraOrbit : MonoBehaviour`（掛在原點的 `CameraRig` 上；攝影機是它的子物件，本地位置 (4, 4, −7)，看向原點）：
    - `public float turnSeconds = 0.3f;`、`public bool IsBusy { get; private set; }`
    - `public Quaternion TargetRotation { get; }` = `Quaternion.Euler(0, 90 * yawIndex, 0) * (flipped ? Quaternion.AngleAxis(180, Vector3.forward) : Quaternion.identity)`
    - `public void TurnLeft()`、`TurnRight()`、`Flip()`：忙碌中忽略；用 Coroutine Slerp 轉到 TargetRotation
    - `public void ResetView()`：瞬間回到 yaw 0、未翻面

- [ ] **Step 1：寫測試**

```csharp
[Test] public void Identity_MapsSame() { foreach (var m in CubeMove.AllMoves) Assert.AreEqual(m, ViewMapper.RelativeToWorld(m, Quaternion.identity)); }
[Test] public void Yaw90_FrontIsLeft() { Assert.AreEqual("L'", ViewMapper.RelativeToWorld("F'", Quaternion.Euler(0, 90, 0))); Assert.AreEqual("U", ViewMapper.RelativeToWorld("U", Quaternion.Euler(0, 90, 0))); }
[Test] public void Flip_SwapsUpDownAndLeftRight() { var q = Quaternion.AngleAxis(180, Vector3.forward); Assert.AreEqual("D", ViewMapper.RelativeToWorld("U", q)); Assert.AreEqual("L'", ViewMapper.RelativeToWorld("R'", q)); Assert.AreEqual("F", ViewMapper.RelativeToWorld("F", q)); }
[Test] public void WorldToRelative_IsInverse() { var q = Quaternion.Euler(0, 270, 0) * Quaternion.AngleAxis(180, Vector3.forward); foreach (var m in CubeMove.AllMoves) Assert.AreEqual(m, ViewMapper.WorldToRelative(ViewMapper.RelativeToWorld(m, q), q)); }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作**這兩個類別
- [ ] **Step 4：執行**。預期：全部通過
- [ ] **Step 5：Commit**：`feat: 左右視角、翻面與按鈕換算`

### Task 9：Game 場景 v1（用來驗收停損點）

**Files:**
- Create: `Assets/Scripts/Cube/GameController.cs`、`Assets/Scenes/Game.unity`

**Interfaces:**
- Consumes：Task 4～8 的全部介面
- Produces（`public class GameController : MonoBehaviour`）：
  - Inspector 欄位：`CubeRotator rotator`、`CameraOrbit orbit`、`Transform movePanel`、`Button leftButton, rightButton, flipButton, restartButton`、`Text statusText`
  - `public void PlayerMove(string worldMove)`：所有玩家轉動（按鈕、滑動）共用的入口；Task 10、14、15 會再擴充
  - 狀態：`Scrambling`、`Playing`、`Solved`
  - 開局流程（暫時固定打亂 2 步，Task 10 改成讀 GameData）：建方塊 → `ScrambleCube` → 進入 Playing

決定事項：
- `movePanel` 底下 12 顆按鈕的物件名稱，就是它代表的相對記號（`U`、`U'`…）。Start 時用 `GetComponentsInChildren<Button>()` 逐顆以 `onClick.AddListener` 綁定：`ViewMapper.RelativeToWorld(按鈕名稱, orbit.TargetRotation)` → `PlayerMove`。迴圈裡要先把名稱存進區域變數，再交給 lambda
- 視角按鈕：只有 `!orbit.IsBusy` 時才有反應
- 收到 `rotator.MoveFinished`、而且狀態是 Playing → 檢查 `IsSolved`。完成就切到 Solved（之後 `PlayerMove` 一律忽略），`statusText` 顯示「完成！」
- 重來：刪掉方塊重建 → 重新打亂 → 回到 Playing

- [ ] **Step 1：實作 `GameController`**
- [ ] **Step 2：交付編輯器步驟**：Game 場景、`Cube`（掛 CubeRotator）、`CameraRig` 加上 Main Camera、Canvas、12 顆轉面按鈕、左／右／翻面／重來按鈕、狀態文字。這個階段先用預設的 UI 按鈕，美工到 Task 16 再套
- [ ] **Step 3：Play 驗證**：
  - 一開場就是打亂的狀態；按任一顆轉面按鈕，轉的都是對的那一層
  - 轉左、轉右、翻面之後，`F` 一定轉正對你的那一面，`U` 一定轉畫面上方的那一面
  - 照打亂步驟反過來轉回去 → 顯示「完成！」，之後按鈕都沒有反應
  - 按重來會重新打亂
- [ ] **Step 4：手機驗證**：把 Game 加進 Build Settings，打包到手機。預期：六種顏色都正確（確認材質沒被剔除），按鈕都按得到
- [ ] **Step 5：Commit**：`feat: Game 場景 v1（按鈕轉面、視角、打亂、判斷完成）`
- [ ] **Step 6：停損判斷（12/20 晚上）**：Step 3 全部通過 → 進入階段三。沒通過 → 改做 Task 19

---

## 階段三：全流程（12/21～23）

### Task 10：GameData、計步計時、接上 Result

**Files:**
- Create: `Assets/Scripts/Common/GameData.cs`、`Assets/Scripts/Cube/GameTimer.cs`
- Modify: `Assets/Scripts/Cube/GameController.cs`
- Test: `Assets/Editor/Tests/GameDataTests.cs`

**Interfaces:**
- Produces：
  - `public static class GameData { public static string PlayerName = ""; public static string Level = "簡易"; public static int ScrambleMoves = 2; public static int MoveCount; public static float ElapsedSeconds; public static int HintCount; public static void ResetRound(); }`：`ResetRound` 只把 MoveCount、ElapsedSeconds、HintCount 歸零
  - `public class GameTimer : MonoBehaviour { public bool Running; public float Elapsed; public void Begin(); public void Stop(); public void ResetTimer(); public static string Format(float seconds); public static int ToWholeSeconds(float seconds); }`：`Format` 輸出 `mm:ss`；兩個方法都是無條件捨去

- [ ] **Step 1：寫測試**

```csharp
[Test] public void Format_MinutesSeconds() { Assert.AreEqual("00:00", GameTimer.Format(0f)); Assert.AreEqual("01:23", GameTimer.Format(83.7f)); Assert.AreEqual("60:00", GameTimer.Format(3600f)); }
[Test] public void ToWholeSeconds_Floors() { Assert.AreEqual(83, GameTimer.ToWholeSeconds(83.7f)); }
[Test] public void ResetRound_ClearsRoundOnly() { GameData.PlayerName = "小明"; GameData.MoveCount = 5; GameData.ElapsedSeconds = 9f; GameData.HintCount = 2; GameData.ResetRound(); Assert.AreEqual("小明", GameData.PlayerName); Assert.AreEqual(0, GameData.MoveCount); Assert.AreEqual(0f, GameData.ElapsedSeconds); Assert.AreEqual(0, GameData.HintCount); }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作** GameData、GameTimer，並修改 GameController：
  - 新增 Inspector 欄位：`GameTimer timer`、`Text moveText, timeText`
  - 開局和重來都呼叫 `GameData.ResetRound()`（提示次數也會一起歸零），打亂步數改讀 `GameData.ScrambleMoves`
  - `PlayerMove` 被接受時步數 +1；第一步動畫完成時呼叫 `timer.Begin()`
  - 畫面顯示「步數 N」和「時間 mm:ss」
  - 完成時 `timer.Stop()` → 寫入 `GameData.MoveCount` 和 `ElapsedSeconds` → Coroutine 等 1 秒 → `SceneManager.LoadScene("Result")`
  - 重來時步數和時間都歸零
- [ ] **Step 4：執行測試**。預期：全部通過。Play 驗證：轉第一步之前，時間一直停在 00:00
- [ ] **Step 5：Commit**：`feat: 計步計時與 GameData`

### Task 11：共用 UI 元件

**Files:**
- Create: `Assets/Scripts/Common/SceneLoader.cs`、`SceneButton.cs`、`UIButtonAnim.cs`、`UIAutoAnim.cs`、`PanelFade.cs`、`Popup.cs`

**Interfaces:**
- Produces：
  - `public static class SceneLoader { public static void Load(string sceneName); }`
  - `public class SceneButton : MonoBehaviour { public string targetScene; }`：掛在 Button 上，Start 時自動 AddListener → `SceneLoader.Load`
  - `public class UIButtonAnim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler`：按下時縮到 0.92，放開時回到 1.0，Coroutine 約 0.08 秒
  - `public class UIAutoAnim : MonoBehaviour`：掛在 Canvas 上，Awake 時幫所有子孫 Button 加上 `UIButtonAnim`（已經有的就不重複加）
  - `public class PanelFade : MonoBehaviour`：需要 CanvasGroup；Start 時 alpha 從 0 變到 1，花 0.4 秒
  - `public class Popup : MonoBehaviour { public Text messageText; public void Show(string message); public void Hide(); }`：淡入顯示，按確定後關閉

- [ ] **Step 1：實作**
- [ ] **Step 2：Play 驗證**（在暫時場景裡）：按鈕有縮放動畫；面板會淡入；Popup 能顯示也能關閉；SceneButton 能切換場景
- [ ] **Step 3：Commit**：`feat: 共用 UI 元件（換場、按鈕動畫、淡入、Popup）`

### Task 12：Main、Help、Info、Level 場景

**Files:**
- Create: `Assets/Scripts/UI/InfoPage.cs`、`LevelPage.cs`、`HelpPager.cs`，以及 4 個場景
- Test: `Assets/Editor/Tests/InfoPageTests.cs`

**Interfaces:**
- Consumes：`SceneLoader`、`SceneButton`、`Popup`、`GameData`
- Produces：
  - `InfoPage`：`public static bool IsValidName(string raw)`（去掉前後空白後不是空字串）。按確定時：合法 → `GameData.PlayerName` = 去掉前後空白的名字 → 前往 Level；不合法 → `popup.Show("請輸入姓名")`。InputField 的 Character Limit 設為 10
  - `LevelPage`：Inspector 欄位 `Button easyButton, mediumButton, hardButton, learnButton`。簡易／中等／困難分別設定 `GameData.Level` 為「簡易」「中等」「困難」、`ScrambleMoves` 為 2／4／6，然後前往 Game；學習 → 前往 Learn
  - `HelpPager`：欄位 `GameObject[] pages`、`Button prevButton, nextButton`、`Text nextLabel`。第一頁隱藏上一頁按鈕；最後一頁把 nextLabel 改成「回首頁」，按下後回到 Main

- [ ] **Step 1：寫測試**

```csharp
[Test] public void IsValidName_RejectsBlank() { Assert.IsFalse(InfoPage.IsValidName("")); Assert.IsFalse(InfoPage.IsValidName("   ")); Assert.IsFalse(InfoPage.IsValidName(null)); Assert.IsTrue(InfoPage.IsValidName(" 小明 ")); }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作**這三個類別
- [ ] **Step 4：執行**。預期：通過
- [ ] **Step 5：交付編輯器步驟**：4 個場景，每個都有 Canvas（照 Global Constraints 設定）加上 UIAutoAnim，以及一個掛 PanelFade 的主面板；導覽按鈕都用 SceneButton；Help 先放 2～3 頁文字當佔位，截圖到 Task 16 再補
- [ ] **Step 6：Commit**：`feat: Main/Help/Info/Level 場景`

### Task 13：Result 場景與全流程串接

**Files:**
- Create: `Assets/Scripts/UI/ResultPage.cs`、`Assets/Scenes/Result.unity`

**Interfaces:**
- Consumes：`GameData`、`GameTimer.Format`、`GameTimer.ToWholeSeconds`、`GoogleFormUploader.Send`
- Produces：`ResultPage`。Start 時：
  - 顯示姓名、難度、步數、時間（mm:ss）、「使用提示 N 次」
  - 呼叫 `Send(PlayerName, Level, MoveCount, ToWholeSeconds(ElapsedSeconds), ...)`，狀態文字先顯示 `上傳中…`，再換成 onDone 的訊息
  - 「回首頁」「回關卡」用 SceneButton，上傳中也能按

- [ ] **Step 1：實作並交付編輯器步驟**：Build Settings 依序加入 Main、Help、Info、Level、Game、Result、Learn（Learn 先放空場景），並把 GoogleTest 移出
- [ ] **Step 2：全流程驗證**：Main → Info（名字留空 → 跳出 Popup）→ 輸入姓名 → Level 選簡易 → 解開 → 1 秒後進入 Result，資料正確 → 表單多一筆 → 按回關卡再玩一次，步數和時間都從 0 開始（Review Focus 5）
- [ ] **Step 3：Review Focus 2**：手機開飛航模式走到 Result。預期：馬上顯示 `上傳失敗，請確認網路`，兩顆按鈕都能按。換成很慢的網路，10 秒內一定會出現結果
- [ ] **Step 4：Commit**：`feat: Result 與雲端上傳，全流程串接`；在 CLAUDE.md 勾選進度

---

## 階段四：第 2 層（12/24）

### Task 14：Undo 與提示

**Files:**
- Create: `Assets/Scripts/Cube/MoveHistory.cs`
- Modify: `GameController.cs`
- Test: `Assets/Editor/Tests/MoveHistoryTests.cs`

**Interfaces:**
- Consumes：`CubeMove.Inverse`、`ViewMapper.WorldToRelative`
- Produces（`public class MoveHistory`，純 C#）：
  - `void Reset(List<string> scramble)`
  - `void RecordPlayerMove(string worldMove)`：加進 Undo 清單，同時套用到回家路徑
  - `string TakeUndoMove()`：沒有玩家步驟時回傳 null；否則移除最後一步、回傳它的反向，並把這個反向套用到回家路徑
  - `string NextHint()`：回家路徑空了就回傳 null；否則回傳頂端那一步的反向
- 「套用到回家路徑」的規則：如果這一步是頂端那一步的反向，就把頂端彈出；否則推入

- [ ] **Step 1：寫測試**

```csharp
[Test] public void Hint_UndoesScrambleInReverse() { var h = new MoveHistory(); h.Reset(new List<string> {"R","U"}); Assert.AreEqual("U'", h.NextHint()); h.RecordPlayerMove("U'"); Assert.AreEqual("R'", h.NextHint()); h.RecordPlayerMove("R'"); Assert.IsNull(h.NextHint()); }
[Test] public void Hint_AfterWrongMove_SaysUndoIt() { var h = new MoveHistory(); h.Reset(new List<string> {"R"}); h.RecordPlayerMove("F"); Assert.AreEqual("F'", h.NextHint()); }
[Test] public void Undo_ReturnsInverseAndRestoresHint() { var h = new MoveHistory(); h.Reset(new List<string> {"R","U"}); h.RecordPlayerMove("F"); Assert.AreEqual("F'", h.TakeUndoMove()); Assert.AreEqual("U'", h.NextHint()); }
[Test] public void Undo_EmptyReturnsNull() { var h = new MoveHistory(); h.Reset(new List<string> {"R"}); Assert.IsNull(h.TakeUndoMove()); Assert.AreEqual("R'", h.NextHint()); }
[Test] public void FollowingHints_AlwaysEndsEmpty() { var h = new MoveHistory(); h.Reset(new List<string> {"R","U","F","L","D","B"}); h.RecordPlayerMove("R"); h.RecordPlayerMove("R"); h.RecordPlayerMove("U'"); int guard = 0; string m; while ((m = h.NextHint()) != null && guard++ < 50) h.RecordPlayerMove(m); Assert.IsNull(h.NextHint()); }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作 MoveHistory，並修改 GameController**：
  - 新增 Inspector 欄位：`Button undoButton, hintButton`、`Text hintText`
  - 開局和重來都呼叫 `Reset(這次的打亂步驟)`；`PlayerMove` 被接受時呼叫 `RecordPlayerMove`
  - Undo 按鈕：只有 `!rotator.IsBusy` 而且狀態是 Playing 時才呼叫 `TakeUndoMove()`；結果不是 null 就 `RequestMove(m, true)`，步數 +1
  - 提示按鈕：狀態是 Playing 才有反應；`GameData.HintCount++`；`hintText` 顯示 `"下一步：" + ViewMapper.WorldToRelative(hint, orbit.TargetRotation)`
  - 方塊轉動後清空提示文字
- [ ] **Step 4：執行測試**。預期：全部通過。Play 驗證：
  - 困難模式只照提示轉，一定解得開並進入 Result
  - 翻面之後，提示文字仍然對得上按鈕
  - Result 顯示的提示次數正確
- [ ] **Step 5：Commit**：`feat: Undo 與提示`

### Task 15：手指滑動轉面

**Files:**
- Create: `Assets/Scripts/Cube/SwipeMath.cs`、`SwipeInput.cs`
- Modify: `GameController.cs`（加入 `public bool CanSwipe`）
- Test: `Assets/Editor/Tests/SwipeMathTests.cs`

**Interfaces:**
- Consumes：`CubeSolvedChecker.StickerNormal`、`CubeMove.FaceFromNormal`、`CubeMove.Make`、`GameController.PlayerMove`
- Produces：
  - `public static class SwipeMath`：
    - `string SwipeToMove(Vector3 faceNormal, Vector3 cubiePos, Vector3 worldDrag)`：摸到中層時回傳 null
    - `Vector3 PickWorldDrag(Vector2 swipe, Vector3 t1, Vector2 screenT1, Vector3 t2, Vector2 screenT2)`：把 swipe 分別和兩個螢幕方向的單位向量做內積，取絕對值較大的那一個軸，正負號照內積
  - `SwipeInput`（掛在 Game 場景的空物件上）：欄位 `Camera cam`、`GameController game`；滑動門檻 30 像素
  - `GameController.CanSwipe`：狀態是 Playing、`!rotator.IsBusy`、`!orbit.IsBusy` 三者都成立時為 true

`SwipeToMove` 的算法（已經用測試裡的例子驗算過）：

```csharp
Vector3 axis = RoundToAxis(Vector3.Cross(faceNormal, worldDrag)); // 繞 axis 轉 +90°
int c = Mathf.RoundToInt(Vector3.Dot(cubiePos, axis));
if (c == 0) return null;                       // 中層不轉
char face = CubeMove.FaceFromNormal(axis * c);
return CubeMove.Make(face, c < 0);             // c<0 代表這一面朝向 −axis，從它外面看是逆時針
```

- [ ] **Step 1：寫測試**

```csharp
static readonly Vector3 Front = new Vector3(0, 0, -1);
[Test] public void FrontRightColumn_Up_IsR() { Assert.AreEqual("R", SwipeMath.SwipeToMove(Front, new Vector3(1, 0, -1), Vector3.up)); }
[Test] public void FrontLeftColumn_Up_IsLPrime() { Assert.AreEqual("L'", SwipeMath.SwipeToMove(Front, new Vector3(-1, 1, -1), Vector3.up)); }
[Test] public void FrontTopRow_Right_IsUPrime() { Assert.AreEqual("U'", SwipeMath.SwipeToMove(Front, new Vector3(0, 1, -1), Vector3.right)); }
[Test] public void TopFrontRow_Right_IsF() { Assert.AreEqual("F", SwipeMath.SwipeToMove(Vector3.up, new Vector3(0, 1, -1), Vector3.right)); }
[Test] public void MiddleColumn_ReturnsNull() { Assert.IsNull(SwipeMath.SwipeToMove(Front, new Vector3(0, 0, -1), Vector3.up)); }
[Test] public void PickWorldDrag_ChoosesCloserAxis() { Assert.AreEqual(Vector3.up, SwipeMath.PickWorldDrag(new Vector2(5, 100), Vector3.right, new Vector2(50, 0), Vector3.up, new Vector2(0, 40))); Assert.AreEqual(Vector3.down, SwipeMath.PickWorldDrag(new Vector2(0, -80), Vector3.right, new Vector2(50, 0), Vector3.up, new Vector2(0, 40))); }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作 SwipeMath**，再執行測試。預期：全部通過
- [ ] **Step 4：實作 SwipeInput**：
  - 按下時，如果 `!game.CanSwipe` 就忽略
  - 檢查是不是按在 UI 上：有觸控時用 `EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId)`，沒有觸控時用不帶參數的版本
  - Raycast 打到帶有 `Sticker` 的物件才記錄起點
  - 放開時，滑動距離 ≥ 30 像素才計算：`t1`、`t2` 是垂直於法線的兩個世界軸，螢幕方向 = `cam.WorldToScreenPoint(p + t) - cam.WorldToScreenPoint(p)` → `PickWorldDrag` → `SwipeToMove`（cubiePos 用小方塊的 `localPosition`）→ 結果不是 null 就呼叫 `game.PlayerMove`
- [ ] **Step 5：驗證**：在編輯器用滑鼠、在手機用手指，於正面、上面、翻面後的底面各滑幾次。預期：轉的層和方向都符合直覺；從按鈕上開始的滑動不會轉到方塊；滑中層沒有反應；方塊轉動中邊滑邊按按鈕，也不會錯位
- [ ] **Step 6：Commit**：`feat: 手指滑動轉面`

---

## 階段五：美工、學習模式、錄影（12/24～27）

### Task 16：美工與 Help 截圖

**Files:** `Assets/Art/` 和所有場景（只在編輯器操作）

- [ ] **Step 1：使用者下載素材**：Kenney UI Pack（CC0）、一套可商用的中文字型（例如 Noto Sans TC），放進 `Assets/Art/`；背景圖選一張免費素材
- [ ] **Step 2：交付編輯器步驟**：按鈕 Sprite 設成 Sliced，統一按鈕樣式和字型；除了 GoogleTest，其他場景都換上背景和 Kenney 面板；Game 的排版是方塊在上半部、按鈕在下半部
- [ ] **Step 3：Help 截圖**：在 1080×1920 的 Game 視窗截圖，放進 Help 的 2～3 頁
- [ ] **Step 4：驗證**：逐頁檢查，沒有任何 Unity 預設的白色按鈕或 Panel 底圖；每一頁都會淡入，每顆按鈕都有縮放動畫
- [ ] **Step 5：Commit**：`style: 套用 Kenney 美工與 Help 截圖`

### Task 17：學習模式（先做最小版）

**Files:**
- Create: `Assets/Scripts/Learn/LessonData.cs`、`LearnPage.cs`、`Assets/Scenes/Learn.unity`
- Test: `Assets/Editor/Tests/LessonDataTests.cs`

**Interfaces:**
- Consumes：`CubeBuilder.Build`、`CubeRotator`、`CameraOrbit.ResetView`、`CubeMove.ParseFormula`、`CubeMove.Inverse`
- Produces：
  - `public static class LessonData { public static readonly string[] Titles, Bodies, Formulas; }`：三個陣列長度相同
  - `LearnPage`：上一頁、下一頁、示範、重置方塊、回首頁（SceneButton），另有左右視角按鈕（接 `CameraOrbit.TurnLeft/TurnRight`，不做翻面、不接受滑動、不計步）。示範的 Coroutine：
    1. `ResetView()`，刪掉方塊重建
    2. 把公式的步驟倒過來、每步取反向，瞬間套用
    3. 依公式一步一步 `RequestMove(m, true)`，每步等到 `!IsBusy`，再等 0.3 秒
    4. 示範期間停用示範按鈕

- [ ] **Step 1：寫測試**

```csharp
[Test] public void Lessons_ArraysSameLength() { Assert.AreEqual(LessonData.Titles.Length, LessonData.Bodies.Length); Assert.AreEqual(LessonData.Titles.Length, LessonData.Formulas.Length); }
[Test] public void Lessons_FormulasOnlyKnownMoves() { foreach (var f in LessonData.Formulas) { int expected = 0; foreach (var t in f.Split(new[] {' '}, System.StringSplitOptions.RemoveEmptyEntries)) expected += t.EndsWith("2") ? 2 : 1; Assert.AreEqual(expected, CubeMove.ParseFormula(f).Count, f); } }
```

- [ ] **Step 2：執行**。預期：編譯錯誤
- [ ] **Step 3：實作**。最小版的內容由 Claude 撰寫：第 1 頁「轉面符號」（U/D/L/R/F/B 各代表哪一面，`'` 代表逆時針），公式是 `U U' D D' L L' R R' F F' B B'`
- [ ] **Step 4：執行測試**。預期：通過。Play 驗證：按示範後，方塊依序轉完 12 種轉法，最後回到完成狀態；示範途中再按示範，不會重複播放
- [ ] **Step 5：Commit**：`feat: 學習模式（最小版）`
- [ ] **Step 6（有時間才做）：完整版**：使用者提供層先法 7 個階段的文字和公式（只能用外層轉，可以用 `X2`）→ 填進 LessonData → 跑測試 → Commit

### Task 18：手機實測與錄影

- [ ] **Step 1**：打包完整 APK，裝到手機
- [ ] **Step 2**：照 Review Focus 1～5 在手機上逐項測一遍，有問題就回報 Console 訊息或截圖
- [ ] **Step 3**：用手機螢幕錄影錄下完整流程：Main → Help → Info → Level（簡易）→ Game（滑動、按鈕、視角、翻面、提示）→ Result（上傳成功）→ 回首頁 → Level → 學習模式示範
- [ ] **Step 4**：確認 Google 表單有這次錄影的資料；Commit 最終版本，並在 CLAUDE.md 勾選進度

---

## 條件任務

### Task 19：2D 拼圖備案（只有 12/20 停損沒過才做）

**Files:**
- Create: `Assets/Scripts/Puzzle2D/PuzzleBoard.cs`（純邏輯）、`PuzzlePage.cs`；改寫 `Game.unity`
- Test: `Assets/Editor/Tests/PuzzleBoardTests.cs`

**Interfaces:**
- Produces：`public class PuzzleBoard { int[,] cells; void ShiftRow(int row, int dir); void ShiftColumn(int col, int dir); bool IsSolved(); List<string> Scramble(int count, System.Random rng); }`：動作記號例如 `R0+`、`C2-`；相鄰兩步不可以互為反向；打亂完如果剛好是完成狀態就重來
- 沿用 GameData（HintCount 固定為 0）、GameTimer、Result 和雲端上傳

- [ ] 寫測試：同一列往同方向移 3 次會回到原狀；`ShiftRow(+1)` 接著 `ShiftRow(-1)` 會回到原狀；`Scramble` 的步數正確、相鄰兩步不互為反向、結果一定不是完成狀態
- [ ] 實作 → 測試通過 → Play 驗證 → Commit `feat: 2D 拼圖備案`
