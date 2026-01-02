# Carga_SCALES

* Servicio WCF SCALES
* Windows Forms
## Unidad de Negocio

Carga

## Pre-requisitos 📋

* Install .NET Framework 4.6.1 for VS and runtime for IIS
* Install Visual Studio 2015
* Install Oracle Database 19C

## Construido con 🛠️

* NET Framework 4.6.1
* Visual Studio 2015
* Servicio WCF C#
* Windows Forms C#

## Ramas y Versionamiento 📌

Ante cualquier cambio, mejora, optimización de código fuente o migración de librerías, es necesario realizarlos sobre una nueva rama. Para ello, nos ubicamos sobre la rama master y listamos las ramas existentes:

```
$ git branch -a
```
Creamos nueva rama:
```
$ git branch [NOMBRE_RAMA]
```
Ingresamos a la rama creada:
```
$ git checkout [NOMBRE_RAMA]
```
Realimos los ajustes necesarios en el código fuente y procedemos a subir los cambios al repositorio:
```
$ git add .
$ git commit -m "[COMENTARIO]"
$ git push --set-upstream origin [NOMBRE_RAMA]
```

## Autores ✒️

Jonathan Alcides Adrianzen Manrique: Migración de librerías para Oracle Database 19c

## Servicios que tiene el proyecto

#### Lista de servicios del Contrato:
```http
http://[URL_TALMA]/srvSCALES/SCALES_WCF.svc
```
* BE.DbResult Insert(BE.BE_SCALE objScale);
* BE.DbResult Update(BE.BE_SCALE objScale);
* BE.DbResult InsertNull(BE.BE_SCALE objScale);
* BE.BE_SCALE Get_Scales_ID(String CO_EMPR, String NU_GROUP, String CO_NEGO);
* List<BE.BE_SCALE> Get_Scales_ALL(String CO_EMPR,String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA);
* List<BE.BE_SCALE> Get_Scales_ALL_2(String CO_EMPR, String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA, out  BE.DbResult _Respu);
* BE.DbResult Insert_Log_User_Impr(BE.BE_SCALE objScale);
* List<BE.BE_SCALE> Get_Historial_Impresion(String CO_EMPR, String CO_NEGO, String NU_GROUP, String NU_GUIA_MADR, String NU_GUIA, String NU_MANI, out BE.DbResult _Respu);
* BE.DbResult Get_Ultimo_Grupo(String CO_EMPR);
* BE.BE_USER Get_Usuario_Hermes(String ICO_EMPR, String ICO_NEGO, String INU_MANI, String INU_GUIA_MADR, String INU_GUIA, String INU_GRUPO, String IIP, String ICOM);
* BE.BE_EXPO Get_Data_Expo(String ICO_EMPR, String ICO_NEGO, String INU_GUIA_MADR, String INU_GUIA);
* BE.BE_ESTIMADO Get_Data_Estimado(String INU_GUIA_MADR, String INU_GUIA);
* BE.BE_ESTIMADO Get_Data_SHC(String INU_GUIA_MADR, String INU_GUIA);
* BE.BE_SCALE Get_Data_GUIA(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA);
* BE.DbResult TimeClose(String CO_EMPR);
* BE.BE_INIC CargaInicial(BE.BE_INIC _BE_INIC);
* BE.BE_USER Get_Rol_User(BE.BE_USER _BE_USER);
* decimal RegistrarValidaDua(List<string> arrParametros);
* string ObtenerGetValidaDua(List<string> arrParametros);
* void UpdateValidaDua(List<string> arrParametros);
* string GetValidaRol(string codUsuario);
* BE.DbResult Get_fecha_Impr(string CO_EMPR, string NU_GROUP, string CO_NEGO, string NU_MANI, string NU_GUIA_MADR, string NU_GUIA_HIJA);
* BE.BE_SCALE Get_Data_GUIA_TRANS(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA);


  #### Servicios referenciados (Endpoints):
```http
http://[URL_TALMA]/services/srvSSG/Contratos/srvSeguridad.svc
```
```http
http://[URL_TALMA]/srvSCALES/SCALES_WCF.svc
```
