@echo off
chcp 65001 >nul
title ZERNYX Cloud Control - Crear EXE Portable

echo ============================================================
echo  ZERNYX CLOUD CONTROL · CREAR EXE PORTABLE
echo  Azure Cost Watcher para pymes
echo  Creado por: Matias Frutos · ZERNYX
echo ============================================================
echo.

set "ROOT=%~dp0"
set "PROJECT=ZERNYX.CloudControl"
set "APP=%ROOT%src\%PROJECT%"
set "CSPROJ=%APP%\%PROJECT%.csproj"
set "OUTPUT=%ROOT%publish"
set "RUNTIME=win-x64"

echo [INFO] Carpeta raiz:
echo %ROOT%
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] No se encontro .NET SDK instalado.
    echo.
    echo Instalalo desde:
    echo https://dotnet.microsoft.com/download
    echo.
    pause
    exit /b 1
)

if not exist "%CSPROJ%" (
    echo [ERROR] No se encontro el archivo del proyecto:
    echo %CSPROJ%
    echo.
    pause
    exit /b 1
)

echo [1/7] Limpiando compilaciones anteriores...
if exist "%APP%\bin" rmdir /s /q "%APP%\bin"
if exist "%APP%\obj" rmdir /s /q "%APP%\obj"
if exist "%OUTPUT%" rmdir /s /q "%OUTPUT%"

echo.
echo [2/7] Restaurando paquetes NuGet...
dotnet restore "%CSPROJ%"

if errorlevel 1 (
    echo.
    echo [ERROR] Fallo dotnet restore.
    pause
    exit /b 1
)

echo.
echo [3/7] Compilando proyecto en Release...
dotnet build "%CSPROJ%" -c Release --no-restore

if errorlevel 1 (
    echo.
    echo [ERROR] Fallo dotnet build.
    pause
    exit /b 1
)

echo.
echo [4/7] Publicando EXE portable single-file...
dotnet publish "%CSPROJ%" ^
    -c Release ^
    -r %RUNTIME% ^
    --self-contained true ^
    --output "%OUTPUT%" ^
    /p:PublishSingleFile=true ^
    /p:IncludeNativeLibrariesForSelfExtract=true ^
    /p:EnableCompressionInSingleFile=true

if errorlevel 1 (
    echo.
    echo [ERROR] Fallo dotnet publish.
    pause
    exit /b 1
)

echo.
echo [5/7] Copiando README si existe...
if exist "%ROOT%README.md" (
    copy /y "%ROOT%README.md" "%OUTPUT%\README.md" >nul
)

echo.
echo [6/7] Creando acceso rapido de ejecucion...
echo @echo off> "%OUTPUT%\iniciar-zernyx-cloud-control.bat"
echo start "" "ZERNYX.CloudControl.exe">> "%OUTPUT%\iniciar-zernyx-cloud-control.bat"

echo.
echo [7/7] Verificando EXE generado...

if exist "%OUTPUT%\ZERNYX.CloudControl.exe" (
    echo.
    echo ============================================================
    echo  EXE CREADO CORRECTAMENTE
    echo ============================================================
    echo.
    echo Carpeta de salida:
    echo %OUTPUT%
    echo.
    echo Archivo principal:
    echo %OUTPUT%\ZERNYX.CloudControl.exe
    echo.
    echo Podes copiar la carpeta publish completa a otra PC.
    echo.
) else (
    echo.
    echo [ERROR] No se encontro el EXE generado.
    echo Revisar salida de dotnet publish.
    echo.
    pause
    exit /b 1
)

pause