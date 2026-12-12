# Plan de Implementación de la Fase 2

## Proyecto de Inteligencia de Negocio – Caso de Estudio Salud Pública

### Hospital SanaSalud

---

**Universidad Católica Andrés Bello**  
Facultad de Ingeniería y Ciencias Sociales  
Escuela de Ingeniería  
Cátedra: Inteligencia de Negocios  
Profesora: Tina Di Vasta

**Autores:**

- Jenry Youssef – C.I. 30885852
- Amanda Villalobos – C.I. 30032413
- Gerhard Castro – C.I. 30313726

**Fecha:** 27/11/2026  
**Versión:** 1.0  
**Documento:** Plan de trabajo para la Fase 2

---

## Control de versiones

| Versión | Fecha | Descripción | Autor |
|---|---|---|---|
| 1.0 | 27/11/2026 | Versión inicial del análisis y plan de implementación | Gerhard Castro |

---

## Contenido

1. Resumen ejecutivo
2. Contexto y alcance de la Fase 2
3. Inventario y análisis de los insumos
4. Lectura del modelo dimensional de la imagen
5. Arquitectura propuesta de la solución
6. Plan de implementación paso a paso
7. Cronograma y roles
8. Estructura del paquete de entrega
9. Checklist de aceptación
10. Riesgos y mitigaciones
11. Preparación de la defensa
12. Decisiones pendientes
13. Anexos

---

## 1. Resumen ejecutivo

La Fase 2 consiste en implementar una solución completa de Inteligencia de Negocio para el Hospital SanaSalud. El trabajo se compone de cinco actividades evaluadas:

1. Implementación del modelo relacional de la base de datos transaccional (OLTP), con datos de prueba.
2. Implementación del modelo dimensional en un esquema separado del OLTP.
3. Diseño e implementación de los procesos de Extracción, Transformación y Carga (ETL).
4. Validación de los datos cargados y de los indicadores.
5. Construcción de un cuadro de mando integral con los ocho indicadores definidos en la Fase 1.

La evaluación total es de **20 puntos**: 2 por el OLTP, 2 por el Data Warehouse, 7 por el ETL y 9 por el dashboard. La entrega y defensa está pautada para el **14/12/2026**. Para asegurar la entrega, el equipo debe tener todo listo el **13/12/2026**.

El modelo dimensional oficial para esta fase es el que aparece en la imagen `UCAB_Modelo Dimensional_Salud_Nov2026.png`. Ese modelo contiene cuatro tablas de hechos —Facturación, Intervenciones, Diagnósticos y Tratamientos— y dieciséis dimensiones. La Fase 1 se utiliza como contexto: de ella se toman las extensiones al OLTP, las reglas de calidad de datos y las fichas de los ocho indicadores, pero **no** se implementa el modelo de ocho hechos propuesto en el informe de la Fase 1.

El modelo de la imagen es conceptual y, al llevarlo a un DDL, requiere ajustes técnicos mínimos para que los ocho indicadores y las tres fuentes externas funcionen. Este documento identifica esos ajustes, los justifica y propone un plan de implementación paso a paso.

**Decisión clave:** se implementa el modelo de la imagen como base, con ajustes indispensables documentados. Cada ajuste debe estar asociado a una regla de negocio (RN) o a un indicador de la Fase 1.

**Primer bloqueador detectado:** Pentaho Data Integration 9.4 está instalado, pero el sistema no tiene Java. Sin Java, Spoon no arranca y el ETL —que vale 7 puntos— no se puede ejecutar. La primera tarea técnica es instalar OpenJDK 11 o 17 y probar Spoon.

---

## 2. Contexto y alcance de la Fase 2

### 2.1 Actividades y entregables

| Actividad | Entregable | Puntaje |
|---|---|---:|
| 1. Fuente de datos | Scripts DDL del modelo relacional y de generación de datos de prueba, con imágenes de la implementación | 2 |
| 2. Modelo dimensional | Scripts DDL del almacén de datos (staging, dimensiones y hechos), con imágenes | 2 |
| 3. ETL | Diseño e implementación de los procesos de extracción, transformación y carga, bitácoras y reporte de calidad | 7 |
| 4. Validación | Consultas de reconciliación y comprobación de los indicadores | — |
| 5. Dashboard | Cuadro de mando integral funcionando sobre el almacén, con los ocho indicadores de la Fase 1 | 9 |
| **Total** | | **20** |

### 2.2 Volúmenes mínimos de datos

| Elemento | Volumen mínimo orientativo | Objetivo del equipo |
|---|---:|---:|
| Pacientes | 30, incluyendo los de las historias y pólizas | 30 (26 de los CSV + 4 nuevos) |
| Médicos | 10 | 10, uno por especialidad |
| Áreas | Una por especialidad | 10 |
| Personal sanitario | 10 | 10 |
| Período de datos | Al menos 12 meses de servicios y facturación | Servicios y facturación en 2025; pagos hasta 2026 |
| Diagnósticos | Al menos 100 | 120 |
| Prescripciones | Al menos 100 | 120 |
| Intervenciones | Al menos 50 | 60 |
| Facturas | Al menos 200, con pagadas y pendientes | 250–300 |
| Ocupaciones de cama | Al menos 40 | 45 |
| Pólizas | — | 30 (26 de los CSV + 4) |
| Historias médicas | — | 26 del CSV |
| Registros epidemiológicos | — | 8 filas del TXT × 12 cortes mensuales (supuesto documentado) |
| Efectos secundarios | — | 40, para el indicador 3 |
| Proveedores/laboratorios | — | 8 |
| Medicamentos | — | 20 |

### 2.3 Condiciones generales

- Los datos de prueba deben ser consistentes con los archivos suministrados: las cédulas de pacientes de las historias médicas y de las pólizas deben existir en el OLTP.
- El Data Warehouse debe estar en un esquema separado del OLTP.
- El ETL debe extraer desde el OLTP y desde los tres archivos: `EPIDEMIOLOGIA.txt`, `HISTORIAS_MEDICAS.csv` y `POLIZAS_DE_SEGUROS.csv`.
- Se debe demostrar una carga inicial y una carga incremental.
- El dashboard debe incluir al menos cuatro tipos de visualización distintos, filtros o segmentaciones, opciones de búsqueda y una vista resumen.
- La entrega se realiza en un archivo comprimido con la estructura de carpetas solicitada.
- La defensa es presencial y el desempeño es individual.
- El uso de herramientas de Inteligencia Artificial está permitido como apoyo, siempre que se declare en el informe y que cada integrante pueda explicar y defender los artefactos.

---

## 3. Inventario y análisis de los insumos

### 3.1 Informe de la Fase 1

El informe de la Fase 1 contiene un diseño completo que sirve como contexto y como base para varias decisiones de la Fase 2:

- Un OLTP extendido con las modificaciones M-01 a M-11.
- Un modelo dimensional de ocho tablas de hechos con tablas puente.
- Ocho fichas de indicadores con su fórmula, hechos y dimensiones, consulta SQL, visualización e interpretación.
- Un inventario de problemas de calidad de datos de los tres archivos.

**Uso en la Fase 2:** se toman las extensiones del OLTP, las reglas de calidad y las fichas de los indicadores. No se implementa el modelo de ocho hechos del informe, porque el modelo oficial para esta fase es el de la imagen.

