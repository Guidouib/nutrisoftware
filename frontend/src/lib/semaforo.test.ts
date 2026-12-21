import { describe, expect, it } from 'vitest'
import { nivelPorCobertura, nivelPorRango } from './semaforo'

describe('nivelPorRango', () => {
  it('distingue óptimo, tolerado y fuera de rango', () => {
    expect(nivelPorRango(5, [4, 6], [3, 7])).toBe('optimo')
    expect(nivelPorRango(6.5, [4, 6], [3, 7])).toBe('precaucion')
    expect(nivelPorRango(8, [4, 6], [3, 7])).toBe('critico')
  })

  it('sin valor no opina', () => {
    expect(nivelPorRango(null, [4, 6])).toBe('neutro')
    expect(nivelPorRango(Number.NaN, [4, 6])).toBe('neutro')
  })
})

describe('nivelPorCobertura', () => {
  it.each([
    [100, 'optimo'],
    [85, 'precaucion'],
    [118, 'precaucion'],
    [70, 'critico'],
  ])('%s %% → %s', (porcentaje, esperado) => {
    expect(nivelPorCobertura(porcentaje)).toBe(esperado)
  })
})
