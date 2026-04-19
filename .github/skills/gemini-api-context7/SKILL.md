---
name: gemini-api-context7
description: 'Use when coding against the Gemini API, updating Gemini REST calls, checking Gemini request or response shapes, or changing model endpoint usage. First resolve against Context7 libraryId /websites/ai_google_dev_gemini-api and query the exact Gemini API endpoint or function before writing code.'
argument-hint: 'What Gemini API endpoint, function, or behavior are you implementing?'
---

# Gemini API Context7 First

## When to Use

- Implementing or changing Gemini API integrations.
- Updating request payloads, response parsing, headers, or endpoint paths.
- Verifying model names, API versions, or request body fields before coding.
- Reviewing existing Gemini API code for drift from current docs.

## Core Rule

Before writing or changing Gemini API code, always query Context7 with libraryId `/websites/ai_google_dev_gemini-api` for the exact endpoint, method, or function being used.

Do not rely on memory for Gemini API request shapes, headers, model naming, or versioned endpoint paths when Context7 can confirm them first. Your training cut-off was a long time ago, and AI APIs evolve rapidly.

## Procedure

1. Identify the exact Gemini API behavior being implemented or changed.
2. Query Context7 using libraryId `/websites/ai_google_dev_gemini-api` for that specific behavior.
3. Extract the concrete contract from the docs:
   - HTTP method
   - endpoint path and API version
   - required headers
   - request JSON shape
   - relevant response fields
   - model naming used in the example
4. Compare the current code against the documented contract before editing.
5. Clarify with user if any discrepancies or uncertainties arise between the docs and the current code.

## Decision Points

- This skill **only** describes the raw **HTTP API**.
- If the docs return multiple variants, prefer structured JSON input/output. 
- If the current code intentionally differs from the docs because of a repository constraint, preserve the constraint and document the mismatch in your response.

## Completion Checks

- The exact Gemini API surface was looked up in Context7 before code changes.
- The final code matches the documented endpoint, headers, and payload structure.
- Any intentional deviation from the docs is explicit and justified.
- Validation was attempted, or the reason it could not be run is stated.