### 3.2 Script `ESQUEMARELACIONAL.sql` original

El script original contiene 23 tablas, pero no se puede ejecutar tal cual y no cubre todas las reglas de negocio:

- Usa `DESC` como nombre de columna, que es una palabra reservada en SQL.
- La tabla `TRABAJA` no tiene clave primaria.
- La tabla `PRACTICA` tiene un grano que duplica las medidas cuando una intervención tiene varios médicos o varios miembros del personal sanitario.
- No existen las entidades de ingreso, facturación, pólizas, aseguradoras, efectos secundarios, historias médicas ni epidemiología.
- Las claves primarias de `REALIZA`, `PRESCRIBE` y `OCUPA` impiden registrar eventos repetidos del mismo paciente.

**Uso en la Fase 2:** es el punto de partida, pero el DDL que se implementará es el OLTP extendido de la Fase 1, no este script sin correcciones.

### 3.3 Archivos de datos

| Archivo | Contenido | Problemas de calidad detectados |
|---|---|---|
| `EPIDEMIOLOGIA.txt` | 8 filas con estado, habitantes, enfermedad, casos y situación | No trae fecha; estados con mayúsculas y tildes inconsistentes; `FIEMBRE_AMARILLA`; `Chingunkunya`; `CANT_HAB` con puntos de miles; separadores CRLF |
| `HISTORIAS_MEDICAS.csv` | 26 registros clínicos | Separador `;`; `TENSION` como “120/70”; filas 16 a 27 con osteoporosis, diabetes, problemas respiratorios y fecha vacíos; fecha en formato DD/MM/AAAA |
| `POLIZAS_DE_SEGUROS.csv` | 26 pólizas válidas y 4 filas nulas | `AMBULANCIA = NI`; espacios finales; `COBERTURA` con puntos de miles; cédulas que pueden venir como decimal |

**Uso en la Fase 2:** son fuente obligatoria del ETL. Las 26 cédulas de historias y pólizas deben existir en `PAC`. Las cuatro filas nulas de pólizas se rechazan y se reportan.

### 3.4 Modelo dimensional de la imagen

El modelo oficial contiene:

**Tablas de hechos:**

| Hecho | Grano | Medidas principales |
|---|---|---|
| `FACT_FACTURACION` | Una línea de factura o servicio facturado | `COSTO_BOLIVARES`, `DIAS_CUBIERTOS_SEGURO`, `CANT_DIAS` |
| `FACT_INTERVENCION` | Una intervención realizada | `GASTOS_EQUIPOS`, `COSTO`, `HONORARIO_EQUIPO`, `DURACION` |
| `FACT_DIAGNOSTICO` | Un diagnóstico realizado | Solo conteo; el costo está en la dimensión |
| `FACT_TRATAMIENTO` | Una prescripción de tratamiento | `CANT_DIAS`; el costo está en la dimensión |

**Dimensiones:**

`DIM_POLIZA`, `DIM_AREA`, `DIM_PERSONAL_SANIT`, `DIM_RIESGO`, `DIM_INTERVENCION`, `DIM_PACIENTE`, `DIM_MEDICO`, `DIM_DIAGNOSTICO`, `DIM_TIEMPO`, `DIM_TRATAMIENTO`, `DIM_MEDICAMENTO`, `DIM_PROVEEDOR`, `DIM_REGISTRO_EPIDEMIOLOGICO`, `DIM_TIPO_SERVICIO`, `DIM_ESTADO_FACTURA` y `DIM_HISTORIA_MEDICA`.

**Lo que el modelo ya resuelve:**

- Cubre los cuatro procesos de negocio solicitados.
- Tiene claves sustitutas en las dimensiones.
- Usa role-playing de fechas en los hechos.
- Incluye dimensiones de apoyo para póliza, área, riesgo, tipo de servicio y estado de factura.
- Usa `NUMERO_INGRESO` como dimensión degenerada en diagnóstico y tratamiento.

### 3.5 Entorno técnico

| Componente | Estado | Implicación |
|---|---|---|
| PostgreSQL | 18.6 corriendo en `localhost:5432` | Se creará la base `sanasaud` con esquemas `oltp`, `stg`, `dwh` y `etl` |
| Pentaho Data Integration | 9.4.0.0-343 instalado | Se usará para el ETL; incluye drivers PostgreSQL 42.2.23 y 42.7.3 |
| Java | **No instalado** | **Bloqueador**: instalar OpenJDK 11 o 17 y probar Spoon antes de empezar el ETL |
| Docker | 29.10.0 disponible | Permite levantar Metabase o Superset |
| Python | 3.14.4 | Se usará para generar datos de prueba y para validaciones |
| KTR de ejemplo | `DIM_CUSTOMER.ktr`, `DIM_TIEMPO.ktr` y ETLs de Azure/SQL Server | Sirven como patrón de `InsertUpdate`, `StreamLookup`, `Sequence` y `TableInput`, pero son de otro caso |
| Herramienta de dashboard | No definida | Se recomienda Metabase por ser web, fácil de conectar a PostgreSQL y con filtros y búsqueda |

---

## 4. Lectura del modelo dimensional de la imagen

### 4.1 Hechos y granularidad

| Hecho | Grano | Claves principales | Observaciones |
|---|---|---|---|
| `FACT_FACTURACION` | Una línea de factura o servicio facturado | `SK_FACT_FACTURACION`; paciente, tipo de servicio, fecha de facturación, póliza, estado, área, fecha de inicio | Es el hecho central para los indicadores 4 y 5 |
| `FACT_INTERVENCION` | Una intervención realizada | Médico, paciente, intervención, personal primario y secundario, fecha de práctica, riesgo | No tiene PK explícita ni ingreso; se ajustará |
| `FACT_DIAGNOSTICO` | Un diagnóstico realizado | Médico, paciente, diagnóstico, fecha de elaboración, número de ingreso | No tiene PK explícita ni medida de costo; se ajustará |
| `FACT_TRATAMIENTO` | Una prescripción de tratamiento | Medicamento, tratamiento, fechas de inicio, fin y elaboración, médico, paciente, número de ingreso | No tiene PK explícita ni medida de costo; se ajustará |

### 4.2 Brechas y ajustes mínimos

El diagrama es conceptual y deja varias decisiones abiertas. Al bajarlo a DDL aparecen las siguientes brechas:

