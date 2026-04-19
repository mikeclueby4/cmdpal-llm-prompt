---
description: "Use when editing the Gemini backend, changing Gemini REST calls, updating request or response shapes, or reviewing Gemini API drift. Check Context7 with /websites/ai_google_dev_gemini-api for the exact Gemini API endpoint or function before writing code."
name: "Gemini Backend Context7 First"
applyTo: "LLMPrompt/Backends/GeminiBackend.cs"
---

# Gemini Backend Guidance

- Before changing this file, query Context7 with `/websites/ai_google_dev_gemini-api` for the exact Gemini API endpoint, method, or request field involved.
- Treat Context7 as the source of truth for Gemini endpoint paths, API versions, headers, request JSON shape, response fields, and model naming.
- Keep the repository constraint from [AGENTS.md](../../AGENTS.md): use raw `HttpClient` HTTPS calls and do not introduce Gemini SDK packages.
- Make the smallest change that aligns the code with the documented Gemini API contract.
- If the code intentionally differs from current docs because of a project constraint, preserve that constraint and explain the mismatch.
- After edits, run a targeted build or validation step when practical.