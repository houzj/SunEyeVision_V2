
longlong *
FUN_1800351a0(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 param_4,
             undefined8 *param_5)

{
  size_t _Size;
  undefined8 uVar1;
  code *pcVar2;
  longlong *plVar3;
  void *pvVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  void *pvVar7;
  longlong lVar8;
  void *pvVar9;
  ulonglong uVar10;
  longlong lVar11;
  longlong lVar12;
  
  lVar11 = *param_1;
  pvVar7 = (void *)param_1[1];
  lVar12 = (longlong)param_3 - lVar11;
  if (param_1[2] - (longlong)pvVar7 >> 3 == 0) {
    lVar8 = (longlong)pvVar7 - lVar11 >> 3;
    if (lVar8 == 0x1fffffffffffffff) {
      std::_Xlength_error("vector<T> too long");
      pcVar2 = (code *)swi(3);
      plVar3 = (longlong *)(*pcVar2)();
      return plVar3;
    }
    pvVar9 = (void *)(lVar8 + 1);
    uVar6 = param_1[2] - lVar11 >> 3;
    pvVar4 = (void *)0x0;
    pvVar7 = pvVar4;
    if (uVar6 <= 0x1fffffffffffffff - (uVar6 >> 1)) {
      pvVar7 = (void *)(uVar6 + (uVar6 >> 1));
    }
    if (pvVar7 < pvVar9) {
      pvVar7 = pvVar9;
    }
    if ((pvVar7 != (void *)0x0) &&
       (((void *)0x1fffffffffffffff < pvVar7 ||
        (pvVar4 = operator_new((longlong)pvVar7 * 8), pvVar4 == (void *)0x0)))) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    lVar11 = (longlong)param_3 - *param_1 >> 3;
    *(undefined8 *)((longlong)pvVar4 + lVar11 * 8) = *param_5;
    memmove(pvVar4,(void *)*param_1,(longlong)param_3 - *param_1 & 0xfffffffffffffff8);
    memmove((void *)((longlong)pvVar4 + (lVar11 + 1) * 8),param_3,
            param_1[1] - (longlong)param_3 & 0xfffffffffffffff8);
    pvVar9 = (void *)*param_1;
    lVar11 = param_1[1];
    if (pvVar9 != (void *)0x0) {
      operator_delete(pvVar9);
    }
    *param_1 = (longlong)pvVar4;
    param_1[2] = (longlong)((longlong)pvVar4 + (longlong)pvVar7 * 8);
    param_1[1] = (longlong)((longlong)pvVar4 + ((lVar11 - (longlong)pvVar9 >> 3) + 1) * 8);
  }
  else if ((longlong)pvVar7 - (longlong)param_3 >> 3 == 0) {
    uVar1 = *param_5;
    memmove(param_3 + 1,param_3,0);
    puVar5 = (undefined8 *)param_1[1];
    lVar11 = 1 - ((longlong)puVar5 - (longlong)param_3 >> 3);
    if (lVar11 != 0) {
      for (; lVar11 != 0; lVar11 = lVar11 + -1) {
        *puVar5 = uVar1;
        puVar5 = puVar5 + 1;
      }
    }
    param_1[1] = param_1[1] + 8;
    uVar10 = 0;
    uVar6 = (ulonglong)(param_1[1] + -8 + (7 - (longlong)param_3)) >> 3;
    if ((undefined8 *)(param_1[1] + -8) < param_3) {
      uVar6 = uVar10;
    }
    if (uVar6 != 0) {
      do {
        uVar10 = uVar10 + 1;
        *param_3 = uVar1;
        param_3 = param_3 + 1;
      } while (uVar10 != uVar6);
    }
  }
  else {
    uVar1 = *param_5;
    pvVar4 = (void *)((longlong)pvVar7 + -8);
    _Size = ((longlong)pvVar7 - (longlong)pvVar4 >> 3) * 8;
    pvVar9 = memmove(pvVar7,pvVar4,_Size);
    lVar11 = (longlong)pvVar4 - (longlong)param_3 >> 3;
    param_1[1] = (longlong)((longlong)pvVar9 + _Size);
    memmove((void *)((longlong)pvVar7 + lVar11 * -8),param_3,lVar11 * 8);
    puVar5 = param_3;
    if (param_3 != param_3 + 1) {
      do {
        *puVar5 = uVar1;
        puVar5 = puVar5 + 1;
      } while (puVar5 != param_3 + 1);
    }
  }
  *param_2 = *param_1 + (lVar12 >> 3) * 8;
  return param_2;
}