| Punto | Problema | Ajuste propuesto | Justificación |
|---|---|---|---|
| Hechos sin PK | `FACT_INTERVENCION`, `FACT_DIAGNOSTICO` y `FACT_TRATAMIENTO` no tienen clave primaria | Agregar `SK_FACT_*` como `BIGINT IDENTITY` | Evitar duplicados y permitir actualizaciones |
| `FACT_FACTURACION` incompleta | No tiene número de factura, fecha e importe de pago, pendiente, antigüedad ni ingreso | Agregar `NUMERO_FACTURA`, `NUMERO_INGRESO`, `SK_DIM_FECHA_PAGO`, `MONTO_PAGADO`, `MONTO_PENDIENTE`, `MONTO_EGRESO`, `DIAS_PAGO` y `DIAS_ANTIGUEDAD` | RN-13 e indicadores 4 y 5 |
| `FACT_INTERVENCION` incompleta | No tiene ingreso, póliza ni equipo completo; solo un médico y dos slots de personal | Agregar `NUMERO_INGRESO`; agregar `SK_DIM_POLIZA` o puente paciente-póliza; agregar puente de equipo | RN-09, RN-10, RN-14 e indicador 7 |
| Costos en dimensiones | `DIM_DIAGNOSTICO.COSTO` y `DIM_TRATAMIENTO.COSTO`; los hechos no tienen medida de costo | Copiar `COSTO_DIAGNOSTICO` y `COSTO_TRATAMIENTO` al hecho | Preservar el costo histórico aunque el catálogo cambie |
| Tratamiento con un solo medicamento | `FACT_TRATAMIENTO` tiene un `SK_DIM_MEDICAMENTO`; el origen `APLICA` es N:M | Agregar `BRIDGE_TRATAMIENTO_MEDICAMENTO` y dejar el medicamento principal en el hecho | RN-07 y no perder medicinas |
| `DIM_POLIZA` sin paciente | No hay vínculo póliza-paciente; el CSV sí lo trae | Agregar `CEDULA`/`ID_POLIZA` y `BRIDGE_PACIENTE_POLIZA` | RN-14 e indicador 7 |
| `DIM_HISTORIA_MEDICA` sin paciente ni fecha | No tiene cédula, fecha ni tensión separada | Agregar `CEDULA`, `SK_PACIENTE`, `SK_DIM_TIEMPO`, `TENSION_SISTOLICA`, `TENSION_DIASTOLICA` y `EDAD` | Indicador 8 |
| `DIM_REGISTRO_EPIDEMIOLOGICO` sin estado ni fecha | No tiene estado ni fecha; tiene medidas dentro de una dimensión | Convertirla en `FACT_EPIDEMIOLOGIA` + `DIM_ESTADO` + `DIM_SITUACION_EPI`; la enfermedad se conforma con `DIM_DIAGNOSTICO` | La propia nota del diagrama lo autoriza; indicador 6 |
| `DIM_PACIENTE` sin geografía | No tiene ciudad ni estado | Agregar `ID_CIUDAD`, `NOMBRE_CIUDAD`, `ID_ESTADO` y `NOMBRE_ESTADO` | Indicador 6 y geografía conformada |
| `DIM_MEDICO` sin especialidad | La especialidad está en `DIM_AREA` | Unir `DIM_MEDICO.ID_AREA` con `DIM_AREA`, o agregar `DESCRIPCION_ESPECIALIDAD` | Indicador 2 |
| `DIM_TIEMPO` muy corta | Solo tiene día, mes y año | Agregar trimestre, semestre, semana ISO, nombre de mes, nombre de día y fin de semana | Filtros y visualizaciones del dashboard |
| Tipos y nombres | `TIPO_SANGRE` como `DATE`, `SK_DIM_FECHA_PRACTICA` como `NUMBER`, `SK_DIM_MEDICINA` frente a `DIM_MEDICAMENTO`, `NUM_REGISTROE`, `CANTIDAD_HABI` | Corregir tipos y nombres en el DDL | Implementación limpia |
| Sin cama ni ocupación | No hay `DIM_CAMA` ni hecho de ocupación | Agregar `DIM_CAMA` y `FACT_OCUPACION_CAMA` como hecho de apoyo, o dejar las 40 ocupaciones solo en el OLTP | Las 40 ocupaciones no caben en la facturación sin mezclar granos |
| Sin efectos secundarios | No hay hecho de efectos | Agregar `FACT_EFECTO_SECUNDARIO` | RN-08 e indicador 3 |

**Criterio de decisión:** se implementa el modelo de la imagen como base, con los ajustes indispensables para que los ocho indicadores y las tres fuentes externas funcionen. Cada ajuste se documenta en el informe técnico con su regla de negocio o indicador asociado.

---

## 5. Arquitectura propuesta de la solución

### 5.1 Diagrama de arquitectura

```text
┌─────────────────────────────────────────────────────────────┐
│ OLTP – esquema oltp                                         │
│ Pacientes, médicos, áreas, ingresos, diagnósticos,          │
│ tratamientos, intervenciones, facturación, pólizas,         │
│ historias, epidemiología y ocupación de camas               │
└───────────────────────────┬─────────────────────────────────┘
                            │ Extracción (PDI)
                            ▼
┌─────────────────────────────────────────────────────────────┐
│ Staging – esquema stg                                       │
│ stg_oltp_*, stg_epidemiologia, stg_historias, stg_polizas,  │
│ stg_rechazos                                                │
└───────────────────────────┬─────────────────────────────────┘
                            │ Limpieza, estandarización,
                            │ claves sustitutas y puentes (PDI)
                            ▼
┌─────────────────────────────────────────────────────────────┐
│ Data Warehouse – esquema dwh                                │
│ Dimensiones + hechos + puentes + vistas de indicadores      │
└───────────────────────────┬─────────────────────────────────┘
                            │ Consultas SQL
                            ▼
┌─────────────────────────────────────────────────────────────┐
│ Dashboard – Metabase                                        │
│ 8 indicadores, filtros, búsqueda y vista resumen            │
└─────────────────────────────────────────────────────────────┘
```

### 5.2 Esquemas y convenciones

- **Base de datos:** `sanasaud`.
- **Esquemas:**
  - `oltp`: base transaccional.
  - `stg`: área de staging.
  - `dwh`: almacén de datos.
  - `etl`: control, bitácoras y reporte de calidad.
- **Convenciones de nombres:**
  - `sk_*`: clave sustituta entera.
  - `id_*`: clave natural.
  - `f_*`: fecha.
  - `monto_*`: importe en bolívares.
  - `cant_*`: cantidad.
  - `es_*`: booleano.
- **Miembros especiales en todas las dimensiones:**
  - `-1 = Desconocido`.
  - `0 = No aplica`.
- **Auditoría:**
  - `fecha_carga`, `id_batch`, `fuente` y `estado_registro` en staging.
  - `fecha_actualizacion` en las tablas OLTP que requieren carga incremental.

### 5.3 OLTP extendido

Se implementa el OLTP de la Fase 1 con las modificaciones M-01 a M-11. Las principales son:

- Renombrar `DESC` a `DESCRIPCION`.
- Crear `INGRESO` y usarlo como clave foránea en `OCUPA`, `REALIZA`, `PRESCRIBE` e `INTERVENCION_REALIZADA`.
- Agregar claves primarias propias a `REALIZA` (`ID_REALIZA`), `PRESCRIBE` (`ID_PRESCRIPCION`) y `OCUPA` (`NUMBER_INGRESO`, `ID_NUMBER_CAMA`, `F_INICIO`).
- Reemplazar `PRACTICA` por `INTERVENCION_REALIZADA`, `INTERV_MEDICO` e `INTERV_PERSONAL`.
- Agregar `F_INICIO` y `F_FIN` a `TRABAJA` y definir su clave primaria.
- Crear `FACTURA`, `DETALLE_FACTURA`, `ASEGURADORA` y `POLIZA`.
- Crear `REGISTRO_EFECTO_SECUNDARIO`.
- Crear `HISTORIA_MEDICA` y ampliar `PAC` con hipertenso, artritis, osteoporosis y diabetes.
- Crear `ENFERMEDAD` y `REGISTRO_EPIDEMIOLOGICO`.
- Agregar `F_INICIO`, `F_FIN`, `CANT_DIAS` y `DOSIS_DIARIAS` a `PRESCRIBE`.
- Agregar `F_FIN` a `OCUPA`.
- Agregar columnas de auditoría `fecha_actualizacion` para la carga incremental.

