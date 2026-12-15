> 0.11.0: рендеринг использует штатный Unity Mesh API и текущий URP 17.0.3. Clipper2 не импортирован из-за недоступности загрузки. Shapely применяется только в независимом Python-скрипте проверки контуров, не входит в APK.

# Tram.io 0.10.0 — реестр зависимостей и интеграций

## Базовая политика
Android 11/API 30, ARM64/IL2CPP, Unity 6.0 LTS, GLES3. Офлайн. Без рекламных/аналитических SDK, логина, облачных сохранений. Используем лицензированные алгоритмы клонов из ThirdParty/REUSE.md и готовые библиотеки вместо дублирования. Не добавляем пакеты без реальной интеграции и проверок. Пакеты редактора не обязательно включаются в APK; итоговый манифест и нативные библиотеки проверяются отдельно.

## Активные зависимости (Packages/manifest.json)
| Пакет | Версия | Назначение |
|---|---|---|
| com.unity.render-pipelines.universal | 17.0.3 | URP, пока ручная настройка Asset |
| com.unity.test-framework | 1.4.5 | EditMode/PlayMode |
| com.unity.modules.imgui | 1.0.0 | текущий интерфейс, удалить после миграции при отсутствии ссылок |
| com.unity.modules.physics | 1.0.0 | примитивы/коллайдеры Unity |
| com.unity.modules.audio | 1.0.0 | локальные звуковые ресурсы |

## Приоритетные кандидаты (не установлены)
| Компонент | Версия для проверки | Источник / лицензия | Интеграция и критерий |
|---|---|---|---|
| Clipper2 | 2.0.0 | https://github.com/AngusJohnson/Clipper2 ; Boost Software License 1.0 | C# / .NET Standard; закрепить tag, добавить исходники с лицензией или совместимую DLL; union/offset/triangulation, тест отверстий, площадей, самопересечений, IL2CPP |
| LibTessDotNet | резерв после тестов Clipper2 | https://github.com/speps/LibTessDotNet ; проверить полный LICENSE | Только если триангуляция Clipper2 не удовлетворит требованиям; не ставить обе без причины |
| com.unity.cinemachine | 3.1.5 | https://docs.unity3d.com/ja/6000.0/Manual/com.unity.cinemachine.html | Перенос Follow/zoom, отсутствие рывков, safe-area; не оставить два управляющих камерой модуля |
| com.unity.inputsystem | 1.17.0 | https://docs.unity3d.com/ja/6000.0/Manual/com.unity.inputsystem.html | Свайп, мышь/клавиатура, EventSystem; временно Both, после миграции удалить legacy |
| com.unity.ugui | 2.0.x, выбрать через Registry | https://docs.unity3d.com/ja/6000.0/Manual/com.unity.ugui.html | Canvas + TMP (в Unity UI 2.x); не подключать отдельно устаревший TMP без проверки; кириллица, safe-area, мини-карта, навигация |
| com.unity.splines | 2.8.2 | https://docs.unity3d.com/kr/6000.0/Manual/com.unity.splines.html | След и сочленения, сравнить с MotionHistory/LineRenderer; не заменять механическую траекторию красивой, но неправильной кривой |
| DOTween free | стабильный пакет, версию закрепить после получения | https://dotween.demigiant.com/license.php ; условия бесплатной версии | Анимации меню/захвата, cancel при выходе, без Pro |
| com.unity.cloud.gltfast | совместимый стабильный релиз через Registry | https://github.com/Unity-Technologies/com.unity.cloud.gltfast ; Apache-2.0 | Импорт GLB в редакторе и native prefab; не загружать модели в рантайме из сети; проверка лишних разрешений |
| Noto Sans | выбрать официальный релиз | https://github.com/notofonts/latin-greek-cyrillic ; OFL-1.1 | Локальный кириллический атлас TMP, сохранить лицензию; шрифт пока не включён |

## Условные пакеты (по результату измерений)
- Burst 1.8.26 (https://docs.unity3d.com/cn/6000.0/Manual/com.unity.burst.html), Collections/Jobs: только после профилирования CPU; первоначально оставить небольшую сетку и 6 участников. Не переносить managed-коллекции в Jobs без реальной необходимости.
- Adaptive Performance 5.1.6 (https://docs.unity3d.com/kr/6000.0/Manual/com.unity.adaptiveperformance.html): проверка провайдера на смартфоне; fallback 60/30 FPS и изменение разрешения рендера, не скорости симуляции.
- Memory Profiler, Profile Analyzer (1.4.2), Performance Testing, Unity Profiler/Frame Debugger: редактор/разработка, профили CPU/GPU, p95/p99, GC, память; https://docs.unity.com/en-us/engine/6000.0/manual/analysis/performance-profiling-tools
- Unity Particle System и AudioMixer, ObjectPool<T>, MeshData API: штатные API прежде сторонних замен.
- Не нужны: сетевые SDK (Mirror/Photon/Netcode), Addressables для маленького локального набора, Unity Ads/Analytics, облака, ONNX/Inference Engine до доказанной потребности в нейросетях, физический движок для логики сеточных столкновений, ECS/DOTS как полная миграция.

## Миграция и контроль
1. Кандидат редактора 6000.0.86f1: https://unity.com/releases/editor/whats-new/6000.0.86f1 . Сначала импорт и тесты на отдельной копии. Текущий pin 6000.0.23f1 старее минимального 6000.0.38f1 с поддержкой 16-КБ страниц; https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/android/introducing/requirements-and-compatibility . Проверить ELF alignment и zip alignment на фактическом APK, а также запуск на Android 15+ с 16-КБ страницами. Не считать поддержку гарантированной только по версии Unity.
2. Обновить URP до подходящей версии из редактора, создать URP Asset, закрепить package-lock, проверить материалы и тени. Пока изменения ProjectVersion/manifest не применены.
3. Устанавливать по одному интеграционному пакету на блок, запускать EditMode/PlayMode, проверять сборку, размеры, разрешения, лицензии и транзитивные пакеты. Не добавлять движок из неизвестного форка или пакет с непроверенной лицензией.
4. Кандидаты по документации, а не проверенная матрица совместимости: в среде разработки Unity отсутствует. Версии, если не подтверждены редактором, не обещают совместимости между собой.
