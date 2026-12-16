# 魔術方塊 · Cube Lab

Unity 2022.3.62f3，Built-in 3D，Android 直式。以 1080×1920 為基準，另測 960×1280。

## 試玩

1. 在 Unity Hub 選 Add → Add project from disk，選這個含 Assets、Packages、ProjectSettings 的資料夾。
2. 開啟 Assets/Scenes/Main.unity。Game 視窗選 9:16 或新增 1080×1920，按 Play。手機目標選 Android。
3. 進入「開始挑戰」，輸入 1 至 10 字的暱稱，選簡易、中等或困難。分別打亂 2、4、6 步。
4. 可在外層色塊上滑動，或按 U、D、L、R、F、B。面對該面看，字母代表順時針轉 90°，加 ' 代表逆時針。按「翻面」觀察底面，按鈕會跟著視角重新對應。
5. 「復原」只能退回自己的操作，也算一步。「提示」只顯示下一步，按對應字母後可繼續索取提示，依序走回原路即可完成。計時從第一步動畫結束起算。完成後一秒進入成績頁。
6. 「學習模式」可觀看全部轉法與四步練習。示範會重設視角，不計分也不上傳。

## 場景和操作

八個場景已建立並綁好參照，平常直接開啟場景修改即可。可在 Hierarchy 的 Canvas → Page 查看各頁腳本和 Inspector 引用，無須手動拖曳。

| 計畫任務 | 編輯器位置 | 驗收方式 |
| --- | --- | --- |
| 1、3、18 | Project Settings → Player、Editor。File → Build Settings | 直式、Input Manager (Old)、API 26、ARM64、IL2CPP、Force Text。正式建置首場景為 Main |
| 2 | GoogleTest → Canvas → Page，檢查 GoogleTestPage 與 GoogleFormUploader | 設定後按送出測試，核對表單回覆。未設定不送出 |
| 4–9 | Game → Cube、CameraRig、Canvas → Page → Moves | Play 後有 27 塊與 54 張貼紙，轉動中連按只轉一次，視角改變後 F 對正面 |
| 10、14、15 | Game → Canvas → Page 的 GameController、GameTimer、SwipeInput | 先試空復原、第一步計時、翻面提示和重來。中層滑動不動，完成後輸入鎖定 |
| 11、12、16 | Main、Help、Info、Level → Canvas。共用 UIAutoAnim 與 Page 的 PanelFade | 查看兩頁圖解，姓名全空白跳彈窗，三種難度可進入，按鈕按下縮小 |
| 13 | Result → Canvas → Page 的 ResultPage | 檢查姓名、時間、步數和提示次數。回關卡重玩後歸零，離線時可操作 |
| 17 | Learn → Canvas → Page 的 LearnPage | 示範時不可重複啟動，最後回到六面同色 |

Cube Lab → Rebuild scenes 僅供重建，會覆寫八個場景的手動修改。版面產生器在 Assets/Editor/ProjectBuilder.cs 和 ScenePages.cs。自動測試可在 Window → General → Test Runner 分別執行 EditMode 和 PlayMode。畫面測試需要啟用圖形裝置，輸出至 Builds/Preview。

## Google 表單

預設沒有表單網址，仍可離線遊玩。建立四個簡答題，依序為姓名、難度、步數、完成時間（秒），關閉登入限制、限填一次、收集電子郵件及回答驗證。取得預填連結，依測試值確認四個欄位對應。

在 Assets/Scripts/Cloud/GoogleFormConfig.cs 填入 FormResponseUrl 與四個 Entry 常數，網址使用表單的 /formResponse 路徑，欄位保留 entry. 前綴。重新建置後才會套用到 APK。只送四欄，秒數捨去小數。建議使用暱稱。

先在 GoogleTest 按「送出測試」，確認回覆中新增「測試、簡易、1、1」。成功訊息僅代表 HTTP 請求成功，仍須在回覆分頁核對。再關閉網路驗證錯誤提示。離開成績頁後，背景請求最多持續至原本的 10 秒期限。關閉 App 或失敗時沒有自動補送。

## 建置

Unity 的 Android 建置工具會拒絕含中文字的專案路徑。此專案在 macOS 可直接從根目錄執行下列指令。先儲存所有場景，腳本會複製 Assets、Packages、ProjectSettings 到暫時的英文路徑，用 Unity 2022.3.62f3 建置，再將 APK 與日誌放回 Builds。

```bash
python3 Tools/build_android.py all
```

只需遊戲時省略 all。若專案路徑是全英文，也可以選 Cube Lab → Build Android 輸出 Builds/RubikCube.apk，或 Build GoogleTest 輸出獨立測試包 Builds/GoogleTest.apk。兩者使用不同的應用程式識別碼。建置產物不進 Git。真機驗收及錄影清單見 [驗收紀錄](docs/verification.md)。

## 素材

按鈕與面板使用 [Kenney UI Pack 2.0](https://kenney.nl/assets/ui-pack)，授權見 Assets/Art/Kenney/License.txt。字型為 Noto Sans CJK TC，隨附 Assets/Art/Fonts/OFL.txt。點陣背景由專案的 Paper.shader 繪製。
