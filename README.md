<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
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

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# Skipper

퀘스트 목표 옆에 **SKIP** 버튼을 넣어, 돈을 내고 그 목표를 바로 끝낼 수 있게 하는 모드입니다. 무료로 바꿀 수도 있습니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(1.0.0)](https://github.com/danyhappy564-cmyk/SPT-Skipper-zzap--Bootleg-/releases/tag/1.0.0)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/SPT-Skipper-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [Terkoiz/Skipper](https://dev.sp-tarkov.com/Terkoiz/Skipper) (MIT). 원작은 무료로 스킵하며, 비용을 받는 기능은 이 포크에서 넣은 것입니다.

## 쓰는 법

1. 상인 화면에서 **임무** 탭을 열고 진행 중인 퀘스트를 고릅니다.
2. **왼쪽 Ctrl**을 누르고 있으면 끝나지 않은 목표 옆에 SKIP 버튼이 나타납니다.
3. 버튼을 누르면 비용과 가진 돈을 보여 주는 확인창이 뜹니다. 확인하면 돈이 나가고 목표가 끝납니다.

돈이 모자라면 얼마가 필요한지 알려 주고 아무것도 하지 않습니다. 캐릭터 화면의 임무 목록에는 버튼이 나오지 않습니다.

## 설정 (F12)

| 항목 | 기본 | 뜻 |
|---|---|---|
| `1. 모드 사용` | 켜짐 | 모드 전체. 바꾼 뒤 퀘스트 창을 다시 열면 적용 |
| `2. SKIP 버튼 항상 표시` | 꺼짐 | 키를 누르지 않아도 버튼이 보임 |
| `3. 표시 단축키` | 왼쪽 Ctrl | 누르고 있는 동안 버튼이 보임 |
| `1. 무료로 스킵` | 꺼짐 | 켜면 비용이 없고 아래 설정은 무시 |
| `2. 통화` | Roubles | 루블 / 달러(Dollars) / 유로(Euros) |
| `3. 퀘스트 보상 기준으로 가격 산정` | 꺼짐 | 끄면 정액, 켜면 퀘스트가 주는 보상에 맞춰 계산 |
| `4. 정액 요금` | 50,000 | 목표 하나의 값 |
| `5. 보상 대비 비율 (%)` | 20 | 그 퀘스트 목표를 모두 스킵할 때 내는 값이 전체 보상의 몇 %인지 |
| `6. 최소 요금`, `7. 최대 요금` | 0, 0 | 보상 기준 요금의 아래·위 한계. 최대 0은 한계 없음 |

### 보상 기준 계산

```
퀘스트 가치(루블) = 경험치 × 100 + 보상 아이템의 도감 가격 합계
목표 하나의 값    = 퀘스트 가치 × 비율 ÷ 목표 개수
```

비율이 20%이고 목표가 6개면 목표마다 약 3.3%씩 내고, 모두 스킵하면 20%가 됩니다. 달러나 유로를 고르면 루블 값을 환율로 바꿔 받습니다. 값을 매길 보상이 없는 퀘스트는 정액 요금을 씁니다.

## 설치

`Terkoiz.Skipper-2.0.0.zip`을 SPT 폴더에 풉니다. 클라와 서버가 한 벌입니다.

| 부분 | 위치 |
|---|---|
| 클라 | `BepInEx/plugins/Terkoiz.Skipper/terkoiz-skipper.dll` |
| 서버 | `SPT_Runtime/user/mods/Terkoiz.Skipper/terkoiz-skipper-server.dll` |

서버 쪽이 없으면 안내창을 띄우고 스킵을 막습니다. 무료로만 쓸 때는 서버 쪽이 없어도 됩니다.

## 빌드

```
dotnet build project/Terkoiz.Skipper.Server -c Release
```

클라까지 함께 빌드되고 `release/Terkoiz.Skipper-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.

## 라이선스

원작 Terkoiz, MIT.
