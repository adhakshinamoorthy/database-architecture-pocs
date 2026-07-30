# Security policy

## Supported versions

This portfolio repository tracks the latest commit on `main`; there are no supported release branches.

## Reporting a vulnerability

Do not open a public issue for a suspected vulnerability or exposed credential. Use GitHub's private vulnerability reporting feature when available, or contact the repository owner through the links on the GitHub profile.

Include the affected project, reproduction steps, impact, and any suggested remediation. Never include live credentials or private customer data.

## Sample configuration

The repository intentionally excludes `.env`, user-secrets, cloud account keys, and deployable database credentials. Values in `.env.example` are placeholders for local development only.