**Tablas nuevas principales:** `INGRESO`, `INTERVENCION_REALIZADA`, `INTERV_MEDICO`, `INTERV_PERSONAL`, `FACTURA`, `DETALLE_FACTURA`, `ASEGURADORA`, `POLIZA`, `REGISTRO_EFECTO_SECUNDARIO`, `HISTORIA_MEDICA`, `ENFERMEDAD` y `REGISTRO_EPIDEMIOLOGICO`.

### 5.4 Data Warehouse

**Hechos base:**

1. `fact_facturacion`: una fila por línea de factura o servicio.
2. `fact_intervencion`: una fila por intervención realizada.
3. `fact_diagnostico`: una fila por diagnóstico realizado.
4. `fact_tratamiento`: una fila por prescripción de tratamiento.

**Hechos de apoyo:**

5. `fact_efecto_secundario`: para el indicador 3 y RN-08.
6. `fact_epidemiologia`: para el indicador 6 y la fuente TXT.
7. `fact_historia_medica`: para el indicador 8. Alternativa: enriquecer `dim_historia_medica` con paciente y fecha.
8. `fact_ocupacion_cama`: opcional, para las 40 ocupaciones; incluye `dim_cama`.

**Dimensiones base y nuevas:**

- Base: `dim_poliza`, `dim_area`, `dim_personal_sanitario`, `dim_riesgo`, `dim_intervencion`, `dim_paciente`, `dim_medico`, `dim_diagnostico`, `dim_tiempo`, `dim_tratamiento`, `dim_medicamento`, `dim_proveedor`, `dim_tipo_servicio`, `dim_estado_factura` y `dim_historia_medica`.
- Nuevas: `dim_estado`, `dim_situacion_epi`, `dim_cama` (si se implementa ocupación) y `dim_perfil_clinico` (opcional para historia médica).
- `dim_registro_epidemiologico` se reemplaza por `fact_epidemiologia` más dimensiones, siguiendo la nota del diagrama.

**Puentes:**

- `bridge_paciente_poliza`: póliza principal y secundaria por paciente.
- `bridge_tratamiento_medicamento`: medicinas de un tratamiento.
- `bridge_intervencion_personal`: personal sanitario de una intervención.
- `bridge_intervencion_medico`: equipo médico de una intervención (opcional).
- `bridge_medico_especialidad`: especialidades adicionales del médico (opcional).

**Claves y restricciones:**

- Clave primaria en todas las dimensiones y hechos.
- Claves foráneas de hechos a dimensiones y de puentes a dimensiones.
- Restricciones unique en claves naturales: `cedula`, `id_*`, `numero_factura + nro_linea`, `id_realiza`, `id_prescripcion`, `id_interv_realizada` e `id_registro`.
- Restricciones check para dominios: `tipo_poliza`, `estado_cobro`, `tipo_servicio`, `situacion_epi` y `tipo_cliente`.
- Índices en todas las claves foráneas de hechos, en `numero_ingreso`, `numero_factura`, claves de fecha y claves naturales de dimensiones.
- Índice compuesto o parcial para aging: `(sk_dim_fecha_facturacion, sk_dim_estado_factura)` y facturas pendientes.

**Dimensión tiempo:**

- Rango de 2010-01-01 a 2027-12-31, para cubrir historias de 2014, servicios de 2025 y pagos de 2026.
- `sk_dim_tiempo = YYYYMMDD` como entero.
- Atributos: fecha, día, mes, nombre de mes, trimestre, semestre, año, semana ISO, nombre de día y fin de semana.
- Miembros `-1` y `0`.
- Población por SQL con `generate_series` o por PDI con el patrón de `DIM_TIEMPO.ktr`.

### 5.5 ETL

**Staging:**

- `stg_oltp_*`: una tabla por tabla OLTP relevante, con `id_batch`, `fecha_carga` y `fuente`.
- `stg_epidemiologia`, `stg_historias` y `stg_polizas`: datos crudos de los archivos, sin limpiar.
- `stg_rechazos`: registros rechazados con fuente, campo, valor, regla y motivo.

**Calidad y estandarización:**

- `TRIM`, `UPPER`, eliminación de tildes y caracteres especiales.
- Parseo de números con separador de miles: `324.400` a `324400` y `10.000` a `10000`.
- Parseo de fechas en formato DD/MM/AAAA.
- Booleanos `SI`, `NO` y `NI` a verdadero, falso o desconocido.
- `TENSION` “120/70” a sistólica y diastólica.
- Nulos: banderas clínicas a `NO` o `DESCONOCIDO`; fechas nulas al miembro `-1` o rechazo según la regla.
- Deduplicación por clave natural.
- Búsqueda de cédulas contra `PAC`; las cédulas de los CSV deben existir.
- Normalización de estados y enfermedades de epidemiología.
- Rechazo de las cuatro filas nulas de pólizas.
- Reporte de leídos, cargados, corregidos y rechazados por fuente y regla.

**Carga de dimensiones:**

- `DIM_TIEMPO`: carga inicial completa.
- `DIM_PACIENTE`: desde `PAC` e historias; SCD2 en ciudad o estado si se simula un cambio; Type 1 en banderas crónicas.
- `DIM_MEDICO`: desde `MEDICO`, `TRABAJA`, `AREA`, `ESPECIALIDAD`, `SX` y `ESTADO_CIVIL`; SCD2 en área o especialidad.
- `DIM_PERSONAL_SANITARIO`, `DIM_AREA`, `DIM_DIAGNOSTICO`, `DIM_TRATAMIENTO`, `DIM_MEDICAMENTO`, `DIM_PROVEEDOR`, `DIM_INTERVENCION`, `DIM_RIESGO`, `DIM_POLIZA`, `DIM_TIPO_SERVICIO`, `DIM_ESTADO_FACTURA`, `DIM_HISTORIA_MEDICA`, `DIM_ESTADO` y `DIM_SITUACION_EPI`.
- Uso de `Dimension Lookup/Update` para SCD2 y `Combination Lookup/Update` o `Insert/Update` para Type 1.
- Secuencias o identity para `sk_*`; búsqueda de claves sustitutas por clave natural.

**Carga de hechos:**

