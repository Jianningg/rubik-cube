# 魔術方塊 · Cube Lab

Unity 2022.3.62f3，Built-in 3D，Android 直式。以 1080×1920 為基準，另測 960×1280。

## 試玩

1. 在 Unity Hub 選 Add → Add project from disk，選這個含 Assets、Packages、ProjectSettings 的資料夾。
2. 開啟 Assets/Scenes/Main.unity。Game 視窗選 9:16 或新增 1080×1920，按 Play。手機目標選 Android。
3. 進入「開始挑戰」，輸入 1 至 10 字的暱稱。簡易、中等、困難分別打亂 2、4、6 步。選「自訂」可直接輸入 2～99 的整數，或按加減鍵調整，再按「開始挑戰」。預設 10 步，遊戲開啟期間會記住上次開始挑戰的設定。所有關卡自動打亂時只轉外層，玩家可自由轉動中層。打亂步數不代表最少還原步數。
4. 從空白處起手，往任意方向拖曳即可 360° 旋轉視角，能直接翻到背面或底面。放手後會短暫滑行，再觸碰可停止。雙擊空白處回正。換視角不計步，也不會啟動計時。
5. 從色塊起手，沿著一行或一列滑動，放開時該層轉 90°。從一面的中心色塊滑動就能轉中層。按「提示」後沿箭頭從尾滑到尖端。若該面太窄，先在空白處稍轉視角。「復原」退回自己上一次操作，也算一步。計時從第一步動畫結束起算，完成後一秒進入成績頁。
6. 「回首頁」、「回關卡」及「重來」都會先暫停計時並要求確認。按「繼續遊戲」保留進度。確認退出會清除本局進度，不上傳成績。「重來」可選「同一題」或「換新題」。
7. 遊戲中按 Android 返回鍵或鍵盤 Esc 會詢問是否回關卡，再按一次可繼續遊戲。轉動中會先完成該步，若已還原則優先結算。
8. 關卡頁的「轉面示範」包含轉面符號、四步練習和中層轉動。M、E、S 分別與左面、下面、前面同向，加 ' 表示反轉。示範會重設視角，不計分也不上傳。

## 練習與個人紀錄

- **同題練習**　在遊戲中按「重來」→「同一題」，或在結算頁按「再挑戰同一題」。兩者都保留原始打亂順序、難度及暱稱，視角與本局統計會重設。「換新題」沿用打亂步數，重新抽取不同的轉面順序。關閉遊戲後不保留題目。
- **個人最佳紀錄**　選關頁可查看各難度紀錄。自訂關卡更改數字時會顯示該步數的紀錄。最快時間和最少步數分開比較，本機結算顯示至百分之一秒。過關即計入紀錄，包含使用提示或同題重玩。未完成或示範不計入。
- **儲存範圍**　使用本機 PlayerPrefs。相同裝置上同名玩家共用紀錄，自訂 2 步與簡易分開。紀錄不跨裝置同步，清除 App 資料會清除紀錄與設定。使用 Google 表單時，每次完成依舊送出該局成績，秒數取整數，不會另外送個人最佳紀錄。
- **背景暫停**　切換 App 或離開遊戲焦點時暫停計時。回到遊戲後自動接續。若退出或重來視窗仍開著，需按「繼續遊戲」才恢復。第一步尚未完成時不啟動計時。
- **音效和震動**　首頁下方可各自切換，預設音效開、震動關。轉面和復原完成有短回饋，過關另有提示音及較長震動。自動打亂時沒有回饋。震動限支援的 Android 裝置，Unity 編輯器可以測試開關與聲音。

## 場景和操作

八個場景已建立並綁好參照，平常直接開啟場景修改即可。可在 Hierarchy 的 Canvas → Page 查看各頁腳本和 Inspector 引用，無須手動拖曳。

