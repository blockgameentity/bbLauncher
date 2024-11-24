@echo off
dotnet publish -r win-x64 -c Release /p:PublishSingleFile=true --no-self-contained /p:DebugSymbols=false /p:DebugType=none
goto :eof