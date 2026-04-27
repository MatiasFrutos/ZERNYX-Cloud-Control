@echo off
chcp 65001 >nul
title ZERNYX Cloud Control - Limpieza del Proyecto

echo ============================================================
echo  ZERNYX CLOUD CONTROL · LIMPIEZA DEL PROYECTO
echo  Limpia bin, obj, publish y archivos temporales
echo  Creado por: Matias Frutos · ZERNYX
echo ============================================================
echo.

set "ROOT=%~dp0"
set "PROJECT=ZERNYX.CloudControl"
set "APP=%ROOT%src\%PROJECT%"

echo [INFO] Carpeta raiz:
echo %ROOT%
echo.

if not exist "%APP%" (
    echo [ERROR] No se encontro la carpeta del proyecto:
    echo %APP%
    echo.
    pause
    exit /b 1
)

echo [1/5] Eliminando carpetas bin...
for /d /r "%ROOT%" %%d in (bin) do (
    if exist "%%d" (
        echo Eliminando: %%d
        rmdir /s /q "%%d"
    )
)

echo.
echo [2/5] Eliminando carpetas obj...
for /d /r "%ROOT%" %%d in (obj) do (
    if exist "%%d" (
        echo Eliminando: %%d
        rmdir /s /q "%%d"
    )
)

echo.
echo [3/5] Eliminando carpeta publish manual si existe...
if exist "%ROOT%publish" (
    echo Eliminando: %ROOT%publish
    rmdir /s /q "%ROOT%publish"
)

echo.
echo [4/5] Eliminando reportes generados dentro del proyecto...
if exist "%APP%\Reports" (
    del /q "%APP%\Reports\*.txt" 2>nul
    del /q "%APP%\Reports\*.csv" 2>nul
)

echo.
echo [5/5] Eliminando archivos temporales comunes...
del /s /q "%ROOT%*.tmp" 2>nul
del /s /q "%ROOT%*.log" 2>nul
del /s /q "%ROOT%*.bak" 2>nul
del /s /q "%ROOT%*.user" 2>nul

echo.
echo ============================================================
echo  LIMPIEZA FINALIZADA CORRECTAMENTE
echo ============================================================
echo.
echo Ahora podes compilar o crear el EXE limpio.
echo.
pause