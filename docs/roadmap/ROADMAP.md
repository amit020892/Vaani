# Product Roadmap

The repository is an early prototype. Deliver one milestone at a time and verify each on a real Android device.

## 0 — Stable foundation
- [ ] Verify MAUI Blazor startup and packaged wwwroot assets.
- [ ] Build/install Debug and Release APK.
- [ ] CI restore/build/test and artifact validation.
- [ ] Record device, Android version, commit, checksum.
Exit: no blank screen; startup/navigation/recovery verified.

## 1 — Text-first contact search
- [x] Search composer and keyboard submission.
- [x] Contact lookup without microphone permission.
- [x] Typed permission/provider outcomes.
- [x] Group by stable contact identity.
- [x] Multi-number and duplicate-name chooser.
- [x] ACTION_DIAL after explicit selection.
- [ ] Synthetic unit tests and Android build/device verification.
Exit: input, grouping, permission, and safe-dial scenarios pass.

## 2 — Recent call intelligence
- [ ] Define “last used” precisely.
- [ ] Request call-log permission just in time.
- [ ] Join history numbers to contacts safely.
- [ ] Show recency and recent calls.
- [ ] Contact-only fallback on denial.
- [ ] Verify Android and Play policy eligibility.

## 3 — Bilingual request understanding
- [ ] English/Hindi/mixed-script parser.
- [ ] Devanagari digit normalization.
- [ ] Transliteration and typo-tolerant matching.
- [ ] Clarification/correction flow.
- [ ] Regression corpus.

## 4 — Push-to-talk voice
- [ ] Accessible microphone/live transcript.
- [x] Editable transcript before search.
- [ ] Recognizer failure/interruption handling.
- [ ] Foreground service lifecycle verified.
- [ ] No microphone use while idle.

## 5 — Privacy, accessibility, battery
- [ ] Privacy settings and data clearing.
- [ ] Redacted diagnostics.
- [ ] TalkBack, font scaling, contrast, touch targets.
- [ ] OEM battery tests without blanket exemption.
- [ ] Permission revocation/lifecycle tests.

## 6 — Release readiness
- [ ] Stable protected signing key and recovery plan.
- [ ] Target SDK and permission policy review.
- [ ] Privacy disclosures match shipped code.
- [ ] Artifact provenance/checksum validation.
- [ ] Release and Netlify tested end-to-end.
- [ ] Device verification recorded.

Keep the navy/green/light theme. Build an APK at each Android milestone and test it before continuing. Do not make ADB a mandatory user step.
