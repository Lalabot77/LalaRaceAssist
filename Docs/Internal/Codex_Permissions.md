# Codex permissions for LalaRaceAssist

[Contract §1a](CODEX_CONTRACT.txt) governs authority. [Task template](CODEX_TASK_TEMPLATE.txt) · [Tracker #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

## What the CORE 015 audit showed

The owner supplied eleven examples of in-chat requests, grouped below by the ten operations involved. Some requests recurred. The manual click count is unknown. Record the operation, host and restriction when a prompt recurs.

**Conversational standing authority** tells Codex which routine actions to take without asking the owner again. **Persistent execution permissions** are settings actually saved and enforced by the client, operating system or integration. Their scope and lifetime vary. An approved task cannot unlock a blocked operation. A saved permission cannot authorise a new task or destructive decision.

### Execution permission evidence

|CORE 015 example|Authority within the assigned task|Narrowest practical execution access|
|---|---|---|
|Git fetch|Routine. Verify origin and reuse the result while current.|Use the trusted checkout and authenticated Git transport. Fetch updates local Git metadata. Prefer a bounded repository grant if available. Otherwise allow the specific fetch when prompted.|
|Remote branch inspection|Routine. Compare cached refs and refresh live tips before consequential actions.|Use `git branch -r` locally. Prefer a repository-scoped remote read. For recurring live checks see [persistent exceptions](#persistent-exceptions).|
|Task branch pushes|Routine for the named candidate branch after checking destination and diff.|Use authenticated publication limited to that branch where supported. Otherwise retain individual execution review. Never remember a push prefix.|
|Read-only GitHub repository and protection checks|Routine for repository settings, branch protections and automatic branch deletion status.|Use the GitHub integration with the required repository read permissions. Report unavailable fields as unknown. Do not change settings to inspect them.|
|Existing authenticated GitHub access|Reuse the intended account for the authorised operation.|Use the supported connector, Git credential manager or signed-in GitHub CLI as applicable. The owner handles first sign-in or renewal. Never expose tokens or grant general access to the credential store.|
|Branch deletion previews|Verify the proposed list without changing remote refs. A preview grants no deletion authority.|Prefer read-only ref comparisons. If an authorised dry run needs push access, review that exact invocation once. No persistent push grant.|
|Previously approved branch deletion execution|Apply only the recorded decision for the exact refs and tips after fresh §1a checks. The [15 completed deletions](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7867376709) confer no future authority.|Keep execution permission one-time. Stop on material drift, respect batch conditions and verify the remote result before any retry.|
|Documentation writes|Routine for approved paths. CORE 015 saved programme status.|Use workspace editing in the dedicated worktree. No write access to sibling repositories or the whole user profile.|
|Task branch commits|Routine after inspecting staged paths and branch identity.|Use normal Git in the worktree. Protected Git metadata may still prompt. Avoid blanket Git or shell allowances.|
|Local checkpoint writes|Routine for private continuity records.|Reuse a dedicated writable task folder outside Git. A session directory grant expires with the session. Verify the saved record is readable.|

|Situation|Action|
|---|---|
|The task covers a normal operation and the application permits it|Proceed and verify. Reuse the result until inputs change.|
|The task covers it but the application asks for access|Use the ordinary permission dialog for that operation. Explain the resource and purpose once. If denied, respect the denial, continue independent work and report the specific gap.|
|The application permits a merge, deletion, destructive action, material scope change, production acceptance or release|Check for explicit owner authority for that exact action first. A saved permission cannot supply it.|
|The owner already approved specific deletions|Refresh the live safety checks in §1a. Respect all-or-nothing conditions. Only execute a safe subset if the approval allows splitting the batch. Record skipped refs and escalate material changes.|

## Windows desktop and laptop

### Owner setup for unattended routine work

|When|Owner action|What persists|
|---|---|---|
|Desktop before unattended work|Open the trusted task worktree, select workspace editing and on-request approvals, verify Git and GitHub sign-in for this repository, and create a private checkpoint folder. Check the [Windows launch example](Laptop_Development_Handover.md#execution-permissions).|Saved project settings and supported account sessions can survive restart. Select only the paths needed by this task. Reapply session-only paths on launch.|
|Laptop when assigned|Repeat the checks on its own worktree and account. Keep inspection read-only where possible. For a replay inventory grant only required metadata reads and report writes. Leave runtime access idle unless assigned.|Verify local settings independently. Do not assume desktop grants apply or copy credentials.|
|Either host if prompts recur|Review only the recurring restriction. Where permitted, enable automatic review for eligible requests in a trusted session or evaluate a narrowly scoped saved read rule. Review effective settings after restart.|Automatic review evaluates each request and can decline it. A saved rule lasts only in its configured scope. Neither removes UAC, sign-in or protection checks.|

Before leaving a task unattended, verify its normal read and write paths and checkpoint access. Use the next legitimate Git operation to check protected access. If a required prompt cannot be resolved unattended, checkpoint the blocked step and continue other authorised work. Do not disable safeguards to guarantee a prompt-free run.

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
