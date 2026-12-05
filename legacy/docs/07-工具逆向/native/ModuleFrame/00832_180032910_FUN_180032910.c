
longlong * FUN_180032910(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  code *pcVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong *plVar6;
  void *pvVar7;
  longlong lVar8;
  
  if (param_1 != param_2) {
    lVar5 = *param_2;
    lVar8 = param_2[1];
    if (lVar5 == lVar8) {
      FUN_180035690(param_1,*param_1,param_1[1]);
      lVar5 = *param_1;
    }
    else {
      uVar3 = (lVar8 - lVar5) / 0x38;
      lVar1 = *param_1;
      uVar4 = (param_1[1] - lVar1) / 0x38;
      if (uVar4 < uVar3) {
        if ((ulonglong)((param_1[2] - lVar1) / 0x38) < uVar3) {
          if (lVar1 != 0) {
            FUN_180035690(param_1[2] - lVar1,lVar1,param_1[1]);
            operator_delete((void *)*param_1);
          }
          uVar3 = (param_2[1] - *param_2) / 0x38;
          *param_1 = 0;
          param_1[1] = 0;
          param_1[2] = 0;
          if (uVar3 == 0) {
            return param_1;
          }
          if (0x492492492492492 < uVar3) {
            std::_Xlength_error("vector<T> too long");
            pcVar2 = (code *)swi(3);
            plVar6 = (longlong *)(*pcVar2)();
            return plVar6;
          }
          pvVar7 = operator_new(uVar3 * 0x38);
          if (pvVar7 != (void *)0x0) {
            *param_1 = (longlong)pvVar7;
            param_1[1] = (longlong)pvVar7;
            param_1[2] = (longlong)(uVar3 * 0x38 + (longlong)pvVar7);
            lVar5 = FUN_18003aab0(*param_2,param_2[1],pvVar7);
            param_1[1] = lVar5;
            return param_1;
          }
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        lVar8 = uVar4 * 0x38 + lVar5;
        FUN_1800379a0(lVar5,lVar8,lVar1);
        lVar5 = FUN_18003aab0(lVar8,param_2[1],param_1[1]);
      }
      else {
        FUN_1800379a0(lVar5,lVar8,lVar1);
        FUN_180035690();
        lVar5 = ((param_2[1] - *param_2) / 0x38) * 0x38 + *param_1;
      }
    }
    param_1[1] = lVar5;
  }
  return param_1;
}

