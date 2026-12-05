
longlong * FUN_180032ff0(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  code *pcVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  void *pvVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  
  if (param_1 != param_2) {
    lVar9 = *param_2;
    lVar8 = param_2[1];
    if (lVar9 == lVar8) {
      puVar1 = (undefined8 *)param_1[1];
      for (puVar4 = (undefined8 *)*param_1; puVar4 != puVar1; puVar4 = puVar4 + 0xf) {
        (**(code **)*puVar4)(puVar4,0);
      }
      lVar9 = *param_1;
    }
    else {
      lVar7 = (lVar8 - lVar9) + SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar8 - lVar9),8);
      uVar11 = (lVar7 >> 6) - (lVar7 >> 0x3f);
      lVar2 = *param_1;
      lVar7 = param_1[1] - lVar2;
      lVar7 = lVar7 + SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar7),8);
      uVar10 = (lVar7 >> 6) - (lVar7 >> 0x3f);
      if (uVar10 < uVar11) {
        lVar8 = param_1[2] - lVar2;
        lVar7 = SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar8),8) + lVar8;
        if ((ulonglong)((lVar7 >> 6) - (lVar7 >> 0x3f)) < uVar11) {
          if (lVar2 != 0) {
            FUN_180035820(lVar8,lVar2,param_1[1]);
            operator_delete((void *)*param_1);
          }
          lVar9 = SUB168(SEXT816(-0x7777777777777777) * SEXT816(param_2[1] - *param_2),8) +
                  (param_2[1] - *param_2);
          uVar10 = (lVar9 >> 6) - (lVar9 >> 0x3f);
          *param_1 = 0;
          param_1[1] = 0;
          param_1[2] = 0;
          if (uVar10 == 0) {
            return param_1;
          }
          if (0x222222222222222 < uVar10) {
            std::_Xlength_error("vector<T> too long");
            pcVar3 = (code *)swi(3);
            plVar5 = (longlong *)(*pcVar3)();
            return plVar5;
          }
          pvVar6 = operator_new(uVar10 * 0x78);
          if (pvVar6 != (void *)0x0) {
            *param_1 = (longlong)pvVar6;
            param_1[1] = (longlong)pvVar6;
            param_1[2] = (longlong)(uVar10 * 0x78 + (longlong)pvVar6);
            lVar9 = FUN_18003ab30(*param_2,param_2[1],pvVar6);
            param_1[1] = lVar9;
            return param_1;
          }
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        lVar8 = uVar10 * 0x78 + lVar9;
        FUN_180037e00(lVar9,lVar8,lVar2);
        lVar9 = FUN_18003ab30(lVar8,param_2[1],param_1[1]);
      }
      else {
        puVar4 = (undefined8 *)FUN_180037e00(lVar9,lVar8,lVar2);
        puVar1 = (undefined8 *)param_1[1];
        for (; puVar4 != puVar1; puVar4 = puVar4 + 0xf) {
          (**(code **)*puVar4)(puVar4,0);
        }
        lVar9 = SUB168(SEXT816(-0x7777777777777777) * SEXT816(param_2[1] - *param_2),8) +
                (param_2[1] - *param_2);
        lVar9 = ((lVar9 >> 6) - (lVar9 >> 0x3f)) * 0x78 + *param_1;
      }
    }
    param_1[1] = lVar9;
  }
  return param_1;
}

