
/* WARNING: Instruction at (ram,0x000180510b45) overlaps instruction at (ram,0x000180510b42)
    */

void FUN_180510a90(undefined8 param_1,ulonglong param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  undefined8 uVar12;
  char *pcVar13;
  ulonglong uVar14;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R12;
  
  uVar12 = func_0x000180569e98(param_1);
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar6._8_8_ = param_2;
  auVar6._0_8_ = uVar12;
  uVar14 = SUB168(auVar6 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar14;
  auVar7._8_8_ = uVar14;
  auVar7._0_8_ = SUB168(auVar6 / auVar1,0);
  uVar14 = SUB168(auVar7 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar14;
  auVar8._8_8_ = uVar14;
  auVar8._0_8_ = SUB168(auVar7 / auVar2,0);
  uVar14 = SUB168(auVar8 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar14;
  auVar9._8_8_ = uVar14;
  auVar9._0_8_ = SUB168(auVar8 / auVar3,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = SUB168(auVar9 / auVar4,0) * unaff_RSI;
  auVar11._8_8_ = 0;
  auVar11._0_8_ = unaff_RSI;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = SUB168(auVar10 * auVar11,8);
  auVar5 = (auVar10 * auVar11) / auVar5;
  pcVar13 = auVar5._0_8_;
  *pcVar13 = *pcVar13 + auVar5[0];
  while( true ) {
    uVar14 = (ulonglong)pcVar13 & 0xffffffff;
    *(ulonglong *)(unaff_RBP + 0x1d0) = uVar14;
    *(int *)(unaff_RBP + 0x1cc) = (int)pcVar13;
    *(ulonglong *)(unaff_RBP + 0x1c0) = uVar14 - 0x30;
    if (uVar14 < 0x30 || uVar14 - 0x30 == 0) break;
    pcVar13 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x1f0);
  }
                    /* WARNING: Could not recover jumptable at 0x000180510b85. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1805124e4 + *(int *)(&UNK_1805124e4 + *(longlong *)(unaff_RBP + 0x1d0) * 4)))
            (*(longlong *)(unaff_RBP + 0x1d0),
             &UNK_1805124e4 + *(int *)(&UNK_1805124e4 + *(longlong *)(unaff_RBP + 0x1d0) * 4),
             ~param_3,unaff_R12);
  return;
}

