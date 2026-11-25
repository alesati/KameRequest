-- Para una base existente, seleccione primero la base correcta y respalde sus datos.
-- Permite registrar en bitacora el contenido completo de los campos de texto.
ALTER TABLE Bitacoras MODIFY COLUMN Descripcion LONGTEXT NOT NULL;
