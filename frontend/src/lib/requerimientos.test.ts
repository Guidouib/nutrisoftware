import { describe, expect, it } from 'vitest'
import { factorActividad, gastoEnergeticoTotal, tmbMifflinStJeor } from './requerimientos'

describe('tmbMifflinStJeor', () => {
  it('aplica la constante +5 en hombres', () => {
    // 10·70 + 6.25·175 − 5·30 + 5
    expect(tmbMifflinStJeor(70, 175, 30, 'M')).toBe(1649)
  })

  it('aplica la constante −161 en mujeres', () => {
    // 10·60 + 6.25·165 − 5·25 − 161
    expect(tmbMifflinStJeor(60, 165, 25, 'F')).toBe(1345)
  })
})

describe('gastoEnergeticoTotal', () => {
  it('multiplica la TMB por el factor de actividad', () => {
    const tmb = tmbMifflinStJeor(70, 175, 30, 'M')
    expect(gastoEnergeticoTotal(70, 175, 30, 'M', 'moderado'))
      .toBe(Math.round(tmb * factorActividad('moderado')))
  })
})
