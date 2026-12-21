#!/bin/bash
# fantasy-tree.txt (id|Name|People|Description) -> FantasyTechData.cs
S="$(dirname "$0")"   # folder holding fantasy-tree.txt (as fantasy-tree.txt)
O="$(dirname "$0")/../../Assets/Scripts/FantasyTechData.cs"
{ printf 'namespace ParadigmRealm {\r\n// The words of the fantasy world'"'"'s research tree (FantasyTech.cs): id | name | people (E elves, D dwarves, O orcs, A all) | lore.\r\n// The id is the catalogue'"'"'s; the rule a technology carries is never written here, the catalogue adds it.\r\npublic static class FantasyTechData {\r\n public static readonly string[] Lines={\r\n'
  grep -v '^\s*$' "$S/fantasy-tree.txt" | tr -d '\r' | sed 's/\\/\\\\/g; s/"/\\"/g; s/^/  "/; s/$/",\r/'
  printf ' };\r\n}\r\n}\r\n'; } > "$O"; grep -c '^  "' "$O"
