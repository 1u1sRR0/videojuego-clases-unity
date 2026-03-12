from selenium import webdriver
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC
from time import sleep

driver = webdriver.Chrome()
wait = WebDriverWait(driver, 40)

driver.get("https://es.finance.yahoo.com/")

try:
    btn_cookies = WebDriverWait(driver, 8).until(
        EC.element_to_be_clickable((By.NAME, "agri"))
    )
    btn_cookies.click()
except:
    pass

driver.maximize_window()

buscador = wait.until(EC.element_to_be_clickable((By.ID, "ybar-sbq")))
buscador.clear()
buscador.send_keys("AAPL")
wait.until(EC.element_to_be_clickable((By.ID, "ybar-search"))).click()

wait.until(lambda d: "/quote/AAPL" in d.current_url)

try:
    h1 = wait.until(EC.visibility_of_element_located((By.TAG_NAME, "h1")))
    print("H1 detectado:", h1.text)
except:
    print("No pude leer el H1.")

candidatos = wait.until(
    EC.presence_of_all_elements_located(
        (By.CSS_SELECTOR, "fin-streamer[data-field='regularMarketPrice']")
    )
)

# Filtrar: visibles y con data-value
precios_ok = []
for el in candidatos:
    try:
        if el.is_displayed():
            dv = el.get_attribute("data-value")
            tx = el.text.strip()
            if dv and tx:
                precios_ok.append((tx, dv))
    except:
        pass

if not precios_ok:
    print("No encontré precios válidos. Voy a imprimir cuantos candidatos vi:", len(candidatos))
    for i, el in enumerate(candidatos[:10]):
        try:
            print(i, "text=", el.text, "data-value=", el.get_attribute("data-value"))
        except:
            pass
    driver.quit()
    raise SystemExit

def to_float(s):
    try:
        return float(s)
    except:
        return -1.0

mejor = max(precios_ok, key=lambda t: to_float(t[1]))

print("Precio AAPL:", mejor[0])
print("Valor interno (data-value):", mejor[1])

sleep(5)
driver.quit()
