@echo off
rem Opens this project in Unity with DirectX 12.
rem Why: on Intel Iris Xe, the Editor with DirectX 11 and the Android platform draws white dots
rem on lit objects. This is a Unity Editor bug and does not affect the phone build.
rem If DirectX 12 is unstable, change -force-d3d12 to -force-vulkan.

set "UNITY=%ProgramFiles%\Unity\Hub\Editor\6000.3.31f1\Editor\Unity.exe"
if not exist "%UNITY%" (
    echo Unity 6000.3.31f1 was not found at:
    echo %UNITY%
    pause
    exit /b 1
)
start "" "%UNITY%" -projectPath "%~dp0." -force-d3d12
