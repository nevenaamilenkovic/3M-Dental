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

### UC1 – Prijava korisnika
- **Akter:** Administrator, Stomatolog
- **Preduslov:** korisnik ima nalog u sistemu
- **Glavni tok:**
  1. Korisnik pokrece aplikaciju.
  2. Sistem prikazuje formu za prijavu.
  3. Korisnik unosi korisnicko ime i lozinku i klikne „Prijavi se".
  4. Sistem proverava podatke.
  5. Sistem otvara glavni prozor sa funkcijama koje odgovaraju ulozi korisnika.
- **Alternativni tok:** ako su podaci netacni, sistem prikazuje poruku
  „Netacno korisnicko ime ili lozinka" i ostaje na formi za prijavu.
- **Postuslov:** korisnik je prijavljen i sistem zna njegovu ulogu.

### UC2 – Upravljanje pacijentima
- **Akter:** Stomatolog
- **Preduslov:** korisnik je prijavljen
- **Glavni tok:**
  1. Korisnik otvara ekran „Pacijenti".
  2. Sistem prikazuje tabelu sa svim pacijentima.
  3. Korisnik bira akciju: dodavanje, izmena ili brisanje.
  4. Kod dodavanja ili izmene korisnik unosi ime, prezime i datum rodjenja i, opciono, kontakt telefon i klikne „Sacuvaj".
  5. Sistem proverava podatke i snima izmene u bazu.
  6. Kod brisanja sistem trazi potvrdu, pa brise pacijenta zajedno sa njegovim terminima, intervencijama i odontogramom.
- **Alternativni tokovi:**
  - Ako obavezno polje nije popunjeno, sistem prikazuje poruku „Ime i prezime su obavezni" i ne snima podatke.
  - Ako je datum rodjenja u buducnosti, sistem prikazuje poruku „Datum rodjenja ne moze biti u buducnosti".
  - Ako je telefon unet u neispravnom formatu, sistem prikazuje poruku „Broj telefona nije ispravan".
  - Ako korisnik odustane od brisanja, nista se ne menja.
- **Postuslov:** podaci o pacijentu su dodati, izmenjeni ili obrisani u bazi.

### UC3 – Pretraga, filtriranje i sortiranje pacijenata
- **Akter:** Stomatolog
- **Preduslov:** korisnik je prijavljen i nalazi se na ekranu „Pacijenti"
- **Glavni tok:**
  1. Korisnik unosi deo imena ili prezimena u polje za pretragu.
  2. Sistem odmah prikazuje samo pacijente koji odgovaraju unetom tekstu.
  3. Korisnik po potrebi bira datum rodjenja kao dodatni filter.
  4. Korisnik klikne na zaglavlje kolone u tabeli.
  5. Sistem sortira pacijente po izabranoj koloni, rastuce ili opadajuce.
- **Alternativni tok:** ako nijedan pacijent ne odgovara kriterijumu, sistem prikazuje praznu tabelu i poruku „Nema pacijenata koji odgovaraju pretrazi".
- **Postuslov:** prikazana je filtrirana i sortirana lista; podaci u bazi se ne menjaju.

### UC4 – Zakazivanje termina
- **Akter:** Stomatolog
- **Preduslov:** korisnik je prijavljen i pacijent postoji u sistemu
- **Glavni tok:**
  1. Korisnik otvara ekran „Termini".
  2. Korisnik bira pacijenta.
  3. Unosi datum, vreme pocetka, trajanje i napomenu.
  4. Klikne „Sacuvaj".
  5. Sistem proverava da li se termin preklapa sa postojecim terminima.
  6. Sistem snima termin i prikazuje ga u listi termina.
- **Alternativni tokovi:**
  - Ako se termin preklapa, sistem prikazuje poruku „U tom terminu je vec zakazan drugi pacijent" i nista ne snima.
  - Ako je trajanje krace od 5 minuta, sistem prikazuje poruku „Termin mora trajati najmanje 5 minuta".
- **Postuslov:** novi termin je sacuvan u bazi.

