import json
import time
import random

while True:
    data = {
        "temperature": round(random.uniform(20, 40), 2),
        "humidity": round(random.uniform(30, 70), 2)
    }

    print("Sensor Data:", json.dumps(data))
    time.sleep(5)
