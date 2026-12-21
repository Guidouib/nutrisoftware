import { describe, expect, it } from 'vitest'
import { calcularImc, clasificarImc, nivelPorImc } from './antropometria'

describe('calcularImc', () => {
  it('divide el peso por la talla en metros al cuadrado', () => {
    expect(calcularImc(70, 175)).toBe(22.9)
  })

  it('devuelve null si falta una medida', () => {
    expect(calcularImc(null, 175)).toBeNull()
    expect(calcularImc(70, null)).toBeNull()
  })
})

describe('clasificarImc', () => {
  it.each([
    [15.9, 'Delgadez severa'],
    [18.4, 'Bajo peso'],
    [18.5, 'Normal'],
    [24.9, 'Normal'],
    [25, 'Sobrepeso'],
    [34.9, 'Obesidad grado I'],
    [40, 'Obesidad grado III'],
  ])('IMC %s → %s', (imc, esperado) => {
    expect(clasificarImc(imc)).toBe(esperado)
  })
})

describe('nivelPorImc', () => {
  it('colorea el semáforo según los cortes de la OMS', () => {
    expect(nivelPorImc(22)).toBe('optimo')
    expect(nivelPorImc(27)).toBe('precaucion')
    expect(nivelPorImc(17.5)).toBe('precaucion')
    expect(nivelPorImc(16)).toBe('critico')
    expect(nivelPorImc(32)).toBe('critico')
    expect(nivelPorImc(null)).toBe('neutro')
  })
})
