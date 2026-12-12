# Paradigm Realm project workflow

Canonical repository: https://github.com/y-dechrau/Paradigm-Realm
Unity project: Unity/

Matt requests a GitHub backup whenever the assistant updates Paradigm Realm. After completing and verifying an authorised change, commit and push it to this repository as part of that task. Inspect the current branch and preserve unrelated work; do not force-push or rewrite history. If pushing fails, clearly tell Matt that the backup did not complete. Verify the remote commit before reporting success.

This workflow does not monitor or automatically upload changes made on Matt's PC. Those require GitHub Desktop or another local Git client.

Keep implemented features separate from planned features in Unity/Design/IMPLEMENTATION-STATUS.md. Do not describe pure C# checks or API-double compilation as Unity playtesting. The foundation alpha still needs real Unity UI and save/load validation.

## More than one assistant (owner decision, 12 Dec 2026)

Matt works on this game with Claude and may also bring in ChatGPT (OpenAI Codex). Claude has the main authority between the two; Matt's instructions outrank both.

- If you are any assistant other than Claude and were started by Claude (for example through `codex exec`), you are advising only: read, review and answer. Do not edit, create or delete files, do not build, commit or push, and do not start long-running programs. The backup rule above is Claude's to carry out, not yours.
- Answer the question you were given, name the files and lines you relied on, and say what you could not check.
- If Matt himself asks you to change the game, do it on his word, keep the change small, and list every file you touched so Claude can be told.
- Claude checks advice against the code before using it, tells Matt when it took the advice and when it did not, and brings both views to Matt when the disagreement is about taste or design rather than fact.