- `FACT_DIAGNOSTICO`: desde `REALIZA`; búsqueda de paciente, médico, diagnóstico, tiempo y área; medida `costo_diagnostico`; dimensiones degeneradas `id_realiza` y `numero_ingreso`.
- `FACT_TRATAMIENTO`: desde `PRESCRIBE` y `APLICA`; búsqueda de paciente, médico, tratamiento, medicamento y tres fechas; medidas `costo_tratamiento`, `cant_dias`, `dosis_diarias` y `dosis_totales`; dimensiones degeneradas `id_prescripcion` y `numero_ingreso`; puente de medicamentos.
- `FACT_INTERVENCION`: desde `INTERVENCION_REALIZADA` y el equipo; búsqueda de paciente, médico, intervención, riesgo, tiempo, póliza y área; medidas `gastos_equipos`, `costo`, `honorario_equipo`, `duracion` y `margen_bruto`; dimensiones degeneradas `id_interv_realizada` y `numero_ingreso`; puentes de equipo.
- `FACT_FACTURACION`: desde `FACTURA`, `DETALLE_FACTURA` y póliza; búsqueda de paciente, tipo de servicio, fechas de emisión, pago e inicio, póliza, estado, área e historia médica; medidas `costo_bolivares`, `monto_pagado`, `monto_pendiente`, `monto_egreso`, `dias_pago`, `dias_antiguedad`, `dias_cubiertos_seguro` y `cant_dias`; dimensiones degeneradas `numero_factura`, `nro_linea`, `numero_ingreso` e `id_servicio_origen`.
- `FACT_EFECTO_SECUNDARIO`: desde `REGISTRO_EFECTO_SECUNDARIO`.
- `FACT_EPIDEMIOLOGIA`: desde `REGISTRO_EPIDEMIOLOGICO`; medidas habitantes, casos y tasa; dimensiones tiempo, estado, diagnóstico o enfermedad y situación.
- `FACT_HISTORIA_MEDICA`: desde `HISTORIA_MEDICA`; medidas edad, pesos, diferencia y tensión; dimensiones paciente, tiempo y perfil clínico.
- `FACT_OCUPACION_CAMA` (opcional): desde `OCUPA`; medidas días, días cubiertos, costo diario y costo de ocupación; dimensiones paciente, cama, área y fechas.

**Carga inicial e incremental:**

- `JOB_CARGA_INICIAL.kjb`: trunca staging y DW, carga dimensiones, hechos y puentes; `id_batch = 1`.
- `JOB_CARGA_INCREMENTAL.kjb`: lee cambios desde `fecha_actualizacion` o watermark; carga nuevas dimensiones y hechos; actualiza `FACT_FACTURACION` por `numero_factura + nro_linea` para el ciclo pendiente a pagada; `id_batch = 2`.
- Demostración: insertar un diagnóstico, un tratamiento, una intervención, una factura, un pago, una historia y un corte epidemiológico nuevos; cambiar el área de un médico para mostrar SCD2; ejecutar el job incremental y mostrar los conteos antes y después.

**Bitácoras y reporte de calidad:**

- Tabla `etl_reporte_calidad` con `id_batch`, fuente, leídos, cargados, corregidos, rechazados, fecha de inicio, fecha de fin y estado.
- Tabla `etl_rechazos` con el detalle.
- Vista `vw_reporte_calidad` para el dashboard y el documento.
- Logs de PDI en `/03_etl/logs/`.

### 5.6 Dashboard

Se propone Metabase por las siguientes razones:

- Es una herramienta web, fácil de levantar con Docker.
- Se conecta directamente a PostgreSQL.
- Permite filtros, segmentaciones, búsqueda y varios tipos de visualización.
- No requiere instalación de Pentaho Server, que es un componente separado y más pesado.

**Páginas propuestas:**

1. **Resumen ejecutivo:** tarjetas KPI con facturado, cobrado, pendiente, porcentaje de cobranza, intervenciones, diagnósticos, tratamientos y alertas epidemiológicas; línea mensual y barras por especialidad.
2. **Facturación y cobranza:** indicadores 4 y 5; filtros por período, aseguradora, estado y tipo de servicio; tabla de facturas pendientes.
3. **Procesos clínicos:** indicadores 1, 2 y 3; filtros por especialidad, riesgo, laboratorio y período.
4. **Pólizas y epidemiología:** indicadores 6 y 7; mapa, dona y dispersión; filtros por estado, enfermedad y aseguradora.
5. **Pacientes e historias:** indicador 8; barras y caja; búsqueda por cédula y filtros por grupo clínico.

**Tipos de visualización:** tarjetas KPI, barras, líneas, torta o dona, mapa, tabla dinámica, dispersión y treemap. Se superan los cuatro tipos exigidos.

**Búsqueda:** filtro de texto por cédula y por número de factura; filtros de período, especialidad, aseguradora, estado y tipo de servicio.

**Capturas:** cada página y cada filtro se guardan en `/05_dashboard/capturas/`.

---

## 6. Plan de implementación paso a paso

### Fase 0 – Preparación del entorno

**Fechas:** 27 y 28 de noviembre de 2026.

**Objetivo:** dejar listo el entorno técnico y las decisiones de diseño antes de escribir el DDL.

**Tareas:**

1. Confirmar las decisiones pendientes de la sección 12: modelo, dashboard, ETL y base de datos.
2. Instalar Java para PDI:
   - OpenJDK 11 o 17.
   - Configurar `PENTAHO_JAVA_HOME`.
   - Probar Spoon con `./spoon.sh`.
3. Crear la base de datos `sanasaud` y los esquemas `oltp`, `stg`, `dwh` y `etl`.
4. Crear el usuario `bi_user` con permisos sobre los esquemas.
5. Crear la estructura de carpetas del proyecto.
6. Probar las conexiones de PDI a PostgreSQL.
7. Hacer una copia de respaldo de los archivos originales.
8. Definir las convenciones de nombres y los miembros desconocidos.

**Entregable:** entorno funcionando, base creada, Spoon abierto y conexiones probadas.

**Criterio de aceptación:** Spoon arranca; las tres conexiones de PDI responden; los esquemas existen; la estructura de carpetas está creada.

---

### Fase 1 – Implementación del OLTP

**Fechas:** 29 de noviembre al 1 de diciembre de 2026.

**Objetivo:** implementar el modelo relacional transaccional con las correcciones y extensiones de la Fase 1, y generar datos de prueba consistentes.

**Tareas:**

1. Escribir `01_ddl_oltp.sql` con:
   - Las 23 tablas originales corregidas.
   - Las extensiones M-01 a M-11.
   - Claves primarias, foráneas, unique y check.
   - Columnas de auditoría `fecha_actualizacion`.
2. Escribir `02_catalogos.sql` con estados, ciudades, especialidades, sexos, estados civiles, tipos de proveedor, diagnósticos, tratamientos, medicinas, intervenciones y aseguradoras.
3. Escribir el generador de datos `03_datos_prueba.py` o `03_datos_prueba.sql` con semilla fija:
   - 30 pacientes: 26 cédulas de los CSV más 4 nuevas.
   - 10 médicos, 10 áreas y 10 miembros del personal sanitario.
   - 120 diagnósticos, 120 prescripciones, 60 intervenciones, 250 a 300 facturas y 45 ocupaciones.
   - Servicios y facturación distribuidos en 2025.
   - Pagos hasta 2026, con facturas pagadas y pendientes en los cuatro tramos de antigüedad.
   - Historias médicas con las fechas de 2014.
4. Cargar los CSV y el TXT en las tablas OLTP correspondientes: `POLIZA`, `HISTORIA_MEDICA` y `REGISTRO_EPIDEMIOLOGICO`.
5. Ejecutar los checks de consistencia:
   - Las cédulas de los CSV existen en `PAC`.
   - Todo servicio tiene ingreso, paciente y factura.
   - Toda factura tiene cliente y estado.
   - Toda intervención tiene equipo.
   - Todo tratamiento tiene medicina.
   - Toda ocupación tiene cama y paciente.
6. Tomar capturas de:
   - `\dt oltp.*`.
   - Conteos por tabla.
   - Muestras de datos.
   - Diagrama entidad-relación.

**Entregable:** `/01_oltp` con DDL, catálogos, datos, checks y capturas.

**Criterio de aceptación:** el DDL se ejecuta desde cero sin errores; los volúmenes mínimos se cumplen; las cédulas de los CSV existen en `PAC`; las capturas están guardadas.

