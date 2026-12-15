# Android acceptance checklist — 0.9.1

Status: not executed on a phone. Do not tag 1.0 until passed.

1. Unity 6000.0.23f1 (or compatible updated 6.0 patch), Android Build Support with SDK/NDK/OpenJDK; open project, use legacy Input Manager or Both. Configure URP asset in Graphics and Quality (see README); run Prepare playable scene. Run all EditMode tests.
2. Android Build Profiles → switch to Android. Tram.io → Build Android APK (ARM64, GLES3, IL2CPP, Android 11 minimum (API 30), debug keystore for private sideloading). First build requires editor license and package/tool downloads. APK itself needs no network. Verify output and inspect merged manifest with Tools/check_apk.sh; check signing with apksigner verify. The release keystore for later distribution is out of scope.
3. Install with adb install -r Builds/TramIO-0.9.1-arm64.apk. Use airplane mode, test cold launch and all features. Deny any unexpected permission. Check Russian glyphs and touch steering, sound/vibration, no network/ads, pause/resume, rotation lock, return from Android home and lock screen.
4. Play each of 13 arenas, verify starts, capture, collisions, boosts, result, repeat. Check 6 tram models and imported prefab fallback; inspect moving joints and rounded territory geometry. Verify all six sounds and toggles. Repeat 20 matches; inspect memory after warm-up and after each return to garage. Test user records survive restart. No difficulty settings.
5. On a development build only, use Unity Profiler CPU/GPU/Rendering/Memory; custom markers TramIO.Minimap and TramIO.Territories. Compare against 0.8.0 on identical settings/device, 5 minutes per run, same test scenario, both cold and warm. Capture main-thread/GPU frame time, GC Alloc, draw calls, peak PSS (adb shell dumpsys meminfo local.tramio.game), temperature and power. Aim for 60 FPS in match (16.7 ms frame budget), 30 FPS in idle garage/pause. Averages alone insufficient: capture p95/p99 and visible stutter. No measured improvement asserted before profiling.
6. Release APK (non-development): verify offline again, signature and manifest, record device/OS/build version/results. If target refresh rate 60 cannot be sustained, profile first; do not alter game speed or add difficulty.

## Commands (Linux/macOS with Unity installed)

    export UNITY_EDITOR=/path/to/Unity
    ./Tools/test_editmode.sh
    ./Tools/build_android.sh
    export APKANALYZER=/path/to/android-sdk/cmdline-tools/latest/bin/apkanalyzer
    ./Tools/check_apk.sh

Windows: use Unity GUI menu and Test Runner, then run `apkanalyzer.bat manifest permissions <apk>`.

## 0.10.3 — пользовательские карты / импорт
- В гараже открыть редактор. Проверить рисование пальцем, непрерывную линию, ластик и кисть; поворот/сворачивание не должны запускать матч. Проверить, что отмена сохраняет прежнюю карту.
- Импортировать локальный прозрачный PNG, затем непрозрачный чёрный силуэт на белом; проверить ориентацию, масштаб и предпросмотр. Отменить системный picker. Проверить отказ на PNG >4 МиБ, >2048 пикселей по стороне, повреждённый или переименованный JPEG. Убедиться, что широких разрешений нет.
- Отклонить пустую, разъединённую и узкую карту без стартов; сохранённая предыдущая карта не должна измениться. Сохранить валидную, перезапустить приложение и начать матч; проверить границу, мини-карту, бонусы, 6×49 стартовых клеток, рекорд и историю. Выбор обычной арены отключает пользовательскую, но сохраняет её в редакторе.
- Копировать TA1, очистить черновик, вставить код и проверить идентичность формы. После смены рисунка рекорд новой формы должен быть отдельным.
- Проверить Android 11 и современную ARM64 систему, возврат из SAF и отсутствие ошибок JNI/Gradle. Это критерии, а не уже пройденные тесты.

## Дополнительная приёмка 0.10.4
- Проверить миграцию старой карты, сохранение двух разных масок, повторное сохранение без дубликата, отказ при 32 картах и удаление выбранной арены.
- Проверить все четыре режима, паузу/возврат, отсутствие изменения статистики наблюдателя и переключение камеры при гибели бота.
- В бесконечном режиме проверить задержку возрождения, отсутствие перезаписи владения и следов, отсутствие места, гибель игрока и повтор матча.
- Проверить галерею после более чем 20 матчей и после перезапуска, все три варианта камеры.
