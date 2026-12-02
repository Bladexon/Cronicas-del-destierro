# Crónicas del destierro — contexto del proyecto

Este archivo le da a Claude Code el contexto completo del proyecto. Léelo entero antes de proponer o escribir código.

## 1. Cómo trabajar con Alan

- **Respuestas cortas:** Alan tiene poco tiempo. Responde breve y directo, sin perder calidad.
- **Idioma:** responde siempre en español. Comentarios en el código y mensajes de commit también en español.
- **Quién es:** Alan es el programador de un equipo universitario de 4 personas. Los otros tres se encargan de arte, modelado, animación y documentos. Alan sabe programar, pero está aprendiendo Unity y C# a fondo: explica brevemente el porqué de cada decisión y lo que hace el código nuevo.
- **Pasos pequeños:** propone y construye en pasos cortos que Alan pueda probar en Unity antes de seguir. No escribas cinco sistemas de golpe.
- **El editor de Unity:** no puedes verlo. Cuando algo se configure en el editor (Inspector, Package Manager, crear prefabs, asignar referencias, capas, tags, NavMesh), da instrucciones exactas, paso a paso, con los nombres de los menús.
- **Pregunta antes de:** instalar o quitar paquetes, cambiar Project Settings, borrar o mover assets que no creaste tú, o tocar escenas y prefabs del equipo.
- **Git:** no hagas commit ni push a menos que Alan lo pida. La versión inicial se subió a `main`; a partir de ahí, todo el equipo (Alan incluido) trabaja en branches. Commits y PRs **sin** líneas `Co-Authored-By`. Autor: Alan Alvarez (`Bladexon`), nunca otra cuenta configurada en su PC.
- **Prioridad:** primero terminar el juego, después pulirlo. Si algo complica el alcance, dilo y propón la versión más simple que funcione.

## 2. El proyecto

- **Qué es:** proyecto de la materia de videojuegos (TFE Desarrollo de Videojuegos). El objetivo de la materia es presentar una propuesta sólida y profesional.
- **Entregable:** un **nivel tutorial jugable** del juego y, con él, un **tráiler de gameplay**. Originalmente la materia pedía un corto animado; el equipo eligió hacer gameplay porque un corto 3D terminado era demasiado trabajo.
- **Género:** hack and slash en 3D, tercera persona, con **cámaras fijas por zona** (ver sección 4). No es un hack and slash estilo Devil May Cry o God of War.
- **Ambientación:** China imperial, inspirada en la dinastía Tang.
- **Tono de la historia:** misterio y conspiración palaciega, al estilo de Sekiro: Shadows Die Twice.

## 3. Datos técnicos

- **Unity:** 6000.3.23f1 (Unity 6.3 LTS). Todo el equipo debe usar exactamente esta versión. No actualices la versión del proyecto.
- **Render:** Universal Render Pipeline (URP 17.3). Se usa el asset de PC (`Assets/Settings/PC_RPAsset.asset`). El juego es para PC, no para móvil.
- **Entrada:** Input System 1.20, con el asset `Assets/InputSystem_Actions.inputactions`. Tiene **Generate C# Class** activado: en código se usa la clase `InputSystem_Actions` (`controles.Player.Jump`, etc.). Usa el Input System, no el `Input` antiguo. Se soporta **teclado y mando** desde el principio. Correr en mando = botón B (Crouch se movió al clic del stick izquierdo).
- **IDE:** Visual Studio Code (hay carpeta `.vscode`).
- **Repositorio:** GitHub, `Bladexon/Cronicas-del-destierro`. Tiene `.gitignore` y `.gitattributes` oficiales de Unity (con macros de Git LFS para binarios). Los archivos `.meta` siempre se suben. `Library/`, `Temp/`, `Logs/` y `UserSettings/` están ignorados.
- **Trabajo en equipo:** dos personas no deben editar la misma escena al mismo tiempo. Usar prefabs y escenas de prueba separadas.

### Paquetes

Instalados: URP, Input System, **Cinemachine 3.1.8**, Timeline (cinemáticas), AI Navigation (NavMesh para el enemigo), Unity UI (uGUI), Test Framework, IDE (Visual Studio / Rider). En Cinemachine 3 los componentes se llaman `CinemachineCamera` y `CinemachineBrain` (ya no `CinemachineVirtualCamera`).

