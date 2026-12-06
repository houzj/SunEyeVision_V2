
longlong * FUN_180033390(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  code *pcVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong *plVar8;
  void *pvVar9;
  longlong lVar10;
  
  if (param_1 != param_2) {
    lVar7 = *param_2;
    lVar10 = param_2[1];
    if (lVar7 == lVar10) {
      puVar1 = (undefined8 *)param_1[1];
      for (puVar6 = (undefined8 *)*param_1; puVar6 != puVar1; puVar6 = puVar6 + 0xd) {
        (**(code **)*puVar6)(puVar6,0);
      }
      lVar7 = *param_1;
    }
    else {
      uVar4 = (lVar10 - lVar7) / 0x68;
      lVar2 = *param_1;
      uVar5 = (param_1[1] - lVar2) / 0x68;
      if (uVar5 < uVar4) {
        if ((ulonglong)((param_1[2] - lVar2) / 0x68) < uVar4) {
          if (lVar2 != 0) {
            FUN_180035940(param_1[2] - lVar2,lVar2,param_1[1]);
            operator_delete((void *)*param_1);
          }
          uVar4 = (param_2[1] - *param_2) / 0x68;
          *param_1 = 0;
          param_1[1] = 0;
          param_1[2] = 0;
          if (uVar4 == 0) {
            return param_1;
          }
          if (0x276276276276276 < uVar4) {
            std::_Xlength_error("vector<T> too long");
            pcVar3 = (code *)swi(3);
            plVar8 = (longlong *)(*pcVar3)();
            return plVar8;
          }
          pvVar9 = operator_new(uVar4 * 0x68);
          if (pvVar9 != (void *)0x0) {
            *param_1 = (longlong)pvVar9;
            param_1[1] = (longlong)pvVar9;
            param_1[2] = (longlong)(uVar4 * 0x68 + (longlong)pvVar9);
            lVar7 = FUN_18003ab90(*param_2,param_2[1],pvVar9);
            param_1[1] = lVar7;
            return param_1;
          }
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        lVar10 = uVar5 * 0x68 + lVar7;
        FUN_180037f50(lVar7,lVar10,lVar2);
        lVar7 = FUN_18003ab90(lVar10,param_2[1],param_1[1]);
      }
      else {
        puVar6 = (undefined8 *)FUN_180037f50(lVar7,lVar10,lVar2);
        puVar1 = (undefined8 *)param_1[1];
        for (; puVar6 != puVar1; puVar6 = puVar6 + 0xd) {
          (**(code **)*puVar6)(puVar6,0);
        }
        lVar7 = ((param_2[1] - *param_2) / 0x68) * 0x68 + *param_1;
      }
    }
    param_1[1] = lVar7;
  }
  return param_1;
}

