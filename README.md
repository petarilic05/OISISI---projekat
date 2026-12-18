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
- MVC šablon: kontroleri AutorController i KnjigaController
- Observer šablon: Subject i IObserver (zajednički za ceo projekat)
- DTO klase: AutorDTO i KnjigaDTO
- Glavni prozor i Toolbar (#glavni_prozor #toolbar)
- Autori: #prikaz_autora #dodavanje_autora #izmena_autora #brisanje_autora
- Knjige: #prikaz_knjiga #brisanje_knjige

## Struktura
- `Core`: modeli (`Models`), DAO klase (`DAO`), servisi (`Services`), interfejsi (`Interfaces`), Observer šablon (`Observer`) i Serializer (`Utils`)
- `WpfClient`: glavni prozor, dijalozi (`Views`), kontroleri (`Controllers`) i DTO klase (`DTO`)
- `Data`: CSV datoteke sa podacima

## Arhitektura
Projekat koristi MVC šablon:
- **Model**: klase podataka i pristup podacima (Core)
- **View**: prozori i dijalozi (WpfClient)
- **Controller**: povezuje prozore sa podacima i servisima

Prozor je posmatrač (Observer) DAO klasa: kad se podaci promene, tabele se osveže automatski. Prozori sa kontrolerima razmenjuju podatke preko DTO klasa.

## Pokretanje
Otvoriti `sajam_knjiga.slnx` u Visual Studiju i pokrenuti projekat `WpfClient`