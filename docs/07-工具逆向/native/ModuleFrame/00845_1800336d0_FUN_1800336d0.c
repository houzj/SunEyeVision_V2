
longlong * FUN_1800336d0(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  code *pcVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  void *pvVar6;
  longlong lVar7;
  longlong lVar8;
  ulonglong uVar9;
  longlong lVar10;
  ulonglong uVar11;
  
  if (param_1 != param_2) {
    lVar4 = *param_2;
    lVar10 = param_2[1];
    if (lVar4 == lVar10) {
      puVar1 = (undefined8 *)param_1[1];
      for (puVar3 = (undefined8 *)*param_1; puVar3 != puVar1; puVar3 = puVar3 + 0x12) {
        (**(code **)*puVar3)(puVar3,0);
      }
      lVar4 = *param_1;
    }
    else {
      lVar8 = (lVar10 - lVar4) / 0x12 + (lVar10 - lVar4 >> 0x3f);
      uVar9 = (lVar8 >> 3) - (lVar8 >> 0x3f);
      lVar8 = *param_1;
      lVar7 = param_1[1] - lVar8;
      lVar7 = lVar7 / 0x12 + (lVar7 >> 0x3f);
      uVar11 = (lVar7 >> 3) - (lVar7 >> 0x3f);
      if (uVar11 < uVar9) {
        if ((ulonglong)((param_1[2] - lVar8) / 0x90) < uVar9) {
          if (lVar8 != 0) {
            FUN_180035a50(param_1[2] - lVar8,lVar8,param_1[1]);
            operator_delete((void *)*param_1);
          }
          uVar9 = (param_2[1] - *param_2) / 0x90;
          *param_1 = 0;
          param_1[1] = 0;
          param_1[2] = 0;
          if (uVar9 == 0) {
            return param_1;
          }
          if (0x1c71c71c71c71c7 < uVar9) {
            std::_Xlength_error("vector<T> too long");
            pcVar2 = (code *)swi(3);
            plVar5 = (longlong *)(*pcVar2)();
            return plVar5;
          }
          pvVar6 = operator_new(uVar9 * 0x90);
          if (pvVar6 != (void *)0x0) {
            *param_1 = (longlong)pvVar6;
            param_1[1] = (longlong)pvVar6;
            param_1[2] = (longlong)(uVar9 * 0x90 + (longlong)pvVar6);
            lVar4 = FUN_18003ac90(*param_2,param_2[1],pvVar6);
            param_1[1] = lVar4;
            return param_1;
          }
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        lVar10 = uVar11 * 0x90 + lVar4;
        FUN_1800380c0(lVar4,lVar10,lVar8);
        lVar4 = FUN_18003ac90(lVar10,param_2[1],param_1[1]);
      }
      else {
        puVar3 = (undefined8 *)FUN_1800380c0(lVar4,lVar10,lVar8);
        puVar1 = (undefined8 *)param_1[1];
        for (; puVar3 != puVar1; puVar3 = puVar3 + 0x12) {
          (**(code **)*puVar3)(puVar3,0);
        }
        lVar4 = ((param_2[1] - *param_2) / 0x90) * 0x90 + *param_1;
      }
    }
    param_1[1] = lVar4;
  }
  return param_1;
}

