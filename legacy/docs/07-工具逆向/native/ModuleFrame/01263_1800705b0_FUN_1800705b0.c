
longlong *
FUN_1800705b0(longlong *param_1,longlong *param_2,undefined8 *param_3,ulonglong param_4,
             undefined8 *param_5)

{
  undefined8 *puVar1;
  void *pvVar2;
  undefined8 uVar3;
  code *pcVar4;
  longlong *plVar5;
  void *pvVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  void *pvVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong lVar12;
  longlong lVar13;
  undefined8 local_res8;
  
  lVar13 = *param_1;
  lVar12 = (longlong)param_3 - lVar13;
  if (param_4 != 0) {
    lVar10 = param_1[1];
    if ((ulonglong)(param_1[2] - lVar10 >> 3) < param_4) {
      lVar10 = lVar10 - lVar13 >> 3;
      if (0x1fffffffffffffffU - lVar10 < param_4) {
        std::_Xlength_error("vector<T> too long");
        pcVar4 = (code *)swi(3);
        plVar5 = (longlong *)(*pcVar4)();
        return plVar5;
      }
      pvVar6 = (void *)0x0;
      uVar8 = param_1[2] - lVar13 >> 3;
      pvVar2 = (void *)(lVar10 + param_4);
      pvVar9 = pvVar6;
      if (uVar8 <= 0x1fffffffffffffff - (uVar8 >> 1)) {
        pvVar9 = (void *)(uVar8 + (uVar8 >> 1));
      }
      if (pvVar9 < pvVar2) {
        pvVar9 = pvVar2;
      }
      if ((pvVar9 != (void *)0x0) &&
         (((void *)0x1fffffffffffffff < pvVar9 ||
          (pvVar6 = operator_new((longlong)pvVar9 * 8), pvVar6 == (void *)0x0)))) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      lVar13 = (longlong)param_3 - *param_1 >> 3;
      FUN_1800732a0((void *)((longlong)pvVar6 + lVar13 * 8),param_4,param_5);
      FUN_18003af30(*param_1,param_3,pvVar6);
      FUN_18003af30(param_3,param_1[1],(void *)((longlong)pvVar6 + (lVar13 + param_4) * 8));
      pvVar2 = (void *)*param_1;
      lVar13 = param_1[1];
      if (pvVar2 != (void *)0x0) {
        operator_delete(pvVar2);
      }
      *param_1 = (longlong)pvVar6;
      param_1[2] = (longlong)((longlong)pvVar6 + (longlong)pvVar9 * 8);
      param_1[1] = (longlong)((longlong)pvVar6 + (param_4 + (lVar13 - (longlong)pvVar2 >> 3)) * 8);
    }
    else {
      uVar3 = *param_5;
      if ((ulonglong)(lVar10 - (longlong)param_3 >> 3) < param_4) {
        local_res8 = uVar3;
        FUN_18003af30(param_3,lVar10,param_3 + param_4);
        FUN_1800732a0(param_1[1],param_4 - (param_1[1] - (longlong)param_3 >> 3),&local_res8);
        param_1[1] = param_1[1] + param_4 * 8;
        puVar7 = (undefined8 *)(param_1[1] + param_4 * -8);
        uVar11 = 0;
        uVar8 = (ulonglong)((longlong)puVar7 + (7 - (longlong)param_3)) >> 3;
        if (puVar7 < param_3) {
          uVar8 = uVar11;
        }
        if (uVar8 != 0) {
          do {
            uVar11 = uVar11 + 1;
            *param_3 = uVar3;
            param_3 = param_3 + 1;
          } while (uVar11 != uVar8);
        }
      }
      else {
        puVar7 = (undefined8 *)(lVar10 + param_4 * -8);
        lVar13 = FUN_18003af30(puVar7,lVar10,lVar10);
        param_1[1] = lVar13;
        if (param_3 != puVar7) {
          lVar10 = lVar10 - (longlong)puVar7;
          do {
            puVar1 = puVar7 + -1;
            puVar7 = puVar7 + -1;
            *(undefined8 *)(lVar10 + (longlong)puVar7) = *puVar1;
          } while (param_3 != puVar7);
        }
        puVar7 = param_3;
        if (param_3 != param_3 + param_4) {
          do {
            *puVar7 = uVar3;
            puVar7 = puVar7 + 1;
          } while (puVar7 != param_3 + param_4);
        }
      }
    }
  }
  *param_2 = *param_1 + (lVar12 >> 3) * 8;
  return param_2;
}

