# Affinity Document Title

Affinity by Canva names its window only "Affinity", so the active document's
name shows only on its tab. This plugin shows it in the empty part of the menu
bar as well, between the menus and the window buttons, and follows the active
document.

It is a plugin for the
[Affinity on Linux loader](https://github.com/jfacemyer/AffinityOnLinuxLoader),
and needs loader 1.1.0 or later. Up to 1.0.2 the loader's own fixes plugin
showed the title; with one of those, this plugin leaves it to them, so the name
never shows twice.

## Installing

The [Affinity on Linux installer](https://github.com/jfacemyer/Linux-Affinity-Manager)
installs it with the loader. By hand: put `aol-document-title.dll` in
`aol/plugins` in Affinity's folder, and restart Affinity.

## Settings

In Affinity's Preferences, or in `aol/config/document_title.toml`:

| Setting | Default | |
|---|---|---|
| `document_title_in_menu_bar` | `true` | Show the document's name in the menu bar. Takes effect on the next start. |

`AOL__DOCUMENT_TITLE__DOCUMENT_TITLE_IN_MENU_BAR=false` turns it off for one
run. On its first start the plugin takes the setting the fixes plugin had, so
a title that was turned off stays off.

## Building

```
./build.sh
```

Needs the .NET SDK. It fetches the loader release it builds against, checks
its SHA-256, and writes `dist/aol-document-title-<version>.tar.xz`. Builds are
reproducible.

## License

GPLv2; see LICENSE.
