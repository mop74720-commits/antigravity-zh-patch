@echo off
setlocal DisableDelayedExpansion
chcp 65001 >nul
set "AGY_ZH_ROOT=%~dp0"
powershell.exe -NoProfile -NonInteractive -Command ^
  "$ErrorActionPreference = 'Stop';" ^
  "$desktop = if ($env:AGY_ZH_SHORTCUT_DIR) { $env:AGY_ZH_SHORTCUT_DIR } else { [Environment]::GetFolderPath('DesktopDirectory') };" ^
  "$target = Join-Path $env:AGY_ZH_ROOT 'launch-zh.bat';" ^
  "if (!(Test-Path -LiteralPath $target -PathType Leaf)) { throw '未找到 launch-zh.bat，请完整解压后重试。' };" ^
  "$path = Join-Path $desktop 'Antigravity 中文版.lnk';" ^
  "if (Test-Path -LiteralPath $path) { throw '同名快捷方式已存在，未覆盖。如需重建，请先将旧快捷方式改名。' };" ^
  "Add-Type -LiteralPath (Join-Path $env:AGY_ZH_ROOT 'lib\Shortcut.cs');" ^
  "$dir = if ($env:ANTIGRAVITY_INSTALL_DIR) { $env:ANTIGRAVITY_INSTALL_DIR } else { Join-Path $env:LOCALAPPDATA 'Programs\antigravity' };" ^
  "[AntigravityShortcut]::Create($path, $target, (Join-Path $dir 'Antigravity.exe'));"
if errorlevel 1 goto :failed
echo [成功] 已创建「Antigravity 中文版」快捷方式。请保留当前文件夹。
if not "%AGY_ZH_NO_PAUSE%"=="1" pause
exit /b 0

:failed
echo [提示] 也可以直接双击 launch-zh.bat 启动。
if not "%AGY_ZH_NO_PAUSE%"=="1" pause
exit /b 1
