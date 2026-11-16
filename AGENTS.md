# Agent guidelines

## House rules

- **Stop the processes you start.** This repository is often run locally with Aspire
  (`aspire start` / `aspire run`) and attached to a debugger. If you start the stack,
  a dev server, or any long-running process to verify work, stop it when that work is
  done (`aspire stop --all --non-interactive`, then terminate leftover
  `AiGateway.*` / `dcp` processes). Do not leave your own instance running over the
  user's.
- Before stopping anything the user may already have running, ask first.
