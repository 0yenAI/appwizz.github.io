# VR-Light

**VR-Light** は、VRChatアバター向けに lilToon シェーダーの明るさや色調を、アクションメニューから非破壊かつリアルタイムに制御するためのツールです。  
Modular Avatar を前提としており、アバターのFXレイヤーを直接編集することなく、安全に導入可能です。

> **Note**: 本ツールは `Light Limit Changer v1` のアーキテクチャをベースに、機能を大幅に拡張し **lilToon専用** に最適化したモデルです。

### ✨ 主な機能

アバターのメニュー（Radial Puppet）から以下の項目をリアルタイムに操作できます：

#### 基本制御
*   **明るさ (Light Min/Max)**: 下限と上限を個別に、あるいは一括で制御。
*   **色温度 (Color Temperature)**: 暖色・寒色の切り替え。
*   **彩度 (Saturation)**: 色の鮮やかさを調整。
*   **モノクロ化 (Monochrome)**: アバターを白黒にする演出。
*   **Unlit化**: ライティングの影響をカットし、常に明るい状態を維持。
*   **Emission**: 発光強度の調整（エミッション設定のあるマテリアルのみ）。

#### 高度な制御 (VR-Light 限定)
lilToonのポテンシャルを最大限に引き出すパラメーターを追加しました：
*   **色相 (Hue)**: アバターの色味をぐるっと変更。
*   **明度 (Value/Brightness)**: HSVベースの明度補正。
*   **ガンマ (Gamma)**: 質感を変えずに明るさを微調整。
*   **影環境強度 (Shadow Env Strength)**: 環境光による影の濃さを手元でコントロール。
*   **頂点ライト強度 (Vertex Light Strength)**: ワールドの頂点ライトの影響度を調整。
*   **距離フェード (Distance Fade)**: カメラとの距離による透明度・フェードを制御。
*   **光源の向き (Light Direction)**: 疑似的に光源を水平360度回転。影の落ち方を自由に変更できます。

### 🛠 必要要件
*   VRChat SDK 3.0 (Avatars)
*   Modular Avatar (最新版推奨)
*   lilToon Shader (専用)

### ⚠️ 注意事項
*   **lilToon専用**: 他のシェーダー（Poiyomi, Sunao等）は動作対象外です。
*   **メニューのグループ化**: 機能が多いため、デフォルトで「Control」サブメニュー内に配置されるようになっています（設定で変更可能）。

### 📄 ライセンス
All rights reserved by Kai AppaWizz

### 🔗 リンク
*   [ドキュメント (LLC共通)](https://azukimochi.github.io/LLC-Docs/)
*   [開発元 (Original LLC)](https://github.com/Azukimochi/LightLimitChangerForMA)
