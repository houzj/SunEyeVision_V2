
void FUN_180092ec0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  undefined8 unaff_R14;
  
  uVar6 = func_0x0001800b10a2();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar6;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = SUB168(auVar2 * auVar4,8);
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  uVar6 = unaff_RBP & 0x44f6;
  *(BADSPACEBASE **)(uVar6 + 0x15) = register0x00000020;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168((auVar2 * auVar4) / auVar1,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar3 = auVar3 * auVar5;
  if ((*(ulonglong *)(unaff_R13 + 0x391b) & unaff_R12) == 0) {
    *auVar3._0_8_ = *auVar3._0_8_ + auVar3[0];
    *(int *)(uVar6 + 0x120) = auVar3._0_4_ + 0xd;
    *(longlong *)(uVar6 + 0x168) = *(longlong *)~param_3 + 0x1573;
  }
  else {
    uVar6 = unaff_RBP & 0x96;
    func_0x000180092ea2(0x3f31,auVar3._8_8_,(longlong *)~param_3,unaff_R14);
  }
  do {
    uVar7 = (ulonglong)*(uint *)(uVar6 + 0x120);
    *(ulonglong *)(uVar6 + 0x108) = uVar7;
    *(uint *)(uVar6 + 0x104) = *(uint *)(uVar6 + 0x120);
    *(ulonglong *)(uVar6 + 0xf8) = uVar7 - 0x1e;
  } while (0x1d < uVar7 && uVar7 - 0x1e != 0);
                    /* WARNING: Could not recover jumptable at 0x000180092f86. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800941b8 + *(int *)(&UNK_1800941b8 + *(longlong *)(uVar6 + 0x108) * 4)))
            (*(longlong *)(uVar6 + 0x108),
             &UNK_1800941b8 + *(int *)(&UNK_1800941b8 + *(longlong *)(uVar6 + 0x108) * 4));
  return;
}

