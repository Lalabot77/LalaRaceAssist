# Codex permissions for LalaRaceAssist

[Contract §1a](CODEX_CONTRACT.txt) governs authority. [Task template](CODEX_TASK_TEMPLATE.txt) · [Tracker #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

## What the CORE 015 audit showed

The owner had already decided which PRs could merge and which 15 remote refs could be removed. The application could still prompt during fetch, protection checks, publication, local writes and cleanup. The history shows the operations but cannot reliably count manual clicks. Record the operation, host and actual restriction when a prompt recurs. Do not count every command as a new owner decision.

|Situation|Action|
|---|---|
|The task covers a normal operation and the application permits it|Proceed and verify. Reuse the result until inputs change.|
|The task covers it but the application asks for access|Use the ordinary permission dialog for that operation. Explain the resource and purpose once. If denied, respect the denial, continue independent work and report the specific gap.|
|The application permits a merge, deletion, destructive action, material scope change, production acceptance or release|Check for explicit owner authority for that exact action first. A saved permission cannot supply it.|
|The owner already approved specific deletions|Refresh the live safety checks in §1a. Execute only the unchanged approved subset. Skip uncertain refs, record why and request a decision only on material changes.|

## Windows desktop and laptop

Configure each machine independently. The desktop is the active verification host. Apply the laptop guidance only when that host returns to service. Never copy credentials, trust databases or blanket allowlists between machines.

1. Open the intended checkout or dedicated worktree as the workspace. Use an approved private checkpoint directory outside tracked files and a dedicated scratch location for builds and tests. Check the active permission mode before starting. A read-only session can prompt on every edit. Switch to the permitted workspace editing mode for an implementation task if available. Keep read-only for inspection. Avoid broad access to the user profile, other repositories, replay library or SimHub installation.
2. On supported local clients, choose **Ask for approval** with workspace editing and on-request escalation. For a trusted project using the older sandbox settings, the equivalent project configuration is shown below. Review existing settings first. Do not commit machine settings with a policy change. Personal defaults in `~/.codex/config.toml` affect other projects. A trusted project can use `.codex/config.toml` for narrower scope. Managed policy can restrict either choice. [Approval modes](https://learn.chatgpt.com/docs/agent-approvals-security) · [Config layers](https://learn.chatgpt.com/docs/config-file/config-basic)

   ```toml
   approval_policy = "on-request"
   sandbox_mode = "workspace-write"

   [sandbox_workspace_write]
   network_access = false
   ```

3. Where the client uses [permission profiles](https://learn.chatgpt.com/docs/permissions), select the workspace profile (`:workspace`) instead of adding the older sandbox settings. Do not mix both schemes. Keep the supported [Windows sandbox](https://learn.chatgpt.com/docs/windows/windows-sandbox) and organisational controls in place. A protected Git directory, network request, sibling worktree or shared Git metadata may still require permission. Scope extra paths to the actual need. Never run the whole client as administrator to avoid prompts.
4. Prefer the authorised GitHub integration for PR, branch and protection reads when supported. Check the repository and remote before fetching. Use separate, predictable commands such as `git fetch origin` and `git ls-remote --heads origin`. Reuse one current inventory for related checks, then refresh mutable inputs immediately before a consequential action. Keep builds and regression runners sandboxed. Use the existing sign-in and request only the missing access when an API field is unavailable.

If repeated GitHub reads require command networking, ask the administrator about a dedicated [network profile](https://learn.chatgpt.com/docs/permissions) for the trusted project. Where supported, restrict it to the required HTTPS host (for example, `github.com` for Git or `api.github.com` for API reads). Domain filtering requires an active enforcing proxy. Enabling profile networking without the proxy can allow unrestricted destinations. Confirm enforcement before enabling access. A domain grant alone cannot limit writes or repository scope.

## Persistent exceptions

Start without exceptions. For a recurring, reviewed read on a trusted checkout, a maintainer can evaluate a project-local [Codex rule](https://learn.chatgpt.com/docs/agent-configuration/rules) where supported. Rules are experimental. This example is documentation only. Test it in an inactive file before deciding whether to install it under `.codex/rules/` and restart Codex.

```python
prefix_rule(
    pattern = ["git", "ls-remote", "--heads", "origin"],
    decision = "allow",
    justification = "Inspect branch heads for a verified origin",
    match = ["git ls-remote --heads origin"],
    not_match = ["git ls-remote --heads other", "git push origin main"],
)
```

With the sample saved as `review.rules` outside active configuration, inspect both decisions without executing either Git operation.

```text
codex execpolicy check --rules review.rules -- git ls-remote --heads origin
codex execpolicy check --rules review.rules -- git push origin main
```

Only the first should match this rule. A prefix permits trailing arguments and does not pin a URL or repository. An allow rule can permit execution outside the sandbox. Decline it if the remote, checkout or trailing arguments cannot be trusted. User-level saved rules may affect every repository. To revoke an exception remove just that rule from the active layer, restart and recheck.

Do not persist broad shell, interpreter, credential, network, arbitrary API, Git write or deletion commands. Even `git fetch origin` can take additional options and refspecs. Prefer a bounded app grant or single operation when the command cannot be constrained safely. Keep session prompts for exceptions that need them. No blanket auto-approval, unrestricted network or full-access mode is required.

## Cloud

Use a [reusable Codex Cloud environment](https://learn.chatgpt.com/docs/environments/cloud-environments) for the selected repository. Restrict repository access, prepare the required dependencies once, keep unrestricted internet off and add only necessary destinations. For example, allow `api.github.com` only if a direct API read is necessary. A hostname alone does not constrain HTTP methods, repositories or credentials. Prefer the repository integration and least-privilege access. Review the effective network policy, including any destinations added by secrets. Keep private Windows evidence and credentials out of the environment.

For [Codex Cloud (Legacy)](https://learn.chatgpt.com/docs/cloud/internet-access), setup has network access and the agent starts offline by default. If direct reads are essential, select only required domains and methods such as GET and HEAD where offered. A read-only method list will not support every Git transport. Use supported repository operations for publication. Local Windows rules do not configure hosted execution. Managed controls and connector approvals still apply.

## Verify and close

Try a harmless repository read, a scratch edit within the authorised workspace and a normal documentation check. Verify the active boundary using the rule checker or effective settings. Never perform a real deletion or merge as a permissions test. If prompts persist, identify the failing layer before proposing a change.

Plan permanent documentation in the active PR. Report completed actions once on #881 with links to the owning issues, accepted SHA, rollback reference, closure and housekeeping results. For example, recording that #999 merged and #989–991 closed needs a tracker entry. A change to the approval policy belongs in the existing #998 review. Do not open a chain of PRs just to record the preceding merge.
