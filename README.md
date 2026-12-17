# Sajam knjiga

Projektni zadatak iz predmeta Osnovi informacionih sistema i softverskog inženjerstva.

## Autori
- Student 1: Dušan Soro
- Student 2: Petar Ilić

## Podela posla

### Dušan Soro
- 

### Petar Ilić
- Modeli: Adresa, Autor, Knjiga (#adresa #autor #knjiga)
- DAO: AutorDao, KnjigaDao
- Zajedničko: ISerijalizacija, Serializer
- Servisi: AutorService, KnjigaService
- Glavni prozor i Toolbar (#glavni_prozor #toolbar)
- Autori: #prikaz_autora #dodavanje_autora #izmena_autora #brisanje_autora
- Knjige: #prikaz_knjiga #brisanje_knjige
- Pretraga: #pretraga_autora #pretraga_knjiga
- Sortiranje: #sortiranje_autora #sortiranje_knjiga
- Akceleratori (Ctrl+N dodavanje, Ctrl+E izmena, Ctrl+D brisanje, Ctrl+F pretraga)
- Paginacija tabela autora i knjiga (16 unosa po strani)

## Struktura
- `Core`: modeli, DAO klase, servisi, interfejsi i Serializer
- `WpfClient`: glavni prozor i dijalozi (Views)
- `Data`: CSV datoteke sa podacima

## Pokretanje
Otvoriti `sajam_knjiga.slnx` u Visual Studiju i pokrenuti projekat `WpfClient`