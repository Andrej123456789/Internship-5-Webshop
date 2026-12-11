/* 1. upit */
SELECT wr.reservation_amount, wr.reservation_total_price, wu.user_name, wu.user_surname
FROM webshop_reservation wr
INNER JOIN webshop_user wu ON wr.reservation_id=wu.user_id;

/* 2. upit */
SELECT wrp.reservation_product_amount, wp.product_name, wp.product_category
FROM webshop_reservation_product wrp
INNER JOIN webshop_product wp ON wrp.reservation_product_id=wp.product_id
ORDER BY wrp.reservation_product_amount DESC
LIMIT 5;

/* 3. trigger */
CREATE OR REPLACE FUNCTION update_available_amount()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE webshop_product
    SET product_available = product_available - NEW.reservation_product_amount
    WHERE product_id = NEW.product_id
      AND product_available >= NEW.reservation_product_amount;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Nema dovoljno proizvoda na zalihi!';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_update_available_amount
AFTER INSERT OR UPDATE OR DELETE
ON webshop_reservation_product
FOR EACH ROW
EXECUTE FUNCTION update_available_amount();

/* 4. funkcija */
CREATE OR REPLACE FUNCTION total_spending(p_user_id INTEGER)
RETURNS FLOAT AS $$
DECLARE
    total FLOAT;
BEGIN
    SELECT COALESCE(SUM(reservation_total_price), 0)
    INTO total
    FROM webshop_reservation
    WHERE user_id = p_user_id;

    RETURN total;
END;
$$ LANGUAGE plpgsql;

SELECT total_spending(1);

/* 1. optimizirani upit */
/* Staro: ~ 0.600 ms
 * Novo: ~ 0.100 ms
 *
 * Promjene: kreiran je indeks na datumu rezervacije jer za svaki redak narudžbe provjeravamo datum.
 * EXTRACT je zamijenjen provjerom raspona datuma kako bi se indeks mogao iskoristit.
*/
CREATE INDEX idx_date ON webshop_reservation (reservation_date);

EXPLAIN (ANALYZE, BUFFERS, VERBOSE, SETTINGS, FORMAT JSON)
SELECT *
FROM webshop_reservation
WHERE reservation_date >= '2025-01-01'
  AND reservation_date < '2026-01-01';

/* 2. optimizirani upit */
/* Staro: 200 ms
 * Novo: 2 ms
 *
 * Promjene: kreiran je indeks na ID-u proizvoda jer stavke narudžbe uspoređujemo po ID-u proizvoda.
 * COUNT je zamijenjen s LEFT JOIN kako bi se indeks mogao iskoristiti.
*/
CREATE INDEX idx_product ON webshop_reservation_product(product_id);

EXPLAIN (ANALYZE, BUFFERS, VERBOSE, SETTINGS, FORMAT JSON)
SELECT p.product_name,
       COUNT(rp.product_id) AS broj_prodaja
FROM webshop_product p
LEFT JOIN webshop_reservation_product rp
    ON rp.product_id = p.product_id
GROUP BY p.product_id, p.product_name
ORDER BY broj_prodaja DESC;
