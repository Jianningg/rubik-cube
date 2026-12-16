# 魔術方塊開發摘要

工作區未附原始 CLAUDE.md。本摘要依 docs 設計及計畫整理，原始文件留在 RubikCubedoc。

- Unity 2022.3.62f3、Built-in 3D、舊版 Input Manager、uGUI、Force Text。
- 直式 1080×1920、Match 0.5，兼容 960×1280。Android API 26 以上、IL2CPP、ARM64。
- 一人開發，時程與範圍見 docs。使用繁體中文註解、Coroutine，保持課堂可解釋的寫法。
- 所有轉動經 CubeRotator.RequestMove，步驟記錄使用世界面。
- 雲端只使用使用者提供的表單設定。未經確認不要推送至 GitHub。

## 進度

- [x] 八個場景、3D 方塊、全流程、滑動、提示、復原及學習示範。
- [x] 自訂打亂 2～99 步、轉面示範選單、遊戲中回首頁與回關卡、退出和重來前確認。
- [x] 同題重玩、本機個人最佳紀錄、背景暫停、音效及 Android 震動開關。
- [x] 遊戲改為手勢操作，支援三種中層、空白處 360° 自由旋轉、雙擊回正與貼紙方向提示。
- [x] EditMode 62 項與 PlayMode 15 項通過。詳見 docs/verification.md。
- [x] 編輯器 GoogleTest 單筆驗證已收到 Google 確認。日常編輯器試玩預設不自動上傳，測完整上傳流程時勾選 Cube Lab → 自動上傳遊戲成績。
- [x] MAR-LX2 首頁、材質、自訂 10 步、同題重玩、背景暫停、退出確認、自由旋轉、雙擊回正、三種中層與箭頭提示實測。
- [ ] Android 各關卡完整結算、音效與震動手感、桌面圖示及錄影。
- [ ] GitHub 備份，待明確確認。
- [x] 已產生及驗證遊戲和 GoogleTest 兩個 Android 安裝包。
