
void FUN_18022e370(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined8 uVar5;
  ulonglong uVar6;
  longlong unaff_RBP;
  
  uVar5 = func_0x000180302639(param_1);
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar5;
  uVar6 = SUB168(auVar3 % auVar1,0);
  param_1 = param_1 + -2;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar6;
  auVar4._8_8_ = uVar6;
  auVar4._0_8_ = SUB168(auVar3 / auVar1,0);
  func_0x00018022e45e(param_1,SUB168(auVar4 % auVar2,0),~param_3);
  func_0x00018022e356(param_1 + -1);
  func_0x00018022e4cb();
  do {
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x1c0);
    *(ulonglong *)(unaff_RBP + 0x1a0) = uVar6;
    *(uint *)(unaff_RBP + 0x19c) = *(uint *)(unaff_RBP + 0x1c0);
    *(ulonglong *)(unaff_RBP + 400) = uVar6 - 0x25;
  } while (0x24 < uVar6 && uVar6 - 0x25 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018022cca8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18022e2d4 + *(int *)(&UNK_18022e2d4 + *(longlong *)(unaff_RBP + 0x1a0) * 4)))
            (*(longlong *)(unaff_RBP + 0x1a0),
             &UNK_18022e2d4 + *(int *)(&UNK_18022e2d4 + *(longlong *)(unaff_RBP + 0x1a0) * 4));
  return;
}

