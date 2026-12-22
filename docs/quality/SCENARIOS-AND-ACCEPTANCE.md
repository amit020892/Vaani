# Real-world Scenarios and Acceptance

Convert each scenario into an automated unit/integration test or a recorded manual test.

## Input and language
1. “Call Rahul” text search returns candidates without opening dialer.
2. “राहुल को कॉल करो” finds the equivalent contact.
3. Devanagari and Arabic digits compare in number search.
4. Mixed-script “Rahul को call करो” is understood.
5. Case, punctuation, and extra spaces do not break search.
6. Empty input asks for input; it never lists all contacts.
7. Speech provider failure leaves text usable.
8. Partial speech is provisional and cannot dial.
9. User edits transcript before search.
10. Cancel stops recognition promptly.

## People and numbers
11. One person/one number shows review and explicit Dial.
12. One contact with mobile/work numbers shows both.
13. Duplicate rows deduplicate without losing labels.
14. Two people named Rahul appear separately.
15. Organization/account clues appear only when available.
16. Same-name people without clues still require choice.
17. Recency is context, never silent number selection.
18. Contact/history records are not merged on weak name similarity.
19. Contact with no number has a clear state.
20. Malformed number cannot be dialed.
21. Unknown call-log number is marked unknown.
22. Withheld caller ID is not dialable.
23. International number retains country code.
24. Extension/pause characters are preserved only when validated.

## History
25. “Last number used for Priya” ranks newest matching call-log number.
26. “Show recent calls” never launches a call.
27. Empty history has its own empty state.
28. Call-log denial explains recency unavailable.
29. Provider failure differs from no match.
30. Incoming/outgoing/missed/rejected labels are correct where available.
31. Time uses device local timezone and handles date boundaries.
32. Changed number owner is not inferred from cached name alone.

## Permissions and lifecycle
33. Microphone denied: text works.
34. Contacts denied: literal number can open dialer.
35. Call-log denied: contact lookup works.
36. Permission revoked in Settings is rechecked on next use.
37. Permanently denied permission shows Settings guidance.
38. Missing speech service gives text fallback.
39. Backgrounding during recognition follows documented lifecycle behavior.
40. Incoming call interrupts recognition without stuck UI.
41. Rotation/recreation does not duplicate listeners.
42. Notification stop action stops recognizer/service.
43. Battery/OEM interruption is recoverable without endless retry.
44. Repeated taps cannot create overlapping sessions.

## Dialing and accessibility
45. Search never initiates a call automatically.
46. Dial opens Android dialer with selected number.
47. Cancel does not launch dialer.
48. Direct-call setting is off by default and permission-gated.
49. Ambiguous candidate cannot be direct-called.
50. Missing dialer shows recoverable error.
51. Malformed URI cannot launch unintended intent.
52. Vaani never claims a call connected.
53. Controls have accessible labels/focus order.
54. Large font scale and touch targets remain usable.
55. Hindi renders without clipping.
56. Loading/empty/permission/error/success states differ.
57. Cancelled/stale search cannot overwrite newer results.
58. Large address book does not block UI thread.
59. Equal-score ordering is deterministic.
60. Logs and exported diagnostics contain no sensitive values.

Record commit, APK SHA-256, device/Android version, permission states, synthetic phrase, expected/actual behavior, battery state, and sanitized logs. Never attach unredacted contacts or call history.
