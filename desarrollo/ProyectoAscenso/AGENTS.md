# AGENTS.md

## Project state

Empty, brand-new repo. No application code, no git history, no build/test/lint tooling yet.
Root `openspec.yaml` exists but is empty (0 bytes) — it is not a usable config source.

## Workflow: OpenSpec (spec-driven)

This repo uses the OpenSpec workflow. The `openspec` CLI (v1.13.0) is installed globally.

- Specs live in `openspec/specs/<capability-path>/spec.md`
- Active changes live in `openspec/changes/<change-name>/` with artifacts:
  - `proposal.md` (what & why), `design.md` (how), `tasks.md` (steps),
    `specs/<capability-path>/spec.md` (spec *delta*, not the main spec)
- Completed changes are archived under `openspec/changes/archive/`
- Config: `openspec/config.yaml` (`schema: spec-driven`). Its `context` field is
  currently empty — once the tech stack is chosen, record it there so OpenSpec
  artifact generation sees it.

Use the OpenCode skills/commands rather than improvising:

- `/opsx-propose <description>` — create a change + all planning artifacts (planning only; never implement code in the same turn)
- `/opsx-apply` — implement tasks from a change
- `/opsx-archive` — archive a finished change and sync delta specs into `openspec/specs/`
- `/opsx-explore`, `/opsx-update`, `/opsx-sync` — explore / revise / sync without archiving

Useful CLI checks:

```sh
openspec context --json            # confirms openspec root (authoritative)
openspec list                      # active changes
openspec status --change <name>    # task progress for a change
openspec validate --specs          # validate specs
```

## Rules

- Planning workflows (`propose`, `explore`) must not edit project code; stop after artifacts and wait for a separate apply request.
- A change is complete only after `openspec archive` merges its deltas into `openspec/specs/`.
- `.opencode/` is tooling (commands, skills, plugin deps). Don't edit `node_modules` there.
- When adding project conventions (stack, commit style, layout), put them in `openspec/config.yaml` `context` and update this file — not both ad hoc.
