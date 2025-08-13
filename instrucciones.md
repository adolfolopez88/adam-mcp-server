# Instrucciones

## Problematica

necesito crear un servidor mcp y a medida que avancemos creare funcionalidades  

1. genera un servidor mcp con el sdk de .net, el servidor debe ser capaz de conectarse con el api de claude debe resivir una url de algun sitio y buscar informacion dentro de el.
2. por cada una de las instrucciones ejecutadas crea un archivo de exportacion con la converzacion que has ejecutado comando `/export`
3. cada uno de los archivos de converzaciones deben quedar almacenados en el directorio `conversations`
4. dockeriza el servidor en un contenedor de docker
5. generar un archivo de instrucciones para ejecutar el contendor
6. crea un archivo docker compose donde agreguemos la variable de entorno de CLAUDE_API_KEY
7. necesito una api que me permita interactuar con el servidor mcp que resiva el parametro url y promp y ejecute la accion
8. puedes agregar swagger al api 
9. no consigo ver el api de /swagger desde mi maquina usando el puerto que indicas desde  el contenedor ya corriendo. identificar cuales pueden ser las posibles soluciones.
10. en la descripcion /swagger del api agrega el curl en cada uno de los metodos.
11. es necesario subir este contenido a un repo a mi cuenta genera la configuraciones necesarias para poder crear un repositoria en github.
