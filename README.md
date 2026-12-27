# FreeCam

A lightweight free camera for Risk of Rain 2: take photos, explore levels and shoot
without losing FPS.

The mod does not create a second camera or add extra render passes. Instead, it takes
over the game's own camera through `CameraRigController.SetOverrideCam` and
`ICameraStateProvider` — the same mechanism the game uses for cutscenes. The frame cost
stays the same as in normal play.

> **Authorship disclosure:** this mod was created entirely by AI — all code was generated
> by an AI assistant; the author did not write any code by hand. The author's role was
> setting requirements, in-game testing and publishing. The source code is open under the
> MIT license.

## Features

- Free camera flight: movement, boost, look sensitivity, FOV and roll.
- Automatic world freeze when FreeCam is enabled in singleplayer, plus frame-by-frame stepping.
- Player control is blocked and the HUD/crosshair can be hidden while the camera is active.
- Character fade near the camera is disabled — characters no longer disappear up close.
- Toggle for interactable outlines near the player.
- Toggle for monster spawning via the game's `director_combat_disable` convar.
- Photo chroma key: a flat single-colour screen (green, blue, magenta) placed in front of the camera.
- Compact debug overlay.
- All toggle keys and settings are configurable in the config file; with
  [RiskOfOptions](https://thunderstore.io/package/Rune580/Risk_Of_Options/) installed they
  are also available in the in-game Mod Options menu.

## Requirements

- Risk of Rain 2
- [BepInExPack 5.4.2122+](https://thunderstore.io/package/bbepis/BepInExPack/)
- Optional: [RiskOfOptions](https://thunderstore.io/package/Rune580/Risk_Of_Options/) 2.8.6+

## Installation

FreeCam is distributed only via Thunderstore. Find FreeCam on Thunderstore and install it
into your profile with r2modman / Thunderstore Mod Manager (or the website's install
button) — the BepInExPack dependency is installed automatically.

After launch, the BepInEx log should contain `FreeCam 1.0.0 loaded`.

## Controls

| Key | Action |
|---|---|
| `F6` | turn FreeCam on / off (in singleplayer the world is frozen immediately) |
| `F7` | freeze / unfreeze the world manually (singleplayer only) |
| `Right Arrow` | advance the frozen world by one frame |
| `F` | reset camera roll (level the horizon) |
| `Up Arrow` | turn interactable outlines on / off |
| `Down Arrow` | turn monster spawning on / off |
| `F8` | show / hide the debug overlay |
| `F9` | place / remove the chroma-key screen |
| `F10` | cycle chroma-key colour: `#00FF00` → `#00B140` → `#0000FF` → `#0047BB` → `#FF00FF` |
| `W` `A` `S` `D` | move |
| `Space` / `E` | move up |
| `Ctrl` / `Q` | move down |
| `Shift` | boost |
| `Shift` + scroll | flight speed |
| `Alt` + scroll | field of view (FOV) |
| Mouse | look around |
| `R` + mouse | roll the camera around its view axis |

The toggles (`F6`–`F10`, the arrow keys and `F` for roll reset) work at any time, including
outside FreeCam, and can be rebound in the config (`[Controls]`) or in RiskOfOptions.
Movement keys are hard-coded and cannot be rebound.

## Configuration

File: `BepInEx/config/com.nisile.freecam.cfg`.

- `[Controls]` — toggle keybinds.
- `[Movement]` — base speed, boost multiplier, look sensitivity, invert Y, scroll speed step,
  roll sensitivity and invert roll.
- `[Camera]` — FOV step and hide HUD.
- `[ChromaKey]` — chroma-key placement distance.
- `[Debug]` — whether the debug overlay is shown at startup.

With RiskOfOptions installed, all settings and keybinds are available in the Mod Options
menu and changes apply immediately.

## Notes

- The mod is client-side: in multiplayer only you see the free camera. World freeze works
  in singleplayer only — in multiplayer FreeCam turns on without freezing. The outline and
  monster-spawn toggles are intended for singleplayer or when you are the host.
- The chroma-key screen stays in the world where it was placed: after `F9` you can fly
  around it and shoot the character between the camera and the screen. Pressing `F9` again
  removes the screen, `F10` changes its colour.
- Outline and monster spawning are independent toggles: entering or leaving FreeCam does
  not change their state.
- To keep interactions with chests, shrines, etc. working, the mod does not disable
  `InteractionDriver`; it only removes its handler from
  `OutlineHighlight.onPreRenderOutlineHighlight` while the outline is turned off.

## License

MIT — see [LICENSE](LICENSE).

---

# FreeCam (Русский)

Свободная камера для Risk of Rain 2: фото, осмотр уровней и съёмка без потери FPS.

Мод не создаёт вторую камеру и не добавляет лишних проходов рендера. Он перехватывает
управление штатной камерой игры через `CameraRigController.SetOverrideCam` и
`ICameraStateProvider` — тот же механизм, который игра использует в катсценах.
Стоимость кадра остаётся такой же, как в обычной игре.

> **Об авторстве:** мод создан исключительно силами ИИ — весь код сгенерирован
> ИИ-ассистентом, автор не писал код вручную. Роль автора: постановка задач,
> тестирование в игре и публикация. Исходный код открыт под лицензией MIT.

## Возможности

- Свободный полёт камеры: движение, ускорение, чувствительность, FOV и крен.
- Автоматическая заморозка мира при включении FreeCam в одиночной игре и покадровый шаг.
- Блокировка управления персонажем и возможность скрыть HUD/прицел, пока камера активна.
- Отключение затухания моделей рядом с камерой — персонаж не исчезает вблизи.
- Переключатель обводки интерактивных объектов рядом с игроком.
- Переключатель спавна мобов через штатный конвар `director_combat_disable`.
- Хромакей для фото: однотонный экран (зелёный, синий, пурпурный) перед камерой.
- Компактный debug-оверлей.
- Все клавиши-переключатели и параметры настраиваются в конфиге; при установленном
  [RiskOfOptions](https://thunderstore.io/package/Rune580/Risk_Of_Options/) — в игровом
  меню Mod Options.

## Требования

- Risk of Rain 2
- [BepInExPack 5.4.2122+](https://thunderstore.io/package/bbepis/BepInExPack/)
- Опционально: [RiskOfOptions](https://thunderstore.io/package/Rune580/Risk_Of_Options/) 2.8.6+

## Установка

Мод распространяется только через Thunderstore. Найдите FreeCam на Thunderstore и
установите в нужный профиль через r2modman / Thunderstore Mod Manager (или кнопкой
установки на сайте) — зависимость BepInExPack подтянется автоматически.

После запуска в логе BepInEx должно появиться `FreeCam 1.0.0 loaded`.

## Управление

| Клавиша | Действие |
|---|---|
| `F6` | включить / выключить FreeCam (в одиночной игре мир замораживается сразу) |
| `F7` | заморозить / разморозить мир вручную (только одиночная игра) |
| `Стрелка вправо` | покадровый шаг замороженного мира |
| `F` | сбросить крен камеры (вернуть горизонт) |
| `Стрелка вверх` | включить / выключить обводку интерактивных объектов |
| `Стрелка вниз` | включить / выключить спавн мобов |
| `F8` | показать / скрыть debug-оверлей |
| `F9` | поставить / убрать хромакей |
| `F10` | переключить цвет хромакея: `#00FF00` → `#00B140` → `#0000FF` → `#0047BB` → `#FF00FF` |
| `W` `A` `S` `D` | движение |
| `Space` / `E` | вверх |
| `Ctrl` / `Q` | вниз |
| `Shift` | ускорение |
| `Shift` + колесо | скорость полёта |
| `Alt` + колесо | угол обзора (FOV) |
| мышь | обзор |
| `R` + мышь | крен камеры вокруг оси взгляда |

Переключатели (`F6`–`F10`, стрелки и сброс крена `F`) работают в любой момент, в том числе
вне FreeCam, и переназначаются в конфиге (`[Controls]`) или в RiskOfOptions. Клавиши
движения зашиты и не переназначаются.

## Конфигурация

Файл: `BepInEx/config/com.nisile.freecam.cfg`.

- `[Controls]` — клавиши-переключатели.
- `[Movement]` — базовая скорость, множитель ускорения, чувствительность мыши, инверсия Y,
  шаг скорости колёсиком, чувствительность и инверсия крена.
- `[Camera]` — шаг FOV и скрытие HUD.
- `[ChromaKey]` — расстояние установки хромакея.
- `[Debug]` — показывать ли debug-оверлей при запуске.

При установленном RiskOfOptions все параметры и клавиши доступны в меню Mod Options,
изменения применяются сразу.

## Примечания

- Мод клиентский: в мультиплеере камеру видите только вы. Заморозка мира работает только
  в одиночной игре — в мультиплеере FreeCam включается без неё. Переключатели обводки и
  спавна мобов рассчитаны на одиночную игру или игру за хоста.
- Хромакей остаётся в мире в точке установки: после `F9` можно отлететь камерой и снимать
  персонажа между камерой и экраном. Повторное `F9` убирает экран, `F10` меняет цвет.
- Обводка и спавн мобов — независимые переключатели: вход и выход из FreeCam не меняют
  их состояние.
- Чтобы interaction-обводка не ломала взаимодействие с сундуками, алтарями и т. п.,
  мод не выключает `InteractionDriver`, а лишь убирает его обработчик из
  `OutlineHighlight.onPreRenderOutlineHighlight` на время, пока обводка выключена.

## Лицензия

MIT — см. [LICENSE](LICENSE).