---

### Fase 2 – Implementación del Data Warehouse

**Fechas:** 2 al 4 de diciembre de 2026.

**Objetivo:** implementar el modelo dimensional en el esquema `dwh`, separado del OLTP, con claves sustitutas, foráneas, índices y dimensión fecha.

**Tareas:**

1. Crear el esquema `dwh`.
2. Escribir `01_ddl_dwh.sql` con:
   - Las 16 dimensiones base más `dim_estado`, `dim_situacion_epi` y `dim_cama`.
   - Los 4 hechos base más los hechos de apoyo.
   - Los puentes.
   - Claves primarias, foráneas, unique y check.
   - Miembros `-1` y `0`.
3. Escribir `02_dim_tiempo.sql` y poblar la dimensión entre 2010 y 2027.
4. Escribir `03_vistas_indicadores.sql` con las ocho vistas de indicadores.
5. Escribir `04_indices.sql` con los índices razonables.
6. Verificar:
   - Todas las claves foráneas resuelven.
   - Todas las dimensiones tienen miembros desconocidos.
   - La dimensión tiempo está completa.
   - Los índices existen.
7. Tomar capturas de:
   - `\dt dwh.*`.
   - Conteos de dimensiones y hechos.
   - Muestras de datos.
   - Dimensión tiempo.
   - Índices.
   - Diagrama del modelo.

**Entregable:** `/02_dwh` con DDL, dimensión tiempo, vistas, índices y capturas.

**Criterio de aceptación:** el DDL se ejecuta desde cero; las claves foráneas están activas; la dimensión tiempo tiene todos los días del rango; las vistas devuelven datos.

---

### Fase 3 – Implementación del ETL

**Fechas:** 5 al 8 de diciembre de 2026.

**Objetivo:** implementar los procesos de extracción, transformación y carga desde el OLTP y los tres archivos hacia el Data Warehouse, con calidad demostrada.

**Tareas:**

1. Crear las conexiones de PDI:
   - `OLTP_SanaSalud` hacia `sanasaud`, esquema `oltp`.
   - `STG_SanaSalud` hacia `sanasaud`, esquema `stg`.
   - `DWH_SanaSalud` hacia `sanasaud`, esquema `dwh`.
2. Crear `TR_01_staging_oltp.ktr` para extraer las tablas OLTP a staging.
3. Crear `TR_02_staging_archivos.ktr` para leer el TXT y los CSV, aplicar las reglas de calidad, cargar staging y registrar rechazos.
4. Crear `TR_03_dimensiones.ktr` o separar por dominio para cargar las dimensiones con `Dimension Lookup/Update` y `Combination Lookup/Update`.
5. Crear `TR_04_hechos.ktr` para cargar los hechos base y de apoyo con búsqueda de claves.
6. Crear `TR_05_puentes.ktr` para cargar los puentes.
7. Crear `TR_06_calidad.ktr` para generar el reporte de leídos, cargados, corregidos y rechazados.
8. Crear `JOB_CARGA_INICIAL.kjb` y `JOB_CARGA_INCREMENTAL.kjb`.
9. Ejecutar la carga inicial y documentar los conteos.
10. Ejecutar la demostración incremental:
    - Nuevo diagnóstico, tratamiento, intervención y factura.
    - Pago de una factura pendiente.
    - Nueva historia y nuevo corte epidemiológico.
    - Cambio de área de un médico para mostrar SCD2.
11. Guardar los logs, las capturas de los canvases y el reporte de calidad.

**Entregable:** `/03_etl` con jobs, transformations, logs y reporte de calidad.

**Criterio de aceptación:** el ETL carga todas las dimensiones y hechos; los conteos cuadran con el OLTP; el reporte de calidad muestra leídos, cargados y rechazados; la carga incremental inserta y actualiza correctamente.

---

### Fase 4 – Validación

**Fechas:** 9 y 10 de diciembre de 2026.

**Objetivo:** demostrar que los datos cargados son correctos y que los indicadores cuadran.

**Tareas:**

1. `01_conteos.sql`: comparar OLTP y archivos contra el DW por proceso: pacientes, médicos, diagnósticos, tratamientos, intervenciones, facturas, pólizas, historias, epidemiología y ocupaciones.
2. `02_totales.sql`: comparar sumas de costos, facturación, cobros y pendientes por proceso.
3. `03_integridad.sql`: buscar hechos con claves `-1` o `0` inesperadas, claves foráneas huérfanas, duplicados de claves naturales y puentes con factores incorrectos.
4. `04_indicadores.sql`: ejecutar las ocho vistas y comparar con consultas de control sobre OLTP y staging.
5. Guardar los resultados en CSV o PDF y tomar capturas.

**Entregable:** `/04_validacion` con consultas y resultados.

**Criterio de aceptación:** los conteos y totales cuadran; las diferencias están explicadas; los ocho indicadores se pueden reproducir.

---

### Fase 5 – Dashboard

**Fechas:** 11 y 12 de diciembre de 2026.

**Objetivo:** construir el cuadro de mando integral con los ocho indicadores, filtros, búsqueda y vista resumen.

**Tareas:**

1. Levantar Metabase con Docker y conectarlo a `sanasaud`.
2. Crear las ocho preguntas o vistas de indicadores.
3. Crear las cinco páginas del dashboard.
4. Agregar los filtros de período, especialidad, aseguradora, estado y tipo de servicio.
5. Agregar la búsqueda por cédula y por número de factura.
6. Verificar que los números del dashboard coinciden con la validación.
7. Capturar cada página y cada filtro.
8. Guardar el SQL de las preguntas y un README con las instrucciones de conexión.

**Entregable:** `/05_dashboard` con capturas, SQL y README.

**Criterio de aceptación:** los ocho indicadores son visibles; hay al menos cuatro tipos de visualización; los filtros y la búsqueda funcionan; la vista resumen está completa; las capturas están guardadas.

---

### Fase 6 – Documentación y entrega

**Fecha:** 13 de diciembre de 2026.

**Objetivo:** cerrar el informe, el README, el paquete comprimido y el ensayo de defensa.

**Tareas:**

1. Redactar el informe técnico en PDF con:
   - Portada, alcance y arquitectura.
   - OLTP implementado y cambios.
   - DWH implementado y ajustes al modelo de la imagen.
   - ETL, calidad, carga inicial e incremental.
   - Validación y resultados.
   - Dashboard y fichas de indicadores actualizadas.
   - Conclusiones y declaración de uso de IA.
2. Escribir el README raíz con los pasos de ejecución.
3. Organizar la estructura de carpetas y generar el archivo comprimido.
4. Ensayar la defensa: cada integrante explica su parte; demostración del dashboard y del ETL; preguntas probables.

**Entregable:** `/06_docs`, README raíz y archivo `.zip` o `.rar`.

**Criterio de aceptación:** el zip abre correctamente; todos los entregables están incluidos; el equipo puede ejecutar la demo sin depender de la memoria.

---

## 7. Cronograma y roles

