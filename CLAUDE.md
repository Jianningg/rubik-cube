# 魔術方塊開發摘要

工作區未附原始 CLAUDE.md。本摘要依 docs 設計及計畫整理，原始文件留在 RubikCubedoc。

- Unity 2022.3.62f3、Built-in 3D、舊版 Input Manager、uGUI、Force Text。
- 直式 1080×1920、Match 0.5，兼容 960×1280。Android API 26 以上、IL2CPP、ARM64。
- 一人開發，時程與範圍見 docs。使用繁體中文註解、Coroutine，保持課堂可解釋的寫法。
- 所有轉動經 CubeRotator.RequestMove，步驟記錄使用世界面。
- 雲端只使用使用者提供的表單設定。未經確認不要推送至 GitHub。
