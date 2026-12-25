# Euro Dollar Currency Converter

A client mod for SPT 5.0 that shows the rouble value of USD and EUR prices.

- Trader screens, flea market offers and cash stacks
- Dollar rate from Peacekeeper's price, euro rate from Skier's price
- Rates refresh every 5 minutes, with editable fallback values

## Install

1. Download `sirhroflstomp-EuroDollarCurrencyConverter-2.0.0.zip` from Releases.
2. Extract it into your SPT 5.0 folder, so the DLL ends up in `BepInEx/plugins`.
3. Delete any older copy of `SptCurrencyConverter.dll`, including one in a subfolder of `plugins`.

## Settings

Press F12 in game, or edit `BepInEx/config/com.sirhroflstomp.eurodollarcurrencyconverter.cfg`.
Each of the three displays can be turned off (restart needed).

## Build

Needs the .NET 10 SDK and an SPT 5.0 install that has been launched at least once.

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -TarkovDir "D:\Your SPT folder"
```

This builds the mod, copies it into your `BepInEx\plugins` and writes the release zip to `dist\`.