Ya se quitaron: Visual Scripting, Multiplayer Center, Version Control / Collab Proxy, AI Assistant e Inference Engine (Sentis). También se borraron los restos de la plantilla (`Readme`, `TutorialInfo/`, `SampleScene`, `SampleSceneProfile`, `Mobile_RPAsset`, `Mobile_Renderer`) y el nivel de calidad Mobile. Solo queda el nivel de calidad PC.

## 4. La cámara: lo más importante del juego

- **Cámaras fijas por zona**, como en *Prince of Persia: Las Arenas del Tiempo* y en los primeros *Resident Evil* (1, 2 y 3). La cámara no va sobre el hombro ni gira libremente: cada zona tiene un encuadre fijo, alejado y cinematográfico, que deja ver el escenario, el camino y a los enemigos.
- **Implementación prevista:** una `CinemachineCamera` por zona; un trigger (`BoxCollider` en modo trigger) por zona que, al entrar el jugador, sube la prioridad de su cámara. El `CinemachineBrain` hace la transición con un blend suave. Las cámaras pueden seguir con la mirada a Mei (LookAt) sin moverse de su lugar, o hacer un ligero desplazamiento, según la zona.
- **Controles relativos a la cámara:** el movimiento de Mei se calcula según la cámara activa. Al cambiar de cámara, se debe **conservar la dirección del stick o de las teclas mientras el jugador no las suelte**, para que el cambio de encuadre no lo haga dar la vuelta de golpe. Es un detalle clave del género.
- Es la tarea con más riesgo: el equipo tiene poca experiencia con Cinemachine. Dale prioridad y tiempo.

## 5. Historia (resumen)

- **Mei** (18 años) es hija de **Lan**, la boticaria de confianza del emperador. Una noche la guardia imperial ataca su casa y mata a Lan; Mei escapa gracias a que su madre se sacrifica.
- Mei encuentra un pergamino con el **sello del dragón**: la orden de ejecución de ambas, firmada por el emperador. El imperio las declara traidoras.
- El **maestro Gao**, antiguo maestro de armas de la corte, la rescata y la entrena años en el uso de la **lanza** en su dojo, en las afueras. A los 18, Mei escapa del dojo para matar al emperador, aunque Gao le advierte que hay algo más detrás.
- **La verdad:** el **Gran Consejero Zhao Yan** envenena al emperador con un supuesto elixir de inmortalidad. Lan lo descubrió y Zhao Yan usó el sello para ejecutarla. Después manipula a Mei haciéndose pasar por aliado de su madre.
- **Dos finales:** si Mei consigue la última página de la carta de su madre (de un jefe opcional), descubre la verdad a tiempo, salva al emperador y derrota a Zhao Yan. Si no, mata al emperador y descubre demasiado tarde que fue manipulada.
- **Objetos clave:** anillo de jade partido, pergamino con el sello del dragón, diario de botánica de Lan, frasco de veneno violeta, carta sin enviar.
- Mei sabe herbolaria por su madre: recolecta plantas y prepara ungüentos y venenos. Por eso el juego tiene recolección y crafteo.

Todo esto es contexto. **Para la entrega solo se construye el nivel tutorial.**

## 6. Lo que se va a construir: el nivel tutorial

Un solo bosque, siguiendo un camino principal, con cámaras fijas que encuadran cada zona. Las instrucciones aparecen como íconos de tinta china sobre rocas y troncos, y las explicaciones de las plantas salen de páginas del diario de Lan.

**Inicio**
1. Mei sale a escondidas del dojo al amanecer y toma el camino que baja al bosque.
2. El jugador aprende a moverse y a correr con Shift. Se ven los primeros cambios de cámara entre zonas.
3. A los lados del camino hay hierbas comunes. Al recoger la primera aparece una página del diario: con estas hierbas se preparan remedios.

**Desarrollo**
1. **Bifurcación:** un sendero lateral con saltos entre rocas y troncos que enseña el salto. Caer quita vida. Al final hay una hierba rara como recompensa.
2. **Plantas peligrosas:** zona de plantas moradas y rojizas (venenosas, sirven para venenos) y plantas carnívoras que hacen daño si Mei se acerca.
3. **Primer combate:** un **jabalí** ataca. El jugador aprende a atacar con la lanza, a recibir daño y a ver su vida. Al morir puede soltar un material de crafteo (opcional).
4. **Primer remedio:** Mei prepara su primer ungüento con las hierbas recogidas y se cura.

**Desenlace**
1. Mei llega al borde del bosque y encuentra en un árbol un cartel de "Se busca" con su retrato.
2. La cámara se abre y muestra el pueblo a lo lejos y el palacio imperial. Aparece el título. Fin del tutorial.

