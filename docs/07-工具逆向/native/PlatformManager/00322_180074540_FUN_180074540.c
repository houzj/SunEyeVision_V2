
/* WARNING: Instruction at (ram,0x0001800745f6) overlaps instruction at (ram,0x0001800745f3)
    */

void FUN_180074540(undefined8 param_1,undefined8 param_2,ulonglong param_3)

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
  undefined1 auVar12 [16];
  undefined1 auVar13 [16];
  undefined1 auVar14 [16];
  undefined1 auVar15 [16];
  undefined1 auVar16 [16];
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  ulonglong uVar20;
  char *pcVar21;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R13;
  
  uVar20 = func_0x00018007dbba();
  auVar12._8_8_ = 0;
  auVar12._0_8_ = uVar20;
  auVar16._8_8_ = 0;
  auVar16._0_8_ = unaff_RSI;
  auVar12 = auVar12 * auVar16;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = auVar12._8_8_;
  uVar20 = SUB168(auVar12 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar20;
  auVar8._8_8_ = uVar20;
  auVar8._0_8_ = SUB168(auVar12 / auVar1,0);
  auVar13._8_8_ = 0;
  auVar13._0_8_ = SUB168(auVar8 / auVar2,0);
  auVar17._8_8_ = 0;
  auVar17._0_8_ = unaff_RSI;
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar13 * auVar17,0);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = unaff_RSI;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar14 * auVar18,8);
  auVar15._8_8_ = 0;
  auVar15._0_8_ = SUB168((auVar14 * auVar18) / auVar3,0);
  auVar19._8_8_ = 0;
  auVar19._0_8_ = unaff_RSI;
  auVar15 = auVar15 * auVar19;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = auVar15._8_8_;
  uVar20 = SUB168(auVar15 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar20;
  auVar9._8_8_ = uVar20;
  auVar9._0_8_ = SUB168(auVar15 / auVar4,0);
  uVar20 = SUB168(auVar9 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar20;
  auVar10._8_8_ = uVar20;
  auVar10._0_8_ = SUB168(auVar9 / auVar5,0);
  uVar20 = SUB168(auVar10 % auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = uVar20;
  auVar11._8_8_ = uVar20;
  auVar11._0_8_ = SUB168(auVar10 / auVar6,0);
  pcVar21 = SUB168(auVar11 / auVar7,0);
  *pcVar21 = *pcVar21 + SUB161(auVar11 / auVar7,0);
  while( true ) {
    uVar20 = (ulonglong)pcVar21 & 0xffffffff;
    *(ulonglong *)(unaff_RBP + 0x210) = uVar20;
    *(int *)(unaff_RBP + 0x20c) = (int)pcVar21;
    *(ulonglong *)(unaff_RBP + 0x200) = uVar20 - 0x22;
    if (uVar20 < 0x22 || uVar20 - 0x22 == 0) break;
    pcVar21 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x220);
  }
                    /* WARNING: Could not recover jumptable at 0x000180074636. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180075e34 + *(int *)(&UNK_180075e34 + *(longlong *)(unaff_RBP + 0x210) * 4)))
            (*(longlong *)(unaff_RBP + 0x210),
             &UNK_180075e34 + *(int *)(&UNK_180075e34 + *(longlong *)(unaff_RBP + 0x210) * 4),
             ~param_3,unaff_R13);
  return;
}

