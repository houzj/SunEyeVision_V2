
longlong * FUN_1800c5aa0(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  longlong *plVar4;
  void *pvVar5;
  ulonglong uVar6;
  longlong lVar7;
  ulonglong uVar8;
  
  if (param_1 != param_2) {
    lVar3 = *param_2;
    lVar7 = param_2[1];
    lVar1 = *param_1;
    if (lVar3 == lVar7) {
      FUN_1800c6000(lVar3,lVar1,param_1[1]);
      lVar3 = *param_1;
    }
    else {
      uVar8 = lVar7 - lVar3 >> 6;
      uVar6 = param_1[1] - lVar1 >> 6;
      if (uVar6 < uVar8) {
        if ((ulonglong)(param_1[2] - lVar1 >> 6) < uVar8) {
          if (lVar1 != 0) {
            FUN_1800c6000(lVar3,lVar1,param_1[1]);
            operator_delete((void *)*param_1);
          }
          uVar6 = param_2[1] - *param_2 >> 6;
          *param_1 = 0;
          param_1[1] = 0;
          param_1[2] = 0;
          if (uVar6 == 0) {
            return param_1;
          }
          if (0x3ffffffffffffff < uVar6) {
            std::_Xlength_error("vector<T> too long");
            pcVar2 = (code *)swi(3);
            plVar4 = (longlong *)(*pcVar2)();
            return plVar4;
          }
          pvVar5 = operator_new(uVar6 * 0x40);
          if (pvVar5 != (void *)0x0) {
            *param_1 = (longlong)pvVar5;
            param_1[1] = (longlong)pvVar5;
            param_1[2] = (longlong)(uVar6 * 0x40 + (longlong)pvVar5);
            lVar3 = FUN_1800c9110(*param_2,param_2[1],pvVar5);
            param_1[1] = lVar3;
            return param_1;
          }
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        lVar7 = uVar6 * 0x40 + lVar3;
        FUN_1800c71c0(lVar3,lVar7,lVar1);
        lVar3 = FUN_1800c9110(lVar7,param_2[1],param_1[1]);
      }
      else {
        FUN_1800c71c0(lVar3,lVar7,lVar1);
        FUN_1800c6000();
        lVar3 = (param_2[1] - *param_2 & 0xffffffffffffffc0U) + *param_1;
      }
    }
    param_1[1] = lVar3;
  }
  return param_1;
}

