# Analiza

## Zahtevi

### Funkcionalni
- evidencija pacijenata
- zakazivanje termina bez preklapanja
- odontogram
- istorija intervencija
- izvoz podataka
- PDF karton
- prijava korisnika

### Nefunkcionalni
- desktop aplikacija za Windows
- podaci u SQL Server bazi
- poruke o gresci razumljive korisniku
- osnovna zastita lozinki (hash)

## Korisnicke uloge

| Uloga | Opis | Prava |
| --- | --- | --- |
| Administrator | Upravlja sistemom i korisnicima | Sve funkcije, ukljucujuci upravljanje korisnicima i uvoz/izvoz podataka |
| Stomatolog | Svakodnevni rad sa pacijentima | Pacijenti, termini, odontogram, intervencije, PDF karton |

## Slučajevi koriscenja

| Oznaka | Naziv | Akter |
| --- | --- | --- |
| UC1 | Prijava korisnika | Administrator, Stomatolog |
| UC2 | Upravljanje pacijentima | Stomatolog |
| UC3 | Pretraga, filtriranje i sortiranje pacijenata | Stomatolog |
| UC4 | Zakazivanje termina | Stomatolog |
| UC5 | Vodjenje odontograma | Stomatolog |
| UC6 | Evidencija intervencija | Stomatolog |
| UC7 | Izvoz i uvoz podataka (JSON, XML) | Administrator |
| UC8 | PDF karton pacijenta | Stomatolog |
| UC9 | Statistika ordinacije | Administrator |