| Fecha | Hito | Responsable sugerido |
|---|---|---|
| 27–28/11 | Decisiones, Java/PDI, base `sanasaud`, estructura de carpetas | Gerhard |
| 29/11–01/12 | OLTP DDL, generador de datos, carga y checks | Jenry |
| 02–04/12 | DWH DDL, dimensión tiempo, vistas y capturas | Gerhard |
| 05–08/12 | ETL de staging, calidad, dimensiones, hechos y puentes | Gerhard y Jenry |
| 09–10/12 | Carga inicial, carga incremental y validación | Gerhard |
| 11–12/12 | Dashboard en Metabase y capturas | Amanda |
| 13/12 | Informe, README, zip y ensayo | Todos |
| 14/12 | Defensa | Todos |

**Ruta crítica:** datos OLTP, DDL del DWH, ETL de hechos y dashboard. Si el tiempo aprieta, priorizar el ETL y el dashboard, que suman 16 de los 20 puntos, sin descuidar el OLTP y el DWH, que son prerequisito.

**Reparto sugerido:**

- **Gerhard:** DWH, ETL, validación y coordinación.
- **Jenry:** OLTP, generador de datos y administración de PostgreSQL.
- **Amanda:** dashboard, fichas de indicadores y documentación.
- **Todos:** revisión, pruebas y defensa.

---

## 8. Estructura del paquete de entrega

```text
/01_oltp
  01_ddl_oltp.sql
  02_catalogos.sql
  03_datos_prueba.py
  04_carga_csv.sql
  05_checks.sql
  /capturas

/02_dwh
  01_ddl_dwh.sql
  02_dim_tiempo.sql
  03_vistas_indicadores.sql
  04_indices.sql
  /capturas

/03_etl
  /jobs
  /transformations
  /logs
  reporte_calidad.csv
  README_ETL.md

/04_validacion
  01_conteos.sql
  02_totales.sql
  03_integridad.sql
  04_indicadores.sql
  /resultados
  /capturas

/05_dashboard
  /capturas
  preguntas_metabase.sql
  README_DASHBOARD.md

/06_docs
  Informe_Tecnico_Fase2.pdf
  Fichas_Indicadores.pdf
  Modelo_Dimensional.png
  Arquitectura.png
  Declaracion_IA.pdf

README.md
```

No se debe incluir la instalación completa de PDI en el zip, porque pesa demasiado. Solo se incluyen los archivos `.ktr` y `.kjb` y la versión utilizada.

---

## 9. Checklist de aceptación

### OLTP – 2 puntos

- [ ] DDL ejecutable en PostgreSQL.
- [ ] Correcciones M-01 a M-11 aplicadas.
- [ ] 30 pacientes, 10 médicos, 10 áreas y 10 miembros del personal sanitario.
- [ ] 12 meses de servicios y facturación.
- [ ] 100 o más diagnósticos, 100 o más prescripciones, 50 o más intervenciones, 200 o más facturas y 40 o más ocupaciones.
- [ ] Cédulas de los CSV consistentes con `PAC`.
- [ ] Capturas de tablas y conteos.

### DWH – 2 puntos

- [ ] Esquema `dwh` separado de `oltp`.
- [ ] Cuatro hechos base, dimensiones y puentes.
- [ ] Claves sustitutas, foráneas, unique, check e índices.
- [ ] Dimensión tiempo poblada de 2010 a 2027.
- [ ] Miembros `-1` y `0`.
- [ ] Capturas de tablas y modelo.

### ETL – 7 puntos

- [ ] Staging desde OLTP y los tres archivos.
- [ ] Limpieza y estandarización documentadas.
- [ ] Reporte de leídos, cargados, corregidos y rechazados.
- [ ] Claves sustitutas y puentes.
- [ ] Hechos cargados con búsqueda de claves.
- [ ] Carga inicial y carga incremental demostradas.
- [ ] Logs y capturas de PDI.

### Validación

- [ ] Conteos de OLTP y archivos contra DW por proceso.
- [ ] Totales de costos, facturación, cobros y pendientes.
- [ ] Integridad referencial y duplicados.
- [ ] Resultados de los ocho indicadores.

### Dashboard – 9 puntos

- [ ] Ocho indicadores visibles.
- [ ] Cuatro o más tipos de visualización.
- [ ] Filtros por período, especialidad, aseguradora y estado.
- [ ] Búsqueda por cédula y por factura.
- [ ] Vista resumen.
- [ ] Diseño claro y consistente.
- [ ] Capturas de cada vista.

### Documentación

- [ ] Informe técnico en PDF.
- [ ] Fichas de indicadores actualizadas.
- [ ] README raíz.
- [ ] Declaración de uso de IA.
- [ ] Zip con la estructura solicitada.

---

## 10. Riesgos y mitigaciones

| Riesgo | Impacto | Mitigación |
|---|---|---|
| Java o PDI no arrancan | Alto: ETL de 7 puntos | Instalar OpenJDK 11 o 17 y probar Spoon el primer día; si falla, usar un ETL alternativo en Python o PL/pgSQL, que está permitido |
| Modelo de la imagen incompleto | Alto: indicadores 3 a 8 | Aplicar los ajustes mínimos de la sección 4.2 y documentarlos; validar con la profesora si es posible |
| Tiempo insuficiente | Alto | Paralelizar; priorizar ETL y dashboard; no sobre-ingeniería; usar plantillas |
| Datos inconsistentes | Medio | Generador con semilla; checks; cargar los CSV en el OLTP; reconciliación |
| Metabase o Docker fallan | Medio | Probar el día 1; usar `--network host`; alternativa Superset o Excel |
| PostgreSQL 18 con PDI 9.4 | Bajo | Usar el driver 42.7.3; probar la conexión temprano |
| Defensa | Medio | Ensayo; cada integrante explica su parte; respaldo de capturas y PDF |

---

## 11. Preparación de la defensa

La defensa es presencial y el desempeño es individual. Cada integrante debe poder explicar los artefactos que construyó y responder preguntas sobre el diseño.

**Preguntas probables:**

1. ¿Por qué se eligió una constelación de hechos y no una estrella o un copo de nieve?
2. ¿Por qué se implementa el modelo de la imagen y no el de la Fase 1?
3. ¿Cómo se generan las claves sustitutas y para qué sirven los miembros `-1` y `0`?
4. ¿Cómo funciona el SCD2 en `DIM_MEDICO` y `DIM_POLIZA`?
5. ¿Cómo se detecta un cambio en la carga incremental?
6. ¿Cómo se tratan los registros rechazados de los archivos?
7. ¿Cómo se calcula cada uno de los ocho indicadores?
8. ¿Cómo se comprueba que el DW es correcto?
9. ¿Cómo se conecta el dashboard al DW y cómo funcionan los filtros?
10. ¿Qué limitaciones tiene el modelo y cómo se documentaron?

**Material de respaldo:**

- Capturas de todas las pantallas.
- PDF del informe y de las fichas.
- Base de datos local con datos cargados.
- Metabase corriendo o capturas de respaldo.
- Consultas de validación guardadas.

---

## 12. Decisiones pendientes

Antes de comenzar la implementación se deben confirmar las siguientes decisiones:

1. **Modelo:** ¿se implementa la imagen como base con los ajustes mínimos propuestos, o se implementa de forma estricta y se ajustan los indicadores a lo que permita?
2. **Dashboard:** ¿Metabase, Superset, Power BI o Excel?
3. **ETL:** ¿PDI o un ETL alternativo en Python o PL/pgSQL? PDI requiere instalar Java.
4. **Base de datos:** ¿se crea `sanasaud` con los esquemas `oltp`, `stg`, `dwh` y `etl`, y el usuario `bi_user`, o existen credenciales y nombres definidos?
5. **Indicadores:** ¿se mantienen los ocho de la Fase 1 adaptados al modelo de la imagen, o se reemplaza alguno?

