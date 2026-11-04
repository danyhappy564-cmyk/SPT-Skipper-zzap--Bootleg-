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

The full changelog (1 entry) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Skipper (fork)

> **Original author · Original repository**
> **Terkoiz** — https://dev.sp-tarkov.com/Terkoiz/Skipper
>
> **License: MIT**
>
> This is a **fork** of the original above. Upstream skips quest objectives for free;
> this fork only adds **a cost for skipping**.

Use the SKIP button beside a quest objective to complete it instantly.
Currently targets **SPT 4.1**.

---

## What this fork adds

**Skipping costs money.** Configure everything in F12 BepInEx Configuration Manager's
`2. 비용` (Cost) section. F12 settings and in-game messages are in Korean.

| Setting | What it does |
|---|---|
| `1. 무료로 스킵` (Skip for free) | Free when enabled. Ignores all settings below and does not contact the server |
| `2. 통화` (Currency) | Roubles / Dollars / Euros |
| `3. 퀘스트 보상 기준으로 가격 산정` (Price based on quest rewards) | Off: fixed price. On: **automatically calculated from quest rewards** |
| `4. 정액 요금` (Flat fee) | Fixed fee (0 ~ 50,000,000) |
| `5. 보상 대비 비율 (%)` (Reward percentage) | In reward-based mode, percentage of the whole quest's rewards charged to skip the entire quest (0 ~ 500%) |
| `6. 최소 요금` (Minimum fee) | Lower limit for reward-based fees |
| `7. 최대 요금` (Maximum fee) | Upper limit for reward-based fees (0 = unlimited) |

Only the options for `2. 통화` (Currency), Roubles/Dollars/Euros, are in English.
These identifiers are sent directly to the server; translating them would break currency recognition.

**The skip confirmation shows the cost first:**

```
이 퀘스트 목표를 즉시 완료 처리할까요?

비용 45,000 ₽  ·  보유 2,310,000 ₽
```

With insufficient funds, skipping is **blocked** and the required amount is shown.

### How reward-based pricing works

Converts the actual successful-completion rewards into a monetary value:

```
퀘스트 가치(루블) = 경험치 × 100  +  보상 아이템의 핸드북 가격 합계
목표 하나당 요금  = 퀘스트 가치 × (Reward price percent / 100) ÷ 목표 개수
```

Dividing by objective count is the key. The percentage applies to **the whole quest, not each objective**.
At 20%, a six-objective quest costs about 3.3% per objective, totaling 20% for all skips.

Calculations use roubles, then convert to the selected currency at the end, because handbook
prices are rouble-only. Doing it the other way would charge rouble values as dollars,
roughly 145 times too much.

If there is no measurable value, such as reputation-only quests, uses the flat fee.

---

## Installation

**Install both components.** Extract the release zip into the SPT root to get both:

| File | Location |
|---|---|
| `terkoiz-skipper.dll` | `BepInEx\plugins\Terkoiz.Skipper\` |
| `terkoiz-skipper-server.dll` | `SPT_Runtime\user\mods\Terkoiz.Skipper\` |

Without the server component, there is no handler for the plugin's `/skipper/charge` call.
It **shows an explanation and blocks skipping** rather than silently allowing free skips,
so an incomplete installation is visible. For free use, enable `Skip for free` in F12.

## Build

```
dotnet build project/Terkoiz.Skipper.sln
```

Paths use `TarkovDir`, default `E:\SPT 4.1\`, overridable with `-p:TarkovDir=...`.
Both client/server projects share it. Builds copy both directly into the installation
and create a distribution zip in `project/Terkoiz.Skipper/release/`.

---

## Why a server mod is needed

The server must deduct inventory money. Deleting client-side stacks desynchronizes the
server profile; the next stack move then fails with
`Unable to merge stacks as destination item ... cannot be found`.

SPT's `PaymentService` is not used because both entry points obtain currency
**from a trader**, preventing dollar/euro settlement here. Instead, this walks the player's
item stacks directly, an approach verified in SPT Casino.

After money moves, the client sends a no-op item event (`SkipperSync`).
SPT retains profile changes until the session's next item event, then includes them
in that response, so this event is necessary to refresh visible stacks.

---

## About Korean text

All F12 names/descriptions and in-game confirmation/explanation dialogs are Korean.
Only server-console logs remain English, fitting surrounding SPT server logs.

The SKIP button still says `SKIP`. It is cloned from the trader screen's turn-in button,
inheriting its font, so a missing Korean glyph could display as a square.
The button text was therefore left unchanged.

Source files containing Korean have a UTF-8 BOM. Without it, compilers on Korean Windows
may read them as CP949 and corrupt strings.

**F12 setting names changed**. If a previous version already created
`BepInEx\config\com.terkoiz.skipper.cfg`, old English keys remain and new
Korean settings start at defaults. Delete/recreate the config file, or
set the values again in F12.

