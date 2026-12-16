# Baza danych ZPI Connect (Docker + PostgreSQL)

## Pierwsze uruchomienie
1. Skopiuj `.env.example` do `.env` w katalogu głównym repozytorium.
2. Uruchom kontener:
   ```bash
   docker compose up -d
   ```
3. Skrypty init/01_schema.sql oraz init/02_seed.sql wykonają się automatycznie przy pierwszym utworzeniu wolumenu.