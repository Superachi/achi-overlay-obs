# PowerShell Scripts

Reference: [`scripts/set-config.ps1`](../../scripts/set-config.ps1)

## Conventions

| Topic      | Rule                                                     |
|------------|----------------------------------------------------------|
| Location   | `scripts/`                                               |
| File name  | `verb-noun.ps1`, lowercase (e.g. `set-config.ps1`)       |
| Parameters | Declared in `param()`, validated where possible          |
| Help       | Every script has a `-Help` flag                          |
| Errors     | `$ErrorActionPreference = 'Stop'`                        |
| Output     | Log what changed and where                               |
| Paths      | Default value, overridable by parameter (eases testing)  |
| Encoding   | Write files as UTF-8 without BOM                         |
| Version    | Must run on Windows PowerShell 5.1                       |
| Size       | Under 200 lines                                          |

## Layout

```
script.ps1
├── 1. Header comment    what it does, usage
├── 2. param()
├── 3. Error preference
├── 4. -Help             print and return
└── 5. Logic
```

## `-Help` content

Description, usage, arguments, options, example.
