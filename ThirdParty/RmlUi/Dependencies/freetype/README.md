FreeType 2.13.3
=========================
Compiled with VS 2022 17.11.0 (toolset v143)

Configuration: Release

Android
-------
`src/` is the unmodified FreeType 2.13.3 library source - the module folders of the default build, `.c` and `.h`
files only - from https://download.savannah.gnu.org/releases/freetype/freetype-2.13.3.tar.xz
(SHA-256 0550350666d427c74daeb85d5ac7bb353acba5f76956395995311a9c6f063289). `freetype.module.cs` compiles it,
through the one-line wrappers in `../freetype_plasmabuild`, into plRmlUiPlugin on Android, which has no prebuilt
library in `win/`.