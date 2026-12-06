
void FUN_1800dbfd0(longlong *param_1,longlong param_2,longlong param_3,longlong param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  code *pcVar3;
  void *pvVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong lVar8;
  
  uVar6 = param_4 - param_3 >> 5;
  if (uVar6 != 0) {
    if ((ulonglong)(param_1[2] - param_1[1] >> 5) < uVar6) {
      lVar8 = param_1[1] - *param_1 >> 5;
      if (0x7ffffffffffffffU - lVar8 < uVar6) {
        std::_Xlength_error("vector<T> too long");
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      uVar1 = lVar8 + uVar6;
      uVar7 = param_1[2] - *param_1 >> 5;
      if (0x7ffffffffffffff - (uVar7 >> 1) < uVar7) {
        uVar7 = 0;
      }
      else {
        uVar7 = uVar7 + (uVar7 >> 1);
      }
      pvVar4 = (void *)0x0;
      if (uVar7 < uVar1) {
        uVar7 = uVar1;
      }
      if ((uVar7 != 0) &&
         ((0x7ffffffffffffff < uVar7 || (pvVar4 = operator_new(uVar7 << 5), pvVar4 == (void *)0x0)))
         ) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      uVar5 = FUN_18003e900(*param_1,param_2,pvVar4);
      uVar5 = FUN_1800dc450(param_3,param_4,uVar5);
      FUN_18003e900(param_2,param_1[1],uVar5);
      lVar8 = param_1[1];
      lVar2 = *param_1;
      if (lVar2 != 0) {
        FUN_18003e6f0();
        operator_delete((void *)*param_1);
      }
      param_1[2] = (longlong)(uVar7 * 0x20 + (longlong)pvVar4);
      param_1[1] = (longlong)((uVar6 + (lVar8 - lVar2 >> 5)) * 0x20 + (longlong)pvVar4);
      *param_1 = (longlong)pvVar4;
    }
    else {
      FUN_1800dc450(param_3,param_4);
      lVar8 = param_1[1];
      if ((param_2 != lVar8) && (lVar8 != uVar6 * 0x20 + lVar8)) {
        FUN_1800dc330();
      }
      param_1[1] = param_1[1] + uVar6 * 0x20;
    }
  }
  return;
}

