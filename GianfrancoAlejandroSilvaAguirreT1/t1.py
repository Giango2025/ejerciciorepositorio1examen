# calculadora.py

NOTA_MINIMA_APROBATORIA = 3.0 # Definimos el umbral aquí

def calcular_promedio(notas):
    """Calcula el promedio (media aritmética) de una lista de notas."""
    if not notas:
        return 0.0
    return sum(notas) / len(notas)

def determinar_estado(promedio):
    """Determina si el estudiante aprueba o reprueba basado en el promedio."""
    # Usamos la constante definida en este módulo
    if promedio >= NOTA_MINIMA_APROBATORIA:
        return "APROBADO"
    else:
        return "REPROBADO"