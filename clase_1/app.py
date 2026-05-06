from flask import Flask, render_template, request
import random

app = Flask(__name__)

numero_secreto = random.randint(1, 100)

@app.route("/", methods=["GET", "POST"])
def index():
    mensaje = ""
    
    if request.method == "POST":
        intento = int(request.form["numero"])
        
        global numero_secreto
        
        if intento < numero_secreto:
            mensaje = "⬆ El número es mayor"
        elif intento > numero_secreto:
            mensaje = "⬇ El número es menor"
        else:
            mensaje = "🎉 ¡Adivinaste!"

    return render_template("index.html", mensaje=mensaje)

app.run(debug=True)