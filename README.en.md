<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** Terkoiz
- **Original Repository:** Skipper
- **Original Link:** https://dev.sp-tarkov.com/Terkoiz/Skipper
- **License:** MIT
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Skipper

Adds a **SKIP** button next to quest objectives so you can pay to finish an objective at once. It can also be made free.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (1.0.0)](https://github.com/danyhappy564-cmyk/SPT-Skipper-zzap--Bootleg-/releases/tag/1.0.0). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/SPT-Skipper-zzap--Bootleg-/tree/refs/heads/4.1).

Original: [Terkoiz/Skipper](https://dev.sp-tarkov.com/Terkoiz/Skipper) (MIT). The original skips for free, charging money was added in this fork.

## How to use

1. Open the **Tasks** tab of a trader and pick an active quest.
2. Hold **Left Ctrl** and a SKIP button appears next to every unfinished objective.
3. Press it and a window shows the cost and your balance. Confirm to pay and finish the objective.

If you cannot afford it, the mod tells you how much is needed and does nothing. The task list of the character screen has no button.

The in-game windows and F12 entries are in Korean. The table below lists what each entry does.

## Settings (F12)

| Setting | Default | Meaning |
|---|---|---|
| `1. 모드 사용` (enable) | on | The whole mod. Reopen the quest window after changing it |
| `2. SKIP 버튼 항상 표시` (always show) | off | Shows the button without holding a key |
| `3. 표시 단축키` (hotkey) | Left Ctrl | Shows the button while held |
| `1. 무료로 스킵` (free) | off | No cost, everything below is ignored |
| `2. 통화` (currency) | Roubles | Roubles / Dollars / Euros |
| `3. 퀘스트 보상 기준으로 가격 산정` (price by reward) | off | Off: flat price. On: calculated from the quest rewards |
| `4. 정액 요금` (flat price) | 50,000 | Price of one objective |
| `5. 보상 대비 비율 (%)` (percent) | 20 | Share of the total reward you pay for skipping the whole quest |
| `6. 최소 요금`, `7. 최대 요금` (min, max) | 0, 0 | Limits for reward based prices. Max 0 means no limit |

### Reward based price

```
quest value (roubles) = XP × 100 + handbook price of the reward items
price per objective   = quest value × percent ÷ number of objectives
```

With 20% and 6 objectives you pay about 3.3% each, and 20% for skipping everything. Dollars and euros are converted from the rouble price. Quests without a measurable reward use the flat price.

## Install

Extract `Terkoiz.Skipper-2.0.0.zip` into the SPT folder. Client and server belong together.

| Part | Location |
|---|---|
| Client | `BepInEx/plugins/Terkoiz.Skipper/terkoiz-skipper.dll` |
| Server | `SPT_Runtime/user/mods/Terkoiz.Skipper/terkoiz-skipper-server.dll` |

Without the server part the mod shows a message and blocks skipping. For free skipping only, the server part is not needed.

## Build

```
dotnet build project/Terkoiz.Skipper.Server -c Release
```

Builds the client as well and creates `release/Terkoiz.Skipper-<version>.zip`. No game install needed.

## License

Original by Terkoiz, MIT.
