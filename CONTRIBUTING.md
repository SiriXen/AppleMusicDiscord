# Contributing

1. Create a focused branch for your change.
2. Keep media detection, artwork resolution, and Discord transport separated.
3. Do not add Apple Music account sign-in, cookies, or credential collection.
4. Avoid logging private file paths or unrelated system media metadata.
5. Run the Windows CI build before opening a pull request.
6. Document behavior that cannot be tested outside Windows.

## Commit style

Use clear messages such as:
- `feat(media): handle Apple Music session changes`
- `feat(presence): publish track activity`
- `fix(timeline): preserve elapsed time on resume`
