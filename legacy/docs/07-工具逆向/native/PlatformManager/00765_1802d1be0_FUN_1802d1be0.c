
undefined8 FUN_1802d1be0(int param_1,undefined8 param_2,ulonglong param_3,undefined8 param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  ulonglong uVar3;
  undefined8 uVar4;
  uint *unaff_RBP;
  ulonglong unaff_RSI;
  uint uVar5;
  undefined4 uVar6;
  longlong in_R10;
  longlong in_R11;
  undefined1 in_ZF;
  
  uVar6 = (undefined4)((ulonglong)param_4 >> 0x20);
  uVar5 = (uint)param_4;
  uVar3 = func_0x000180392704();
  if ((bool)in_ZF) {
    *unaff_RBP = uVar5;
    *(ulonglong *)(*(longlong *)(unaff_RBP + 10) + -0x231f) = ~param_3;
  }
  else {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = uVar3;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = unaff_RSI;
    if (in_R10 != *(longlong *)(in_R11 + 0x1b)) {
      return SUB168(auVar1 * auVar2,0);
    }
    *(ulonglong *)(SUB168(auVar1 * auVar2,8) + (ulonglong)(param_1 - 0x174a)) =
         CONCAT44(uVar6,uVar5);
  }
  do {
    uVar3 = (ulonglong)*unaff_RBP;
    *(ulonglong *)(unaff_RBP + -4) = uVar3;
    unaff_RBP[-5] = *unaff_RBP;
    *(ulonglong *)(unaff_RBP + -8) = uVar3 - 8;
  } while (7 < uVar3 && uVar3 - 8 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802d1c84. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar4 = (*(code *)(&UNK_1802d2148 + *(int *)(&UNK_1802d2148 + *(longlong *)(unaff_RBP + -4) * 4)))
                    (*(longlong *)(unaff_RBP + -4),
                     &UNK_1802d2148 + *(int *)(&UNK_1802d2148 + *(longlong *)(unaff_RBP + -4) * 4));
  return uVar4;
}

