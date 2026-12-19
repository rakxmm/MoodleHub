## Čo stiahnuť

| Systém | Súbor |
|---|---|
| **Windows** (bežný počítač) | `MoodleHub-windows-x64.zip` |
| Windows s procesorom ARM | `MoodleHub-windows-arm64.zip` |

Appka je po slovensky aj po anglicky, jazyk sa mení v Nastaveniach.

Rozbaľ celý priečinok a spusti `MoodleHub.exe`. Nič ďalšie netreba inštalovať.

Ďalšie verzie si potom appka stiahne sama a nainštaluje ich pri ďalšom spustení. Vypnúť sa to dá v Nastaveniach.

Aplikácia nie je podpísaná, preto môže Windows pri prvom spustení ukázať varovanie.
Pokračuj cez **Ďalšie informácie** a **Aj tak spustiť**, len ak si ju stiahol odtiaľto.

## API pre programátorov

Aplikácia s oknom je len pre Windows. Samotné API funguje aj inde:

| Systém | Súbor |
|---|---|
| Windows | `MoodleHub-api-windows-x64.zip` |
| Linux | `MoodleHub-api-linux-x64.tar.gz` |
| macOS (Apple Silicon) | `MoodleHub-api-macos-arm64.tar.gz` |

Spusti `MoodleHub.Api` a otvor <http://localhost:5180>.
Na macOS treba stiahnutý priečinok najprv povoliť: `xattr -dr com.apple.quarantine MoodleHub`.
