# Agentes, herramientas y MCP

Un agente es un modelo que, además de generar texto, decide cuándo llamar a herramientas. La llamada a herramientas (tool calling) funciona así: el modelo recibe la descripción de cada función, devuelve el nombre y los argumentos de la que quiere usar, la aplicación la ejecuta y le devuelve el resultado para que continúe.

La calidad de la descripción de cada herramienta importa tanto como su código, porque es lo único que el modelo ve para decidir si la usa.

MCP (Model Context Protocol) es un protocolo abierto para exponer herramientas, recursos y prompts a cualquier cliente compatible. Un servidor MCP puede comunicarse por entrada y salida estándar o por HTTP. La ventaja es que la misma herramienta sirve para distintos asistentes sin reescribirla.

A2A (Agent to Agent) es un protocolo complementario: en lugar de conectar un agente con herramientas, conecta agentes entre sí para que se deleguen tareas.