**El jabalí es el único enemigo del tutorial.** No hay guardias ni jefes.

## 7. Alcance de programación

### Obligatorio (mínimo para entregar)

1. Estructura del proyecto ordenada (carpetas, escenas, prefabs).
2. Sistema de cámaras fijas por zona con Cinemachine y controles relativos a la cámara.
3. Movimiento de Mei: caminar, correr con Shift, saltar.
4. Vida finita: si Mei muere, se reinicia el nivel o el último punto de control.
5. Combate básico con la lanza: atacar y hacer daño (dos botones de ataque para combos si da tiempo).
6. Enemigo (jabalí) que recibe daño, ataca a Mei y muere. IA sencilla con NavMesh: patrullar o esperar, perseguir, atacar, morir.

### Importante (después del mínimo)

- Recolección de plantas, inventario y crafteo sencillo de ungüentos que curan.
- Plantas venenosas y plantas carnívoras que hacen daño.
- Páginas del diario / tutorial con íconos de tinta.
- Cartel de "Se busca" y el cierre del nivel con la cámara abierta.
- Efecto de post-procesado en pantalla con poca vida.
- Sonido ambiental por zona.

### No importante (solo si sobra tiempo)

Peso en el inventario, rueda radial para preparar remedios, audio espacial 3D, 60 fps garantizados, cámara lenta al matar al último enemigo, cargas ocultas entre zonas.

### Fuera de alcance (no programar a menos que Alan lo pida)

Sigilo, parkour avanzado (correr por paredes), guardias, jefes, el consejero, diálogos con decisiones, finales, ciclo de día y noche, clima, varias armas, lock-on o Z-targeting (choca con la cámara fija), generación procedural, multijugador, versión móvil o de consola.

## 8. Arquitectura sugerida

Es una propuesta. Coméntala con Alan antes de crear la estructura.

```
Assets/_Project/
  Scenes/        Tutorial.unity, escenas de prueba por persona
  Scripts/
    Core/        GameManager, reinicio, checkpoints
    Player/      PlayerMovement, PlayerInput, PlayerAnimation
    Camera/      CameraZone, CameraRelativeInput
    Combat/      Health, IDamageable, PlayerCombat, Hitbox/Hurtbox
    Enemies/     BoarAI (máquina de estados)
    Items/       Pickup, Inventory, Recipe, ItemData (ScriptableObject)
    UI/          HUD, mensajes del diario, menú de recetas
  Prefabs/
  Data/          ScriptableObjects de plantas y recetas
  Art/  Audio/  Materials/
```

- Movimiento con `CharacterController`.
- Un componente `Health` compartido por Mei y el jabalí (interfaz `IDamageable`), con eventos para la UI y la muerte.
- Datos de plantas y recetas como `ScriptableObject`, para que el equipo los edite sin tocar código.
- Componentes pequeños con una sola responsabilidad.

## 9. Estado actual del proyecto

- Estructura `Assets/_Project/` creada (sección 8).
- Escena de prueba: `Assets/_Project/Scenes/Test_Alan.unity` (plano, cápsula "Mei" con tag Player, dos zonas de cámara).
- `Scripts/Player/PlayerMovement.cs`: `CharacterController`, caminar, correr, salto y **doble salto** configurable (`alturaSegundoSalto`, `saltosMaximos`). Movimiento relativo a la cámara: al cambiar de cámara (detectado con `CinemachineBrain.ActiveVirtualCamera`) conserva los ejes viejos mientras el input no cambie; si el jugador suelta o gira el stick más de `umbralCambioInput` (25°), adopta la cámara nueva.
- `Scripts/Camera/CameraZone.cs`: trigger por zona que sube la prioridad de su `CinemachineCamera` (10 activa, 0 inactiva). Mei necesita el tag `Player`.
- Probado y funcionando. Falta pulir la sensación del movimiento.
- El arte y el modelo 3D de Mei los está haciendo el resto del equipo. Mientras tanto, usa cápsulas y cubos como placeholders.
- Equipo de arte: estilo 3D estilizado tipo hand-painted, paleta de tonos tierra, verde bosque, azul pizarra y acentos rojo bermellón. Violeta como color del veneno.

## 10. Datos para no confundirse

- La protagonista se llama **Mei** (en algunos documentos del equipo aparece como "Mai" o "May": es Mei).
- Su arma es una **lanza** china tradicional (en el Gantt dice "arma corta": es un error).
- El maestro se llama **Gao**; el villano, **Zhao Yan**; la madre, **Lan**.
