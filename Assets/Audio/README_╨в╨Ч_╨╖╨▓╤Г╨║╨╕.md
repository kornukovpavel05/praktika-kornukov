# Звуки по ТЗ (раздел 4) — 13 файлов + установка в Unity

Все файлы синтезированы, 44.1 кГц, 16 бит, моно, без лицензий.
Имена файлов = имена из ТЗ.

## 4.1 Фоновые дорожки (Ambient, Loop)

| Файл | Длительность | Что внутри |
|---|---|---|
| `AMB_Fire_Station_Garage.wav` | 19.5 с | низкий гул дизеля, гул бетонного бокса, эхо шагов, щелчки остывающего глушителя |
| `AMB_Fire_Station_Exterior.wav` | 23.4 с | ветер, шелест, удары мяча и свисток спортгородка, далёкие сирены за забором |
| `AMB_Dispatch_Office.wav` | 17.5 с | треск рации, «переговоры гарнизона» (формантный радио-говор), пики передачи |

## 4.2 Звуковые эффекты действий (One-Shot SFX)

| Файл | Длительность | Что внутри |
|---|---|---|
| `SFX_SCBA_Whistle.wav` | 1.8 с | пронзительный свисток сигнального устройства ДАСВ при открытии вентиля |
| `SFX_SCBA_Breathe_In.wav` | 1.5 с | глухой вдох через легочный автомат |
| `SFX_Roller_Shutter_Up.wav` | 3.2 с | грохот поднимающейся алюминиевой роллетной шторки |
| `SFX_Hydrant_Lid_Clank.wav` | 1.8 с | тяжёлый глухой звон чугунной крышки люка (с отскоком) |
| `SFX_Hose_Coupling_Click.wav` | 0.7 с | звонкий металлический щелчок головок Богданова |
| `SFX_Extinguisher_Pin_Pull.wav` | 1.0 с | скрежет выдёргиваемой чеки + щелчок |
| `SFX_Extinguisher_Blast_Loop.wav` | 3.75 с | шипение порошковой струи (луп) |
| `SFX_Fire_Burning_Loop.wav` | 5.7 с | треск и гул пламени в металлическом поддоне (луп) |
| `SFX_Alarm_Bell.wav` | 2.6 с | ударный электрический звонок тревоги (колокол громкого боя) |
| `SFX_Printer_Printing.wav` | 4.0 с | печать строевой записки на принтере |

---

## Шаг 1. Закинь файлы в проект

1. Скопируй всю папку `mchs_sounds_tz` в
   `C:\Пользователи\Pavel\практика2\Assets\Audio\TZ_Sounds\`
   (если папки `Audio` нет — создай).
2. В Unity нажми **Ctrl+R** — файлы появятся в Project.

## Шаг 2. Настрой импорт

Кликни по файлу в Project → в Inspector:

| Файл | Load Type | Loop |
|---|---|---|
| AMB_Fire_Station_Garage | Compressed In Memory | ✔ |
| AMB_Fire_Station_Exterior | Compressed In Memory | ✔ |
| AMB_Dispatch_Office | Compressed In Memory | ✔ |
| SFX_Extinguisher_Blast_Loop | Compressed In Memory | ✔ |
| SFX_Fire_Burning_Loop | Compressed In Memory | ✔ |
| все остальные SFX_* | Decompress On Load | ✘ |

После правки нажми **Apply** внизу Inspector.

## Шаг 3. Расставь по сцене

### Ambient (фоновые)

Создай пустой объект: **GameObject → Create Empty**, назови как нужно, повесь
**Audio Source**:

1. **AMB_Fire_Station_Garage** — пустой `Amb_Garage` в боксе депо:
   AudioClip = `AMB_Fire_Station_Garage`, **Loop ✔**, **Play On Awake ✔**,
   **Spatial Blend = 1** (3D), Min Distance 3, Max Distance 30, Volume 0.5.
2. **AMB_Fire_Station_Exterior** — пустой `Amb_Plac` на плацу:
   AudioClip = `AMB_Fire_Station_Exterior`, **Loop ✔**, **Play On Awake ✔**,
   **Spatial Blend = 0** (2D, звук «везде»), Volume 0.4.
3. **AMB_Dispatch_Office** — пустой `Amb_Dispatch` в диспетчерской:
   AudioClip = `AMB_Dispatch_Office`, **Loop ✔**, **Play On Awake ✔**,
   **Spatial Blend = 1**, Min Distance 1, Max Distance 12, Volume 0.5.

### One-Shot SFX

Два способа:

**А) По клавише** (для проверки). На объект (или пустой `SfxTest`) →
**Add Component → Sfx Key** → в поле Clip перетащи `.wav`, Key — любая клавиша.
Вот удобная раскладка:

| Клавиша | Звук |
|---|---|
| F | SFX_SCBA_Whistle |
| G | SFX_SCBA_Breathe_In |
| H | SFX_Roller_Shutter_Up |
| J | SFX_Hydrant_Lid_Clank |
| K | SFX_Hose_Coupling_Click |
| L | SFX_Extinguisher_Pin_Pull |
| N | SFX_Alarm_Bell |
| P | SFX_Printer_Printing |

**Б) По событию в сцене** — так правильнее для задания:
- Выдели объект (например, ворота бокса) → **Add Component → Audio Source** →
  AudioClip = нужный SFX, **Play On Awake ✘**, **Loop ✘**, **Spatial Blend = 1**,
  Volume 0.8–1.0.
- Повесь на объект **Sfx Key** нельзя — нужен вызов из кода события. Если у тебя
  уже есть скрипт открытия шторки/люка — добавь в него одну строку:

```csharp
GetComponent<AudioSource>().Play();
```

- Либо через **Animation Event**: в окне Animation в нужном кадре → Add Event →
  Function = `PlaySound`, а на объекте скрипт:

```csharp
public void PlaySound() { GetComponent<AudioSource>().Play(); }
```

**Для лупов `SFX_Extinguisher_Blast_Loop` и `SFX_Fire_Burning_Loop`:**
AudioSource с **Loop ✔**, **Play On Awake ✘**, включать/выключать скриптом
`SoundSwitch` (лежит рядом) — по клавише или по триггеру.

## Шаг 4. Проверка

- В окне **Game** справа сверху иконка динамика (Mute Audio) не перечёркнута.
- **Audio Listener** в сцене один и на **Main Camera**.
- Для 3D-звуков (Spatial Blend 1) убедись, что у объекта **Max Distance**
  больше расстояния от камеры, иначе не услышишь.

---

## Если что-то не подошло

Скажи, какой звук не похож (например «свисток слишком тонкий» или «в диспетчерской
не слышно слов») — подправлю параметры синтеза и перегенерирую. Можно также
сделать голос диспетчера настоящей речью, если установить на компьютер
бесплатный синтезатор (например, RHVoice или Balabolka) — тогда подменю
«переговоры» на настоящую фразу «Первый, я Второй…».