### UC5 – Vodjenje odontograma
- **Akter:** Stomatolog
- **Preduslov:** korisnik je prijavljen i izabran je pacijent
- **Glavni tok:**
  1. Korisnik otvara ekran „Odontogram" za izabranog pacijenta.
  2. Sistem prikazuje semu zuba (FDI numeracija 11–48) u bojama koje odgovaraju trenutnom statusu.
  3. Korisnik klikne na zub.
  4. Korisnik bira novi status (npr. zdrav, karijes, plomba, krunica, izvadjen).
  5. Sistem snima novi status i odmah osvezava prikaz zuba.
- **Alternativni tok:** ako izbor statusa ne uspe da se snimi (npr. greska u vezi sa bazom), sistem prikazuje razumljivu poruku i zadrzava prethodni status.
- **Postuslov:** status zuba je sacuvan u bazi.

### UC6 – Evidencija intervencija
- **Akter:** Stomatolog
- **Preduslov:** korisnik je prijavljen i izabran je pacijent
- **Glavni tok:**
  1. Korisnik otvara ekran „Intervencije" za izabranog pacijenta.
  2. Sistem prikazuje istoriju intervencija sortiranu po datumu.
  3. Korisnik klikne „Nova intervencija".
  4. Unosi datum, broj zuba, opis i status zuba posle intervencije.
  5. Klikne „Sacuvaj".
  6. Sistem snima intervenciju i azurira status zuba u odontogramu.
- **Alternativni tokovi:**
  - Ako broj zuba nije ispravan (nije u FDI opsegu 11–18, 21–28, 31–38, 41–48), sistem prikazuje poruku „Neispravan broj zuba".
  - Ako opis nije unet, sistem prikazuje poruku „Opis intervencije je obavezan".
- **Postuslov:** intervencija je sacuvana u bazi i povezana sa pacijentom.

### UC7 – Izvoz i uvoz podataka (JSON, XML)
- **Akter:** Administrator
- **Preduslov:** korisnik je prijavljen kao administrator
- **Glavni tok (izvoz):**
  1. Korisnik bira „Izvoz podataka".
  2. Bira format: JSON ili XML.
  3. Sistem otvara dijalog za izbor lokacije i naziva fajla.
  4. Sistem upisuje sve pacijente sa njihovim podacima u izabrani fajl.
  5. Sistem prikazuje poruku o uspesnom izvozu.
- **Glavni tok (uvoz):**
  1. Korisnik bira „Uvoz podataka" i izabere JSON ili XML fajl.
  2. Sistem cita fajl i proverava podatke.
  3. Sistem dodaje nove pacijente, a preskace one koji vec postoje.
  4. Sistem prikazuje koliko je pacijenata uvezeno.
- **Alternativni tok:** ako fajl nije ispravnog formata ili ne moze da se procita, sistem prikazuje poruku „Fajl nije ispravan ili ne moze da se procita" i nista ne menja u bazi.
- **Postuslov:** podaci su sacuvani u fajlu (izvoz) ili dodati u bazu (uvoz).

### UC8 – PDF karton pacijenta
- **Akter:** Stomatolog
- **Preduslov:** korisnik je prijavljen i izabran je pacijent
- **Glavni tok:**
  1. Korisnik klikne „PDF karton".
  2. Sistem otvara dijalog za izbor lokacije fajla.
  3. Sistem pravi PDF sa podacima o pacijentu, listom intervencija i zakazanim terminima.
  4. Sistem otvara napravljeni PDF.
- **Alternativni tok:** ako fajl ne moze da se snimi (npr. isti PDF je vec otvoren u drugom programu), sistem prikazuje poruku „PDF ne moze da se sacuva. Zatvorite fajl ako je otvoren i pokusajte ponovo."
- **Postuslov:** PDF karton je sacuvan na izabranoj lokaciji.

### UC9 – Statistika ordinacije
- **Akter:** Administrator
- **Preduslov:** korisnik je prijavljen kao administrator
- **Glavni tok:**
  1. Korisnik otvara ekran „Statistika".
  2. Korisnik bira vremenski period.
  3. Sistem prikazuje ukupan broj pacijenata, broj termina i broj intervencija u periodu.
  4. Sistem prikazuje najcesce vrste intervencija.
- **Alternativni tok:** ako u izabranom periodu nema podataka, sistem prikazuje nule i poruku „Nema podataka za izabrani period".
- **Postuslov:** statistika je prikazana; podaci u bazi se ne menjaju.
