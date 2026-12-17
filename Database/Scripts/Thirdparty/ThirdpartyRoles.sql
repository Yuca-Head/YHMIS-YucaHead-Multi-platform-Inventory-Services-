
--Ya que el código está estrechamente relacionado al tercero se llama así y no
--«thirdpartyRole_counters» o algo por el estilo
--Va en common porque solo genera código.
CREATE TABLE "Common"."thirdparty_counters" (
    day  DATE PRIMARY KEY,
    seq  INTEGER NOT NULL DEFAULT 0
);   

SELECT "seq" FROM "Common"."thirdparty_counters"

CREATE OR REPLACE FUNCTION fn_thirdparty_seq()
RETURNS INTEGER AS $$
DECLARE
    v_seq INTEGER;
BEGIN
    INSERT INTO "Common"."thirdparty_counters" (day, seq)
    VALUES (CURRENT_DATE, 1)
    ON CONFLICT (day)
    DO UPDATE SET seq = "Common"."thirdparty_counters"."seq" + 1
    RETURNING seq INTO v_seq;

    RETURN v_seq;
END;
$$ LANGUAGE plpgsql;   

CREATE OR REPLACE FUNCTION fn_generate_code()
RETURNS TRIGGER AS $$
DECLARE
    v_seq INTEGER;
BEGIN
    IF NEW."Code" IS NULL THEN
        v_seq := fn_thirdparty_seq();
        NEW."Code" := 'TP_'
            || LPAD(EXTRACT(DAY FROM CURRENT_DATE)::TEXT, 2, '0')
            || LPAD(EXTRACT(MONTH FROM CURRENT_DATE)::TEXT, 2, '0')
            || LPAD(EXTRACT(YEAR FROM CURRENT_DATE)::TEXT, 2, '0')
            || ':'
            || LPAD(v_seq::TEXT, 4, '0');
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER trg_code
BEFORE INSERT ON "Thirdparties"."ThirdPartyRoles"
FOR EACH ROW
WHEN (NEW."Code" IS NULL)
EXECUTE FUNCTION fn_generate_code();   