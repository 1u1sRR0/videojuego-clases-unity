"""
EXAMEN 1 - SOLUCIÓN (CORREGIDA Y ESTABLE)

Incluye:
- Ejercicio 1: Automatización GUI con Validación Visual (pyautogui + pyperclip)
- Ejercicio 2: Navegación Web Dinámica y Esperas Explícitas (Selenium + WebDriverWait)
- Ejercicio 3: Organizador de Archivos y Ejecución de Procesos (os + shutil + subprocess)

IMPORTANTE (Ejercicio 1):
- Debes tener un archivo llamado EXACTAMENTE: referencia_notepad.png
- Debe estar en la MISMA carpeta que este script.
- La imagen debe ser un recorte del icono del Bloc de notas (lo más estable).
"""

# =========================
# IMPORTS GENERALES
# =========================
import os
import time
import shutil
import subprocess
from datetime import datetime
from pathlib import Path
import platform


# ============================================================
# EJERCICIO 1: Automatización GUI con Validación Visual
# ============================================================
def ejercicio_1_gui_validacion_visual():
    """
    Enunciado (resuelto paso a paso):
    - Abrir una app con Win + R (pyautogui)
    - while esperando imagen visible (máx 10 segundos)
    - si detecta imagen, escribir mensaje (pyautogui.write o pyperclip para tildes)
    - cerrar con hotkey (alt+f4) y alerta final
    """
    # ----- PASO 0: Imports específicos del ejercicio -----
    import pyautogui
    import pyperclip

    # (Recomendación para estabilidad) Pausa mínima entre acciones
    pyautogui.PAUSE = 0.05

    # ----- PASO 1: Abrir una aplicación mediante atajo (Win + R) -----
    # (Ejemplo: Bloc de notas)
    pyautogui.hotkey("win", "r")
    time.sleep(0.6)
    pyautogui.write("notepad")
    pyautogui.press("enter")
    time.sleep(0.8)  # damos tiempo a que aparezca la ventana

    # ----- PASO 2: Bucle while que espera una imagen específica (máx 10s) -----
    # NOTA: Debes capturar y guardar una imagen de referencia (icono del bloc).
    # Guarda el archivo como: "referencia_notepad.png" en la misma carpeta del script.
    referencia_img = "referencia_notepad.png"

    # Umbral tolerante para evitar fallos por escalado/tema
    UMBRAL = 0.50

    inicio = time.time()
    encontrada = False

    while (time.time() - inicio) <= 10:
        try:
            # locateOnScreen puede lanzar excepción si no la encuentra (según versión),
            # por eso SIEMPRE lo envolvemos en try/except.
            ubicacion = pyautogui.locateOnScreen(referencia_img, confidence=UMBRAL)
        except Exception:
            ubicacion = None

        if ubicacion is not None:
            encontrada = True
            break

        # MUY IMPORTANTE: el sleep debe estar DENTRO del while
        time.sleep(0.2)

    # ----- PASO 3: Si detecta imagen, escribir mensaje personalizado -----
    if encontrada:
        time.sleep(1)

        # Click en el centro de la pantalla para asegurar foco
        pyautogui.click(pyautogui.size().width // 2, pyautogui.size().height // 2)

        mensaje = "¡Hola profe! Automatización GUI completada con éxito. Ñáéíóú"
        pyperclip.copy(mensaje)
        pyautogui.hotkey("ctrl", "v")
    else:
        # Si no se detecta, lo indicamos (sin reventar el script)
        print("No se detectó la imagen de referencia dentro de 10 segundos.")

    # ----- PASO 4: Cerrar la aplicación con hotkey (Alt + F4) -----
    time.sleep(1)
    pyautogui.hotkey("alt", "f4")

    # ----- PASO 5: Mostrar alerta de confirmación -----
    pyautogui.alert("Ejercicio 1 terminado (script finalizado).")


# ============================================================
# EJERCICIO 2: Navegación Web Dinámica y Esperas Explícitas
# ============================================================
def ejercicio_2_selenium_esperas_explicitas():
    """
    Enunciado (resuelto):
    - Selenium maximizado
    - ChromeOptions para ocultar banner automation
    - Navegar a python.org
    - WebDriverWait + visibility_of_element_located
    - Intentar XPATH completo (varios)
    - Si fallan, fallback estable por ID (para que funcione siempre)
    - Buscar "asyncio" y abrir un resultado
    """
    from selenium import webdriver
    from selenium.webdriver.common.by import By
    from selenium.webdriver.common.keys import Keys
    from selenium.webdriver.support.ui import WebDriverWait
    from selenium.webdriver.support import expected_conditions as EC
    from selenium.common.exceptions import TimeoutException

    options = webdriver.ChromeOptions()
    options.add_argument("--start-maximized")
    options.add_experimental_option("excludeSwitches", ["enable-automation"])
    options.add_experimental_option("useAutomationExtension", False)

    driver = webdriver.Chrome(options=options)

    try:
        driver.get("https://www.python.org/")
        wait = WebDriverWait(driver, 15)

        # 1) Probar XPATHs completos (cumple el enunciado)
        xpaths_busqueda = [
            "/html/body/div[1]/div[2]/div/section/form/fieldset/input",
            "/html/body/div[1]/div[3]/div/section/form/fieldset/input",
            "/html/body/div[1]/div[2]/div/section/div[2]/form/fieldset/input",
            "/html/body/div[1]/div[3]/div/section/div[2]/form/fieldset/input",
        ]

        search_input = None
        for xp in xpaths_busqueda:
            try:
                print(f"Intentando XPATH completo: {xp}")
                search_input = WebDriverWait(driver, 4).until(
                    EC.visibility_of_element_located((By.XPATH, xp))
                )
                print("✅ Campo encontrado con XPATH.")
                break
            except TimeoutException:
                print("❌ No encontrado con ese XPATH.")

        # 2) Fallback: SIEMPRE funciona en python.org (id fijo)
        if search_input is None:
            print("⚠️ Fallback a ID estable: id-search-field")
            search_input = wait.until(
                EC.visibility_of_element_located((By.ID, "id-search-field"))
            )

        # 3) Escribir palabra y ENTER
        search_input.clear()
        search_input.send_keys("asyncio")
        search_input.send_keys(Keys.ENTER)

        # 4) Esperar resultados (contenedor)
        wait.until(EC.visibility_of_element_located((By.CSS_SELECTOR, "div#content")))

        # 5) Click primer link que contenga 'asyncio'
        links = driver.find_elements(By.TAG_NAME, "a")
        for a in links:
            if "asyncio" in ((a.text or "").lower()):
                a.click()
                break

        time.sleep(2)

    finally:
        driver.quit()

# ============================================================
# EJERCICIO 3: Organizador de Archivos y Ejecución de Procesos
# ============================================================
def ejercicio_3_organizador_archivos():
    """
    Enunciado (resuelto paso a paso):
    - os para listar archivos de Descargas
    - filtrar .txt y .xlsx
    - mover con shutil a carpeta Procesados (crear si no existe)
    - subprocess/os.startfile para abrir el último movido
    - imprimir fecha de última modificación en formato legible
    """
    # ----- PASO 1: Enlistar archivos de Descargas -----
    descargas = Path.home() / "Downloads"
    if not descargas.exists():
        descargas = Path.home() / "Descargas"

    if not descargas.exists():
        raise FileNotFoundError("No se encontró la carpeta Descargas/Downloads en este usuario.")

    archivos = os.listdir(descargas)

    # ----- PASO 2: Filtrar .txt y .xlsx -----
    filtrados = []
    for f in archivos:
        ruta = descargas / f
        if ruta.is_file() and ruta.suffix.lower() in [".txt", ".xlsx"]:
            filtrados.append(ruta)

    if not filtrados:
        print("No se encontraron archivos .txt o .xlsx en Descargas.")
        return

    # ----- PASO 3: Crear carpeta Procesados -----
    procesados_dir = descargas / "Procesados"
    procesados_dir.mkdir(exist_ok=True)

    # ----- PASO 4: Mover archivos -----
    ultimo_movido = None
    for ruta in filtrados:
        destino = procesados_dir / ruta.name
        shutil.move(str(ruta), str(destino))
        ultimo_movido = destino

    # ----- PASO 5: Abrir último movido -----
    if ultimo_movido is None:
        return

    sistema = platform.system().lower()

    if sistema.startswith("win"):
        os.startfile(str(ultimo_movido))  # Windows
    elif sistema == "darwin":
        subprocess.Popen(["open", str(ultimo_movido)])
    else:
        subprocess.Popen(["xdg-open", str(ultimo_movido)])

    # ----- PASO 6: Imprimir fecha última modificación -----
    ts = os.path.getmtime(ultimo_movido)
    fecha_legible = datetime.fromtimestamp(ts).strftime("%Y-%m-%d %H:%M:%S")
    print(f"Último archivo procesado: {ultimo_movido.name}")
    print(f"Última modificación: {fecha_legible}")


# ============================================================
# MAIN: Ejecutar cada ejercicio
# ============================================================
if __name__ == "__main__":
    print("EXAMEN 1 - Selecciona ejercicio a ejecutar:")
    print("1) GUI con validación visual (pyautogui)")
    print("2) Selenium con esperas explícitas")
    print("3) Organizador de archivos (Descargas -> Procesados)")
    opcion = input("Opción (1/2/3): ").strip()

    if opcion == "1":
        ejercicio_1_gui_validacion_visual()
    elif opcion == "2":
        ejercicio_2_selenium_esperas_explicitas()
    elif opcion == "3":
        ejercicio_3_organizador_archivos()
    else:
        print("Opción inválida.")
