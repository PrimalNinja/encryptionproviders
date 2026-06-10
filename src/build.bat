@echo off
echo Building standalone encryption providers...

set OUTDIR=bin\Providers

if not exist %OUTDIR% mkdir %OUTDIR%

for %%p in (
    XORProvider
    DESProvider
    TripleDESProvider
    RC2Provider
    AESCBCProvider
    AESCCMProvider
    AESGCMProvider
    ChaCha20Provider
    RSAProvider
	BRAINLESSProvider
) do (
    echo Building %%p...
    cd %%p
    dotnet publish %%p.csproj -c Release -r win-x64 --self-contained false /p:PublishSingleFile=false -o ..\%OUTDIR%\%%p
    if exist ..\%OUTDIR%\%%p\%%p.dll (
        copy ..\%OUTDIR%\%%p\%%p.dll ..\%OUTDIR%\ >nul
        echo   Success: %%p.dll
    ) else (
        echo   Failed: %%p
    )
    cd ..
)

echo.
echo Done. Providers in %OUTDIR%
dir %OUTDIR%\*.dll