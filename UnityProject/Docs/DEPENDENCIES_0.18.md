# Tram.io 0.18.0 — ревизия зависимостей и сборки

Применять после 0.17.5: `python3 Upgrades/0.18.0/apply.py /path/to/UnityProject`.
В репозитории сохраняется патч, а не полный Unity-проект.

## Фактическое состояние
Unity 6000.0.23f1; семь прямых зависимостей: URP 17.0.3, uGUI 2.0.0, Test Framework 1.4.5, IMGUI/Physics/Audio/ImageConversion 1.0.0. Lock-файла нет. В Assets не обнаружены DLL/SO/AAR/JAR. Это инвентаризация исходников, не полный SBOM сборки. Старые MIT-уведомления сохранены. Новых пакетов нет.

## Решения по интеграции
| Компонент | Решение |
|---|---|
| URP / uGUI | Сохранить; обновить вместе с редактором, проверить материалы и фиксированный вид сверху |
| Clipper2 C# | Пилот для геометрии, не менять сеточные правила; BSL-1.0, .NET Standard 2.0, закрепить проверенный tag и SHA; учесть неопределённость сопровождения C# |
| LibTessDotNet | Резерв, не дублировать Clipper2 |
| Burst 1.8.31 / Collections 2.6.3 | Кандидаты по документации Unity 6.0; только после замера и сравнения результатов |
| Input System | Поэтапная миграция жестов и EventSystem после тестов; не устанавливать параллельно без плана |
| TMP в Unity UI / Noto Sans | Кириллица, локальный атлас, лицензия шрифта; не добавлять старый отдельный TMP-пакет вслепую |
| Performance Testing 3.7.0 / Memory Profiler 1.2.1 / Profile Analyzer 1.5.0 / Android Logcat 1.5.0 | Кандидаты инструментов разработки, не runtime-функции; проверить разрешение версий |
| Cinemachine / Splines / DOTween | Отложить: фиксированная камера и собственные траектории уже работают на уровне исходников |
| glTFast | Только редакторский импорт при наличии новых лицензированных моделей |
| Adaptive Performance | Не дублировать существующее качество до проверки провайдера и измерений |
| Ads / Analytics / UGS / сетевые SDK | Исключить из автономной игры |

## Миграция и защита сборки
Кандидат редактора 6000.0.87f1, не установлен. Unity указывает 6000.0.38f1 как нижнюю границу поддержки 16-КБ страниц Android. На отдельной копии открыть проект обновлённым редактором, разрешить совместимый URP и пакеты, обновить утверждённые версии в политике, сохранить реальный packages-lock.json, запустить EditMode/PlayMode. Проверить ELF/ZIP alignment на реальном APK, запуск на Android 11 и Android 15+ с 16-КБ страницами. Не повышать minSdk 30. Не генерировать фиктивный lock-файл.

Добавлен Tools/audit_dependencies.py: сравнение прямых версий с явным baseline, запрет ряда сетевых/рекламных пакетов и неутверждённых источников, проверка записей lock. --strict блокирует сборку при отсутствии lock или неподходящей линии редактора. Это ограниченный статический контроль, не аудит CVE, лицензий или сетевого поведения. Исправлен конфликт старых имён APK: единый Builds/TramIO-arm64.apk; перед сборкой старый файл удаляется; versionCode вычисляется из версии приложения (18000 для 0.18.0).

Источники проверены 14.12.2026:
- https://unity.com/releases/editor/whats-new/6000.0.87f1
- https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/android/introducing/requirements-and-compatibility
- https://developer.android.com/guide/practices/page-sizes
- https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.burst.html
- https://docs.unity3d.com/cn/6000.0/Manual/com.unity.collections.html
- https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.test-framework.performance.html
- https://github.com/AngusJohnson/Clipper2
- https://github.com/AngusJohnson/Clipper2/discussions/1118

Unity отсутствует; резолв пакетов, C# и APK не проверены. APK и ZIP не создавались. Вид строго сверху, Android 11+, офлайн и существующие правила сохранены.
