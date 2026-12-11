# Što je indeks i kako ubrzava upit? Navedite dva stupca u svojoj bazi na koja biste stavili indeks i objasnite zašto baš na njih.
Indeks je struktura koja pokazuje na stupac čime se omogućuje brže postupanje podatcima. Indeks u ovoj bazi podataka bi dobro došao na stupcima `product_name` i `webshop_reservation_product.reservation_id` jer se `product_name` često koristi za pretraživanje, a `webshop_reservation_product.reservation_id` jer se koristi za povezivanje tablica proizvoda i narudžbe.

# Objasnite kardinalnost na primjeru iz svoje baze. Na kojem stupcu indeks ima smisla, a na kojem (npr. status narudžbe) često ne pomaže i zašto?
Kardinalnost je mjera različitosti nekog stupca. Što su stupci raznolikiji (ima ih što više različitih) to je kardinalnost veća. Indeksi najbolje rade ako je kardinalnost visoka, primjerice na stupcu `reservation_date` jer ima mnogo različitih datuma, dok za stupac `reservation_status` nema puno smisla jer postoje samo četiri moguće vrijednosti za taj stupac.

# Čemu služi EXPLAIN ANALYZE? Što znači Seq Scan, a što Index Scan u planu izvršavanja i kako po planu vidite da je indeks stvarno pomogao?
EXPLAIN ANALYZE služi za analizu SQL upita, na koji način ga izvršava i koliko dugo. Kod Seq Scan baza pregledava cijelu tablicu redak po redak, a kod Index Scan koristi indeks kako bi pronašla ono što traži. Ako vidimo da je vrijeme izvršavanja kraće, to znači da je indeks pomogao.

# Zašto ne bi dodali indexe na sve stupce, je li bi to ubrzalo rad cijele baze? Što se događa s INSERT i UPDATE operacijama kad tablica ima puno indeksa?
Ne bi dodali indekse na sve stupce jer usporavaju INSERT i UPDATE operacije jer bi tada baza podataka morala upisivati i u tablice i u indekse.

# Što je transakcija? Navedite konkretan primjer u ovom webshopu gdje je transakcija obavezna.
Transakcija su operacije grupirane u jedno koje se izvršavaju po principu ACID (sve ili ništa). Transakcija je obavezna kod unosa proizvoda u rezervaciju jer treba dodati podatke u tablicu `webshop_reservation_product` i ažurirati dostupnu količinu u tablici `webshop_product`.

# Čemu služe VACUUM i autovacuum i zašto uopće nastaju „mrtvi“ redci u bazi?
VACUUM i autovacuum čiste mrtve retke koji nastaju jer UPDATE i DELETE ne brišu prazne retke iz baze podataka nego ih samo označavaju kao prazne kako ne bi ometali druge transakcije i kako bi ubrzali rad baze. autovacuum je automatski pozadinski proces, a VACUUM ako želimo moramo ručno pozvati.
