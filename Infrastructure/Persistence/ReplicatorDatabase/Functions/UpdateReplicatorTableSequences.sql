CREATE OR REPLACE FUNCTION "Replicator"."UpdateReplicatorTableSequences"(
	schemaname text,
	tablename text,
	instnumber numeric DEFAULT NULL::numeric)
    RETURNS SETOF sys.log_record 
AS $BODY$
/*******************************************************************************
Все права защищены © АМС.
--------------------------------------------------------------------------------
История создания:
Когда          	Версия   	Кто		Что
2025.04.03   	1.0.0.01  	ГСА		Создание функции
--------------------------------------------------------------------------------
Предназначение:
    Обновление последовательности в соответствии с идентификаторами записей таблицы
--------------------------------------------------------------------------------
Аргументы:
	schemaName			– Схема таблицы
	tableName			– Имя таблицы
	instNumber			– Код установки для определения диапазона идентификаторов
--------------------------------------------------------------------------------
Переменные:
	seqName 			- Имя последовательности
	startId				- Начальный идентификатор
	log_rec				- Запись для вывода логов
	is_unique			- Флаг уникальности идентификатора
	rec					- Текущая запись цикла
	has_sequence 		- Флаг наличия последовательности таблицы
	min_val 			- Минимальное значение последовательности
	max_val 			- Максимальное значение последовательности
--------------------------------------------------------------------------------
Константы:
	Отсутствуют
--------------------------------------------------------------------------------
Возвращаемое значение:
	Описание: таблица результатов обновления последовательности
	NOT NULL: false
********************************************************************************/
	DECLARE seqName TEXT;
	DECLARE startId	BIGINT;
	DECLARE log_rec	sys.log_record;
	DECLARE is_unique	INT8;
	DECLARE rec RECORD;
	DECLARE has_sequence BOOL := FALSE;
	DECLARE min_val bigint;
	DECLARE max_val bigint;
	BEGIN
    	RAISE NOTICE 'Вызвана функция "Replicator"."UpdateReplicatorTableSequences"(schemaname := "%", tablename := "%", instNumber := "%")',
			schemaname, tablename, instNumber;
			
		instNumber := COALESCE(instNumber, COALESCE(current_setting('ams.instcode', true), '111')::int);
		-----------------------------------------
		IF NOT schemaName IN ('Replicator') THEN
			SELECT FALSE AS "success"
			, 'Schema ' || QUOTE_IDENT(schemaName) || 'does not belongs to Replicator' AS "message" INTO log_rec;
			RETURN NEXT log_rec;
		END IF;
		-----------------------------------------
		FOR rec IN
			SELECT substring(st.seq_name[CARDINALITY(st.seq_name)], '["]?([.A-z0-9_]+)["]?') AS seq_name
			, st.column_name FROM
			(SELECT string_to_array(substring(t.column_default, 'nextval[(]''([".A-z0-9_]+)''::regclass[)]'),'.') AS seq_name
			, t.column_name
			FROM INFORMATION_SCHEMA.COLUMNS t
			WHERE t.table_schema = schemaName
			AND t.table_name = tableName
			AND t.column_default LIKE 'nextval%') st
		LOOP
    	   	-----------------------------------------
			SELECT
				count(*) INTO is_unique
			FROM "information_schema"."sequences" s
			WHERE 
				s."sequence_name" = rec.seq_name
				AND s."sequence_schema" = schemaName;
			-----------------------------------------
			IF is_unique < 1 THEN
				SELECT FALSE AS "success"
				, 'Missing sequence_name ' || QUOTE_IDENT(schemaName) || '.' || QUOTE_IDENT(rec.seq_name) AS "message" INTO log_rec;
				RETURN NEXT log_rec;
			END IF;
			-----------------------------------------
			IF is_unique > 1 THEN
				SELECT FALSE AS "success"
				, 'sequence_name ' || QUOTE_IDENT(schemaName) || '.' || QUOTE_IDENT(rec.seq_name) || 'is not unique' AS "message" INTO log_rec;
				RETURN NEXT log_rec;
			END IF;
			-----------------------------------------
			has_sequence:=TRUE;
			min_val := (instNumber || '000000000000')::bigint;
			max_val := (instNumber || '999999999999')::bigint;
			startId := ams."GetMaxIdByInstNumber"(ARRAY_TO_STRING(ARRAY[QUOTE_IDENT(schemaName),QUOTE_IDENT(tableName)],'.'), instNumber, rec.column_name) + 1;
			startId := COALESCE(startId, min_val + 1);
			-----------------------------------------
			PERFORM public."update_sequence"(schemaName, rec.seq_name, min_val, max_val, startId);
			-----------------------------------------
			SELECT TRUE AS "success", 'Sequence ' || QUOTE_IDENT(schemaName) || '.' || QUOTE_IDENT(rec.seq_name) ||
				' was updated' AS "message" INTO log_rec;
			RETURN NEXT log_rec;
			-----------------------------------------
   		END LOOP;
		-----------------------------------------
   		IF NOT has_sequence THEN
		   	SELECT FALSE AS "success"
			, 'Table ' || QUOTE_IDENT(schemaName) || '.' || QUOTE_IDENT(tableName) || ' has not related sequences ' AS "message" INTO log_rec;
			RETURN NEXT log_rec;
		END IF;
		-----------------------------------------
		RETURN;
		-----------------------------------------
	END;
$BODY$
LANGUAGE plpgsql
VOLATILE;

COMMENT ON FUNCTION "Replicator"."UpdateAmsTableSequences"(text, text, numeric)
    IS 'Обновление последовательности в соответствии с идентификаторами записей таблицы';