---

## 13. Anexos

### Anexo A. Reglas de calidad del ETL

| Fuente | Campo | Problema | Regla de tratamiento | Resultado esperado |
|---|---|---|---|---|
| `EPIDEMIOLOGIA.txt` | `ESTADO` | Mayúsculas y tildes inconsistentes | `UPPER`, `TRIM`, búsqueda en `ESTADO` | Estado normalizado o rechazo |
| `EPIDEMIOLOGIA.txt` | `ENFERMEDAD` | `FIEMBRE_AMARILLA`, `Chingunkunya` | Diccionario de sinónimos | `FIEBRE_AMARILLA`, `CHIKUNGUÑA` |
| `EPIDEMIOLOGIA.txt` | `CANT_HAB` | Puntos de miles | Eliminar puntos y convertir a entero | `324400` |
| `EPIDEMIOLOGIA.txt` | Fecha | No existe | Asignar fecha de corte | `2025-12-31` o corte mensual |
| `HISTORIAS_MEDICAS.csv` | `CEDULA` | Nula o con formato decimal | Convertir a entero y buscar en `PAC` | Cargado o rechazado |
| `HISTORIAS_MEDICAS.csv` | `TENSION` | “120/70” | Separar por `/` | Sistólica y diastólica |
| `HISTORIAS_MEDICAS.csv` | Campos nulos | Filas 16 a 27 | Banderas a `NO` o `DESCONOCIDO`; fecha al miembro `-1` | Cargado con advertencia |
| `POLIZAS_DE_SEGUROS.csv` | Filas nulas | Filas 27 a 30 | Rechazar | Registro en `stg_rechazos` |
| `POLIZAS_DE_SEGUROS.csv` | `AMBULANCIA` | `NI` | Mapear a `NO` o `NO ESPECIFICADO` | Valor normalizado |
| `POLIZAS_DE_SEGUROS.csv` | `COBERTURA` | `10.000` | Eliminar puntos y convertir a numérico | `10000` |
| `POLIZAS_DE_SEGUROS.csv` | `CEDULA` | Decimal | Convertir a entero | Cargado |
| OLTP | Textos | Minúsculas o espacios | `UPPER`, `TRIM` | Valor normalizado |

### Anexo B. Mapeo de los ocho indicadores

| N.º | Indicador | Hechos y dimensiones | Visualización | Ajuste necesario |
|---|---|---|---|---|
| 1 | Margen bruto y rentabilidad por minuto de quirófano | `fact_intervencion`, `dim_intervencion`, `dim_riesgo`, `dim_tiempo` | Barras horizontales y línea de margen por minuto | Ninguno |
| 2 | Prevalencia relativa de diagnósticos por especialidad y rango etario | `fact_diagnostico`, `dim_diagnostico`, `dim_medico`, `dim_area`, `dim_paciente`, `dim_tiempo` | Treemap, barras y tabla | Edad calculada desde la fecha de nacimiento; costo en el hecho |
| 3 | Incidencia de efectos secundarios por laboratorio | `fact_efecto_secundario`, `dim_medicamento`, `dim_proveedor`, `fact_tratamiento`, puente | Pareto | Hecho de efectos |
| 4 | Relación ingresos-egresos mensual por tipo de pagador | `fact_facturacion`, `dim_tiempo`, `dim_poliza`, `dim_tipo_servicio` | Barras y línea | Medidas de pago y egreso |
| 5 | Antigüedad de cartera pendiente por aseguradora | `fact_facturacion`, `dim_poliza`, `dim_estado_factura`, `dim_tiempo` | Barras apiladas | Fecha de pago, pendiente y días de antigüedad |
| 6 | Incidencia epidemiológica nacional frente a atención hospitalaria por estado | `fact_epidemiologia`, `dim_estado`, `dim_diagnostico`, `dim_situacion_epi`, `fact_diagnostico`, `dim_paciente`, `dim_tiempo` | Mapa y dispersión | Hecho de epidemiología y estado en paciente |
| 7 | Cobertura efectiva de pólizas en intervenciones | `fact_intervencion`, `bridge_paciente_poliza`, `dim_poliza`, `dim_paciente`, `dim_tiempo` | Dona y barras | Puente paciente-póliza o clave de póliza en intervención |
| 8 | Riesgo cardiometabólico: peso y tensión por grupo clínico | `fact_historia_medica` o `dim_historia_medica`, `dim_paciente`, `dim_tiempo` | Barras agrupadas y caja | Cédula, fecha y tensión separada |

### Anexo C. Consultas de validación sugeridas

**Conteos por proceso:**

```sql
SELECT 'PAC' AS entidad, COUNT(*) AS oltp
FROM oltp.pac
UNION ALL
SELECT 'DIM_PACIENTE', COUNT(*)
FROM dwh.dim_paciente
WHERE sk_dim_paciente > 0;
```

**Totales de facturación:**

```sql
SELECT SUM(monto_total) AS facturado_oltp
FROM oltp.factura;

SELECT SUM(costo_bolivares) AS facturado_dw
FROM dwh.fact_facturacion;
```

**Integridad referencial:**

```sql
SELECT COUNT(*) AS diagnosticos_sin_paciente
FROM dwh.fact_diagnostico f
LEFT JOIN dwh.dim_paciente p
  ON p.sk_dim_paciente = f.sk_dim_paciente
WHERE p.sk_dim_paciente IS NULL;
```

**Control de un indicador:**

```sql
SELECT SUM(costo - gastos_equipos - honorario_equipo) AS margen_bruto,
       SUM(duracion) AS duracion_total,
       ROUND(SUM(costo - gastos_equipos - honorario_equipo)
             / NULLIF(SUM(duracion), 0), 2) AS margen_por_minuto
FROM dwh.fact_intervencion;
```

### Anexo D. Glosario

| Término | Definición |
|---|---|
| OLTP | Sistema transaccional de origen, optimizado para operaciones diarias |
| DWH | Data Warehouse o almacén de datos, optimizado para análisis |
| ETL | Extracción, Transformación y Carga |
| Staging | Área intermedia donde se depositan los datos crudos antes de limpiarlos |
| Clave natural | Identificador del negocio, por ejemplo la cédula |
| Clave sustituta | Identificador entero generado en el DW, por ejemplo `sk_dim_paciente` |
| Grano | Nivel de detalle de una tabla de hechos |
| Dimensión degenerada | Identificador del negocio que se guarda en el hecho, por ejemplo `numero_factura` |
| SCD | Slowly Changing Dimension o dimensión de cambio lento |
| SCD2 | Conserva versiones históricas con fecha de inicio, fecha de fin y vigencia |
| Tabla puente | Tabla que resuelve una relación muchos a muchos entre un hecho y una dimensión |
| Hecho acumulativo | Hecho que se actualiza a medida que ocurren hitos, por ejemplo emisión y pago de una factura |
| Snapshot periódico | Hecho que guarda una fotografía de una situación en una fecha de corte |
| Role-playing | Uso de la misma dimensión con distintos papeles, por ejemplo fecha de emisión y fecha de pago |

---

**Fin del documento.**
