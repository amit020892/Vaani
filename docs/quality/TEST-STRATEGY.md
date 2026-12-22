# Test Strategy

## Test pyramid
**Domain/unit:** intent parsing, Hindi/English normalization, Devanagari digits, transliteration, matching, duplicate grouping, ambiguity thresholds, stable ordering, cancellation, and no-auto-dial rule.

**Application:** fake repositories, permissions, speech, clock, and dialer. Verify just-in-time permission, typed failures, contact-only fallback, recency ranking, cancellation, and no direct call for ambiguous results.

**Android integration/manual:** Contacts Provider, CallLog provider, permission revocation, recognizer availability, ACTION_DIAL, notification stop, lifecycle cleanup, battery/OEM behavior.

**UI:** keyboard search, voice start/stop, editable transcript, grouped people, number chooser, duplicate-name chooser, accessibility, Hindi rendering, font scale, and empty/error states.

## Synthetic test data
Use fictional names and non-routable test numbers. Include duplicate names, one person with several labels, duplicate numbers, Hindi/Latin variants, similar names, unknown history numbers, international/malformed values, and incoming/outgoing/missed history. Never commit real address books or call logs.

## CI stages
1. Checkout and .NET SDK.
2. Restore.
3. Formatting check.
4. Domain/application tests.
5. Android Debug build.
6. Android Release APK publish.
7. APK existence, size, SHA-256.
8. Upload immutable artifact.

A green CI build is not device verification. Record device verification separately against exact commit and checksum.

## Manual record
Commit SHA, APK SHA-256, device/Android version, app version/configuration, permission state, language and synthetic phrase, expected/actual behavior, battery state, sanitized logs.

Every fixed defect should add a regression test at the lowest layer that reproduces it.