| 計畫任務 | 編輯器位置 | 驗收方式 |
| --- | --- | --- |
| 1、3、18 | Project Settings → Player、Editor。File → Build Settings | 直式、Input Manager (Old)、API 26、ARM64、IL2CPP、Force Text。正式建置首場景為 Main |
| 2 | GoogleTest → Canvas → Page，檢查 GoogleTestPage 與 GoogleFormUploader | 設定後按送出測試，核對表單回覆。未設定不送出 |
| 4–9 | Game → Cube、CameraRig、Canvas → Page → HintArrow | 有 27 塊與 54 張貼紙，空白處起手只改變視角，從色塊起手只轉一層 |
| 10、14、15 | Game → Canvas → Page 的 GameController、GameTimer、SwipeInput | 測試中層滑動、復原、第一步計時、任意視角提示和重來。完成後輸入鎖定 |
| 11、12、16 | Main、Help、Info、Level → Canvas。共用 UIAutoAnim 與 Page 的 PanelFade | 查看兩頁圖解，姓名全空白跳彈窗，三種預設難度和自訂都可進入。自訂輸入 1 或 100 無法開始 |
| 13 | Result → Canvas → Page 的 ResultPage | 檢查姓名、時間、步數、提示次數及個人最佳紀錄。再挑戰時題目相同，統計歸零，離線時可操作 |
| 17 | Learn → Canvas → Page 的 LearnPage | 示範時不可重複啟動，最後回到六面同色 |

Cube Lab → Rebuild scenes 僅供重建，會覆寫八個場景的手動修改。版面產生器在 Assets/Editor/ProjectBuilder.cs 和 ScenePages.cs。自動測試可在 Window → General → Test Runner 分別執行 EditMode 和 PlayMode。畫面測試需要啟用圖形裝置，輸出至 Builds/Preview。

## Google 表單

已接上 RubikCube 表單。建議使用暱稱。只送姓名、難度、步數和整數秒數，不含提示次數。自訂關卡的難度欄會顯示「自訂 10 步」等文字，步數欄仍記錄玩家實際操作次數。欄位集中在 Assets/Scripts/Cloud/GoogleFormConfig.cs。

| 測試目的 | 操作 | 預期 |
| --- | --- | --- |
| Mac 試玩，不送資料 | 每次開啟 Unity 後直接從 Main 開始，選簡易，按提示並沿箭頭拖曳兩次 | Result 顯示「本機試玩，未上傳」 |
| Mac 過關並寫入 | Play 前勾選頂部選單 Cube Lab → 自動上傳遊戲成績，從 Main 完成一局 | 每局結束都送出一筆。測完取消勾選，重開 Unity 也會關閉 |
| 只測表單連線 | 開啟 Assets/Scenes/GoogleTest.unity，按 Play，再按一次「送出測試」 | 每按一次都會真的送出「測試、簡易、1、1」，與自動上傳選單無關 |
| Android 遊戲 | 安裝 Builds/RubikCube.apk，完成一局 | 每局進入 Result 都自動送出，不受編輯器選單影響 |

要確認收件，請在 Google 表單編輯頁的「回覆」分頁核對。斷網或逾時會顯示「上傳失敗，請確認網路」。上傳中可離開成績頁，請求最多持續至原本的 10 秒期限。關閉 App 或失敗時不會自動補送。

## 建置

Unity 的 Android 建置工具會拒絕含中文字的專案路徑。此專案在 macOS 可直接從根目錄執行下列指令。先儲存所有場景，腳本會複製 Assets、Packages、ProjectSettings 到暫時的英文路徑，用 Unity 2022.3.62f3 建置，再將 APK 與日誌放回 Builds。

```bash
python3 Tools/build_android.py all
```

只需遊戲時省略 all。若專案路徑是全英文，也可以選 Cube Lab → Build Android 輸出 Builds/RubikCube.apk，或 Build GoogleTest 輸出獨立測試包 Builds/GoogleTest.apk。兩者使用不同的應用程式識別碼。建置產物不進 Git。真機驗收及錄影清單見 [驗收紀錄](docs/verification.md)。

## 素材

按鈕與面板使用 [Kenney UI Pack 2.0](https://kenney.nl/assets/ui-pack)，授權見 Assets/Art/Kenney/License.txt。字型為 Noto Sans CJK TC，隨附 Assets/Art/Fonts/OFL.txt。點陣背景由專案的 Paper.shader 繪製。
