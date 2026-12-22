# Security, Privacy, Permissions, and Battery

## Sensitive data
Contacts, call-history numbers/timestamps/direction, active microphone audio, transcripts, and preferences are sensitive. The core product does not need a Vaani account or remote address book.

## Data minimization
- Read contacts only when a search starts.
- Read call history only for a history/recency feature after explaining why.
- Request minimal columns and bounded rows; close cursors promptly.
- Keep transcript/results in memory for the current session; do not persist by default.
- Do not upload contacts, call history, numbers, or transcripts to Vaani servers.
- Do not put personal data in analytics, crash reports, logs, or issue attachments.
- If search history is ever persisted, define retention, encryption, and clear-data controls first.

## Contextual permissions
| Capability | Permission | Ask when |
|---|---|---|
| Contact lookup | Contacts read | User starts contact search |
| Voice | Microphone/recognizer | User taps microphone |
| Recent calls | Call-log read | User requests recency/history |
| Direct call | CALL_PHONE | Only after explicit opt-in and confirmation |
| Notifications | Runtime notification permission as applicable | Explain listening status |

Text must work without microphone permission. Contact-only results remain useful when call-log permission is denied. Literal number entry remains an option when contacts are denied.

**Store-policy warning:** Android call-log permissions are sensitive and Google Play restricts their use to qualifying core use cases/default handlers or approved exceptions. Verify current Android and Play eligibility before public release. A permission prompt working on a device does not prove store approval.

## Dialing safety
Default to Android ACTION_DIAL; the user completes the call in the system dialer. Never auto-call after one result. Never direct-call a fuzzy/ambiguous person or a number chosen only by recency. Direct-call mode, if retained, is off by default and separately explained. Validate/encode dial URIs using Android APIs.

## Speech disclosure
Speech may be handled by Android's system recognizer or another configured provider. Do not promise offline/on-device recognition unless the actual provider guarantees it. Disclose network/provider behavior before first use. Do not retain audio after recognition.

## Battery
Push-to-talk only; no wake word in first release. Start after visible user action. Show listening state and stop control. Stop recognizer and foreground service on completion, cancel, error, navigation, and shutdown. Do not poll contacts/history in background. Do not request battery-optimization exemption as a blanket requirement. Follow Android foreground-service restrictions.

## Threat controls
| Risk | Control |
|---|---|
| Wrong-person call | Person/number choice; no auto-call |
| PII in logs | Redacted structured logs |
| Overbroad access | Minimal projections, limits, just-in-time permissions |
| Permission denial | Typed state, settings guidance, fallback |
| Malformed number | URI builder and validation |
| Stale async results | Cancellation/request IDs |
| Stuck microphone | Lifecycle cleanup and notification stop |
| APK tampering | Signed release and SHA-256 |

## Release checklist
- [ ] Permission rationale matches actual code.
- [ ] No PII in logs, analytics, crash reports, screenshots.
- [ ] Call-log distribution eligibility reviewed.
- [ ] Speech provider/network behavior disclosed accurately.
- [ ] Text-only and permission-denied paths tested.
- [ ] Direct call disabled by default.
- [ ] Foreground service stops on all terminal paths.
- [ ] Backup behavior reviewed.
- [ ] Privacy policy matches shipped behavior.
