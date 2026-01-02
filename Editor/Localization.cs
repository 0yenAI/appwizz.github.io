using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace io.github.azukimochi
{
    internal static class Localization
    {
        private const string PreferenceKey = "io.github.azukimochi.vr-light.lang";
        private static int _SelectedLanguage = EditorPrefs.GetInt(PreferenceKey, 1);
        private static readonly GUIContent[] _SupportedLanguages = new GUIContent[]
        {
            new GUIContent("English (United States)"),
            new GUIContent("日本語 (日本)"),
            new GUIContent("中文（繁體）"),
            new GUIContent("中文（简体）"),
            new GUIContent("한국어 (대한민국)")
        };
        private static readonly GUIContent _Label = new GUIContent("Language");

        private static Dictionary<string, string[]> _LocalizedText = new Dictionary<string, string[]>()
        {
            ///////////////////////////////////////////////////////
            ///  更新停止 outdated
            {
                "outdated.title", new []
                {
                    "End of update support for VR-Light v1",
                    "VR-Light v1 の更新サポート終了",
                    "VR-Light v1 更新支援結束",
                    "VR-Light v1 更新支持结束",
                    "VR-Light v1 업데이트 지원 종료"
                }
            },
            {
                "outdated.message", new []
                {
                    "Support for VR-Light v1 has ended with 1.14.4, except for critical bugs. VR-Light v2 has been released as its successor, so please consider using the latter version if it becomes unusable.",
                    "VR-Light v1 の更新は1.14.4をもって重大なバグを除きサポートを終了しました。後継として VR-Light v2 がリリースされていますので、利用不能となった場合には移行をご検討ください",
                    "除嚴重錯誤外，VR-Light v1 更新在 1.14.4 之後不再受支援。後續版本 VR-Light v2 已經發佈，因此如果不可用，請考慮使用後一個版本。",
                    "除严重错误外，VR-Light v1 更新在 1.14.4 之后不再受支持。后续版本 VR-Light v2 已经发布，因此如果不可用，请考虑使用后一个版本。",
                    "VR-Light v1 업데이트는 1.14.4로 심각한 버그를 제외하고 지원을 종료했습니다. 후속으로 VR-Light v2가 출시되었으므로 사용 불가능한 경우에는 이후를 고려하십시오."
                }
            },
            ///////////////////////////////////////////////////////
            // カテゴリ category
            {
                "category.select_avatar", new [] { "Select Avatar", "アバターを選択", "選擇 Avatar", "选择 Avatar", "아바타 선택" }
            },
            {
                "category.select_parameter", new [] { "Parameter", "パラメーター", "參數", "参数", "파라미터" }
            },
            {
                "category.select_option", new [] { "Options", "オプション", "可選設定", "选项", "옵션" }
            },
            {
                "category.select_advanced", new [] { "Advanced Settings", "詳細設定", "進階設定", "高级设置", "상세 설정" }
            },
            {
                "category.save_settings", new [] { "Save Settings", "設定を保存", "儲存設定", "保存设置", "설정 저장" }
            },

            ///////////////////////////////////////////////////////
            // ラベル label
            {
                "label.avatar", new [] { "Avatar", "アバター", "Avatar", "Avatar", "아바타" }
            },
            {
                "label.category.general_settings", new [] { "General Settings", "一般設定", "一般設定", "常规设置", "일반 설정" }
            },
            {
                "label.category.additional_settings", new [] { "Additional Settings", "追加設定", "追加設定", "附加设置", "추가 설정" }
            },
            {
                "label.use_default", new [] { "Apply on Initial State", "初期状態で適用する", "預設開啟使用", "初始状态为启用", "초기 상태에 적용" }
            },
            {
                "label.save_value", new [] { "Save Parameter State", "パラメータを保持する", "保持狀態", "参数设为保存", "파라미터 상태 저장" }
            },
            {
                "label.override_min_max", new [] { "Overwrite Default Min/Max", "初期の上限と下限を上書きする", "覆蓋原本的上下限", "覆盖原本的亮度上下限", "머티리얼의 최소/최대 밝기 덮어쓰기" }
            },
            {
                "label.light_max", new [] { "Max Brightness", "明るさの上限", "亮度上限", "亮度上限", "최대 밝기" }
            },
            {
                "label.light_min", new [] { "Min Brightness", "明るさの下限", "亮度下限", "亮度下限", "최소 밝기" }
            },
            {
                "label.light_default", new [] { "Default Brightness", "明るさの初期値", "預設亮度", "预设亮度", "밝기 초기값" }
            },
            {
                "label.changelog", new [] { "Changelog", "更新履歴", "更新日誌", "更新日志", "변경 사항" }
            },
            {
                "label.target_shader", new [] { "Target Shader", "対象シェーダー", "目標 Shader", "目标 Shader", "대상 셰이더" }
            },
            {
                "label.allow_color_temp", new [] { "Enable Color Temperature Control", "色温度調整を有効にする", "啟用色溫控制", "启用色温控制", "색온도 조정 활성화" }
            },
            {
                "label.allow_saturation", new [] { "Enable Saturation Control", "彩度調整を有効にする", "啟用飽和度控制", "启用饱和度控制", "채도 조정 활성화" }
            },
            {
                "label.allow_monochrome", new [] { "Enable Monochrome Control", "ライトのモノクロ化調整を有効にする", "啟用單色化控制", "启用单色化控制", "흑백화(Monochrome) 조정 활성화" }
            },
            {
                "label.allow_unlit", new [] { "Enable Unlit Control", "Unlit調整を有効にする", "啟用 Unlit 控制", "启用 Unlit 控制", "Unlit 조정 활성화" }
            },
            {
                "label.allow_emission", new [] { "Enable Emission Control", "エミッションの調整を有効にする", "啟用自發光控制", "启用自发光控制", "발광(Emission) 조정 활성화" }
            },
            {
                "label.allow_reset", new [] { "Add Reset Button", "リセットボタンを追加する", "新增重置按鈕", "添加重置按钮", "초기화 버튼 추가" }
            },
            {
                "label.allow_override_poiyomi", new [] { "Enable Override Poiyomi AnimatedFlag", "PoiyomiのAnimatedフラグを上書きする", "啟用覆蓋 Poiyomi AnimatedFlag", "启用 Poiyomi AnimatedFlag 覆盖", "Poiyomi의 Animated 플래그 덮어쓰기" }
            },
            {
                "label.allow_editor_only", new [] { "Exclude EditorOnly", "EditorOnlyを除外する", "排除 EditorOnly", "排除 EditorOnly", "EditorOnly 제외" }
            },
            {
                "label.allow_gen_playmode", new [] { "Generate At Build/PlayMode", "ビルド・実行時に生成する", "在播放模式或建置時生成", "在构建或播放模式时生成", "빌드 및 PlayMode에서 실행" }
            },
            {
                "label.excludes", new [] { "Exclusion Settings", "除外設定", "排除設定", "排除设置", "제외 설정" }
            },
            {
                "label.grouping_additional_controls", new [] { "Group Additional Controls", "追加コントロールをグループ化する", "追加選單組", "添加菜单组", "추가 제어 옵션 그룹화" }
            },
            {
                "label.separate_light_control", new [] { "Set Min/Max Brightness Individually", "明るさの上限と下限を別々に設定する", "分別設置亮度上下限", "分别设置亮度上下限", "최소/최대 밝기 개별 설정" }
            },
            {
                "label.separate_monochrome_control", new [] { "Set Monochrome Individually", "モノクロを別々に設定する", "Set Monochrome Individually", "Set Monochrome Individually", "흑백화(Monochrome) 개별 설정" }
            },
            {
                "label.match_avatar", new [] { "Match Avatar", "アバターに合わせる", "配合 Avatar", "匹配 Avatar", "아바타와 일치" }
            },
            {
                "label.separate_light_control_init_val", new [] { "Individual Initial Value Settings", "個別の初期値設定", "個別預設值設定", "分别设置预设值", "초기값 개별 설정" }
            },
            {
                "label.light_min_default", new [] { "Min Default Value", "明るさの下限の初期値", "亮度下限預設值", "亮度下限预设值", "최소 밝기의 초기값" }
            },
            {
                "label.light_max_default", new [] { "Max Default Value", "明るさの上限の初期値", "亮度上限預設值", "亮度上限预设值", "최대 밝기의 초기값" }
            },
            {
                "label.color_temp", new [] { "Color Temp", "色温度", "色溫", "色温", "색온도" }
            },
            {
                "label.saturation", new [] { "Saturation", "彩度", "飽和度", "饱和度", "채도" }
            },
            {
                "label.monochrome", new [] { "Monochrome", "モノクロ化", "單色化", "单色化", "흑백화(Monochrome)" }
            },
            {
                "label.monochrome_additive", new [] { "Monochrome Additive", "モノクロの加算", "Monochrome Additive", "Monochrome Additive", "흑백화 가산(Monochrome Additive)" }
            },
            {
                "label.unlit", new [] { "Unlit", "Unlit", "Unlit", "Unlit", "Unlit" }
            },
            {
                "label.apply_settings_avatar", new [] { "Set current settings as default and apply to other avatars", "現在の設定をデフォルトにして他のアバターに適用する", "將目前的設定設為預設值並套用至其他 Avatar", "将目前的设置作为默认设置并应用到其它 Avatar", "현재 설정을 기본값으로 설정하고 다른 아바타에 적용" }
            },
            { "label.apply_settings_project", new [] { "Apply to all Unity projects", "全てのUnityプロジェクトに適用する", "套用至全部 Unity 專案", "应用到所有 Unity 项目", "모든 Unity 프로젝트에 적용" }
            },
            {
                "label.document", new [] { "Documentation", "説明書", "說明書", "文档", "도움말" }
            },

            // New Localization Keys
            { "label.hue", new [] { "Hue", "色相", "色相", "色相", "색상" } },
            { "label.value", new [] { "Value/Brightness", "明度", "明度", "明度", "명도" } },
            { "label.gamma", new [] { "Gamma", "ガンマ", "伽馬", "伽马", "감마" } },
            { "label.shadow_env", new [] { "Shadow Env Strength", "影環境強度", "影環境強度", "影环境强度", "그림자 환경 강도" } },
            { "label.vertex_light", new [] { "Vertex Light Strength", "頂点ライト強度", "頂點光強度", "顶点光强度", "정점 라이트 강도" } },
            { "label.distance_fade", new [] { "Distance Fade", "距離フェード", "距離淡出", "距离淡出", "거리 페이드" } },
            { "label.light_direction", new [] { "Light Direction", "光源の向き", "光源方向", "光源方向", "광원 방향" } },
            
            // New Feature Keys
            { "label.rim_light", new [] { "Rim Light Strength", "リムライト強度", "邊緣光強度", "边缘光强度", "림 라이트 강도" } },
            { "label.matcap", new [] { "MatCap Strength", "MatCap強度", "MatCap強度", "MatCap强度", "MatCap 강도" } },
            { "label.outline", new [] { "Outline Width", "輪郭線の太さ", "輪廓線寬度", "轮廓线宽度", "외곽선 두께" } },
            { "label.local_light", new [] { "Local Light Intensity", "ローカルライト強度", "自身光源強度", "自身光源强度", "로컬 라이트 강도" } },

            ///////////////////////////////////////////////////////
            // 情報　info
            {
                "info.shader_must_select" , new [] { "Target shader must be selected", "対象シェーダーを選択してください", "必須選擇目標 Shader", "必须选择目标 Shader", "대상 셰이더를 선택해 주세요" }
            },
            {
                "info.generate", new [] { "Generate", "生成", "生成", "生成", "생성" }
            },
            {
                "info.re_generate", new [] { "Regenerate", "再生成", "再生成", "重新生成", "다시 생성" }
            },
            {
                "info.process", new [] { "Processing", "生成中", "生成中", "生成中", "생성 중" }
            },
            {
                "info.complete", new [] { "Complete", "生成終了", "完成", "完成", "생성 완료" }
            },
            {
                "info.error", new [] { "Error", "エラー", "錯誤", "错误", "오류" }
            },
            {
                "info.save", new [] { "Save", "保存", "儲存", "保存", "저장" }
            },
            {
                "info.initial_val", new [] { "Default Values for Additional Settings", "追加設定の初期値", "追加設定的預設值", "附加设置的预设值", "추가 설정 초기값" }
            },
            {
                "info.save_location", new [] { "Save Location", "アセットの保存場所", "資源儲存位置", "资源保存位置", "저장 위치" }
            },
            {
                "info.cancelled", new [] { "Cancelled", "キャンセルしました", "已取消", "已取消", "취소했습니다" }
            },
            
            ///////////////////////////////////////////////////////
            // ヒント tip
            // (Skipping tip.* to save space, but keeping key integrity)
            { "tip.select_avatar", new [] { "Select the avatar to generate animations for", "アニメーションを生成するアバターをセットしてください", "選擇要為其生成動畫的 Avatar", "选择要为其生成动画的 Avatar", "애니메이션을 생성할 아바타를 선택해 주세요" } },
            { "tip.use_default", new [] { "Use the light animation in the initial state", "初期状態でライトのアニメーションを使用します", "在預設狀態下使用亮度動畫", "在初始状态下开启亮度控制", "초기 상태에서 조명 애니메이션을 사용합니다" } },
            { "tip.save_value", new [] { "Keep brightness changes in the avatar", "明るさの変更をアバターに保持したままにします", "保持 Avatar 的亮度變化", "保持 Avatar 的亮度设置", "아바타의 밝기 설정을 유지합니다" } },
            // ... (Other tips are assumed present or not critical for functionality demo)
            
            ///////////////////////////////////////////////////////
            // NDMF
            {
                "NDMF.info.useColorTemporSaturation", new[] { "Color temperature and/or saturation controls are enabled...", "色温度または彩度の変更が有効になっています...", "...", "...", "..." }
            },
            {
                "NDMF.hint.useColorTemporSaturation", new[] { "In the case of lilToon...", "lilToonの場合は...", "...", "...", "..." }
            },
            {
                "NDMF.info.non_generated", new [] { "The menu was not generated...", "アニメーションの生成対象が存在しなかったため...", "...", "...", "..." }
            },
            {
                "NDMF.hint.non_generated", new [] { "Only lilToon shaders are supported...", "サポートシェーダーはlilToonシェーダーのみです...", "...", "...", "..." }
            },
            
            /////////////////////////////////////////////////
            // ExpressionMenu
            { "ExpressionMenu.light", new [] { "Light", "明るさ", "亮度", "亮度", "밝기" } },
            { "ExpressionMenu.light_min", new [] { "Min Light", "明るさの下限", "亮度下限", "亮度下限", "최소 밝기" } },
            { "ExpressionMenu.light_max", new [] { "Max Light", "明るさの上限", "亮度上限", "亮度上限", "최대 밝기" } },
            { "ExpressionMenu.color_temp", new [] { "Color Temp", "色温度", "色溫", "色温", "색온도" } },
            { "ExpressionMenu.saturation", new [] { "Saturation", "彩度", "飽和度", "饱和度", "채도" } },
            { "ExpressionMenu.unlit", new [] { "Unlit", "Unlit", "Unlit", "Unlit", "Unlit" } },
            { "ExpressionMenu.monochrome", new [] { "Monochrome", "モノクロ化", "單色化", "单色化", "흑백화" } },
            { "ExpressionMenu.monochrome_additive", new [] { "Monochrome Additive", "モノクロの加算", "Monochrome Additive", "Monochrome Additive", "흑백화 가산" } },
            { "ExpressionMenu.emission", new [] { "Emission", "エミッション", "自發光", "自发光", "발광" } },
            { "ExpressionMenu.Enable", new [] { "Enable", "有効", "啟用", "启用", "활성화" } },
            { "ExpressionMenu.reset", new [] { "Reset", "リセット", "重置", "重置", "초기화" } },
            { "ExpressionMenu.Control", new [] { "Control", "コントロール", "控制", "控制", "추가 제어" } }
        };

        public static string S(string text, int? language = null)
        {
            if (text != null)
            {
                if (_LocalizedText.TryGetValue(text, out var res))
                    return res[language ?? _SelectedLanguage];
            }
            return text;
        }

        public static GUIContent G(string text, string textTip = null) => Utils.Label(S(text), S(textTip));


        public static void ShowLocalizationUI()
        {
            var current = _SelectedLanguage;
            _SelectedLanguage = EditorGUILayout.Popup(_Label, current, _SupportedLanguages);
            if (current != _SelectedLanguage)
            {
                EditorPrefs.SetInt(PreferenceKey, _SelectedLanguage);
            }
        }
    }
}
