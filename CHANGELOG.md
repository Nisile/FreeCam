# Changelog

## 1.0.0 — 2026-12-27

First public release.

- Free camera built on the game's own camera (`CameraRigController.SetOverrideCam` +
  `ICameraStateProvider`) — no second camera and no extra render passes.
- Movement: `WASD`, `Space`/`E` up, `Ctrl`/`Q` down, `Shift` to boost, `Shift` + scroll for
  speed, `Alt` + scroll for FOV, `R` + mouse to roll, `F` to reset roll.
- Blocks player input and hides the HUD/crosshair while FreeCam is active.
- Disables character fade near the camera.
- Automatic world freeze when FreeCam is enabled (singleplayer), manual freeze with `F7`
  and single-frame step with `Right Arrow`.
- Interactable outline toggle (`Up Arrow`).
- Monster spawn toggle (`Down Arrow`) via the `director_combat_disable` convar.
- Photo chroma key: `F9` places/removes a flat screen, `F10` cycles five colours.
- Compact debug overlay (`F8`).
- Keybinds and settings via the config file; with RiskOfOptions installed, also via the
  in-game Mod Options menu.

### Русский

**1.0.0 — 27.12.2026**

Первый публичный релиз.

- Свободная камера на штатной камере игры (`CameraRigController.SetOverrideCam` +
  `ICameraStateProvider`) — без второй камеры и лишних проходов рендера.
- Полёт: `WASD`, `Space`/`E` вверх, `Ctrl`/`Q` вниз, `Shift` — ускорение,
  `Shift` + колесо — скорость, `Alt` + колесо — FOV, `R` + мышь — крен, `F` — сброс крена.
- Блокировка управления персонажем и скрытие HUD/прицела на время FreeCam.
- Отключение затухания моделей рядом с камерой.
- Автоматическая заморозка мира при включении FreeCam (одиночная игра), ручная заморозка
  по `F7` и покадровый шаг по `Стрелка вправо`.
- Переключатель обводки интерактивных объектов (`Стрелка вверх`).
- Переключатель спавна мобов (`Стрелка вниз`) через конвар `director_combat_disable`.
- Хромакей для фото: `F9` ставит/убирает однотонный экран, `F10` переключает пять цветов.
- Компактный debug-оверлей (`F8`).
- Настройка клавиш и параметров через конфиг, при установленном RiskOfOptions — через
  игровое меню Mod Options.
