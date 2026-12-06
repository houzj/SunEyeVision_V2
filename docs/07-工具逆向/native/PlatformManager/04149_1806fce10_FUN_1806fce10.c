
void FUN_1806fce10(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined8 uVar4;
  longlong lVar5;
  ulonglong uVar6;
  longlong lVar7;
  undefined1 auStack_40 [40];
  
  lVar1 = *(longlong *)(param_1 + 0x20);
  uVar2 = *(ulonglong *)(param_1 + 8);
  *(longlong *)(param_1 + 8) = param_2;
  param_2 = param_2 * 8;
  if (*(longlong *)(param_1 + 0x28) == 0) {
    uVar4 = malloc(param_2);
  }
  else {
    uVar4 = FUN_1806f8e70(*(longlong *)(param_1 + 0x28),param_2,param_3,param_4,0);
  }
  func_0x000180746610(uVar4,0,param_2);
  uVar6 = *(ulonglong *)(param_1 + 0x18);
  *(undefined8 *)(param_1 + 0x20) = uVar4;
  *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_1 + 8);
  for (; uVar6 < uVar2; uVar6 = uVar6 + 1) {
    lVar7 = *(longlong *)(lVar1 + uVar6 * 8);
    if (lVar7 != 0) {
      if (lVar7 == *(longlong *)(lVar1 + (uVar6 ^ 1) * 8)) {
        FUN_1806fe490(param_1,lVar1,uVar6);
        uVar6 = uVar6 + 1;
      }
      else {
        do {
          lVar3 = *(longlong *)(lVar7 + 0x18);
          lVar5 = FUN_1806fa5a0(param_1,lVar7);
          FUN_1806fca60(param_1,auStack_40,
                        *(longlong *)(param_1 + 0x10) + lVar5 & *(longlong *)(param_1 + 8) - 1U,
                        lVar7);
          lVar7 = lVar3;
        } while (lVar3 != 0);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x28) == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001806fcf32. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free(lVar1);
    return;
  }
  return;
}

