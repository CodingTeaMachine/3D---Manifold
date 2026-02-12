# Manifold

## Leírás

A projekt célja egy manifold modellezése be és ki menetekkel, kamrákkal, illetve különböző állítható belső állapotokkal.

## Előkövetelmények
 
 - .NET 10

## Projekt buildelése

```shell
dotnet publish ./Frontend/Frontend.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./build
```

Miután a build folyamat befejeződött, a "./build" mappából indítható a "Manifold.exe" futtatásával.