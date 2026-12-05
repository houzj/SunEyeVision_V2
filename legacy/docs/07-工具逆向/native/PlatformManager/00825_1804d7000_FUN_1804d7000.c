
/* WARNING: Instruction at (ram,0x0001804d7166) overlaps instruction at (ram,0x0001804d7163)
    */

void FUN_1804d7000(undefined8 param_1,ulonglong param_2,undefined8 param_3)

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
  undefined8 uVar19;
  char *pcVar20;
  ulonglong uVar21;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R13;
  
  uVar19 = func_0x00018052cb2d();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar7._8_8_ = param_2;
  auVar7._0_8_ = uVar19;
  auVar11._8_8_ = 0;
  auVar11._0_8_ = SUB168(auVar7 / auVar1,0);
  auVar15._8_8_ = 0;
  auVar15._0_8_ = unaff_RSI;
  auVar11 = auVar11 * auVar15;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = auVar11._8_8_;
  uVar21 = SUB168(auVar11 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar21;
  auVar8._8_8_ = uVar21;
  auVar8._0_8_ = SUB168(auVar11 / auVar2,0);
  auVar12._8_8_ = 0;
  auVar12._0_8_ = SUB168(auVar8 / auVar3,0) * unaff_RSI * unaff_RSI;
  auVar16._8_8_ = 0;
  auVar16._0_8_ = unaff_RSI;
  auVar13._8_8_ = 0;
  auVar13._0_8_ = SUB168(auVar12 * auVar16,0);
  auVar17._8_8_ = 0;
  auVar17._0_8_ = unaff_RSI;
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar13 * auVar17,0);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = unaff_RSI;
  auVar14 = auVar14 * auVar18;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = auVar14._8_8_;
  uVar21 = SUB168(auVar14 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar21;
  auVar9._8_8_ = uVar21;
  auVar9._0_8_ = SUB168(auVar14 / auVar4,0);
  uVar21 = SUB168(auVar9 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar21;
  auVar10._8_8_ = uVar21;
  auVar10._0_8_ = SUB168(auVar9 / auVar5,0);
  pcVar20 = SUB168(auVar10 / auVar6,0);
  *pcVar20 = *pcVar20 + SUB161(auVar10 / auVar6,0);
  while( true ) {
    uVar21 = (ulonglong)pcVar20 & 0xffffffff;
    *(ulonglong *)(unaff_RBP + 0x5c8) = uVar21;
    *(int *)(unaff_RBP + 0x5c4) = (int)pcVar20;
    *(ulonglong *)(unaff_RBP + 0x5b8) = uVar21 - 0x7e;
    if (uVar21 < 0x7e || uVar21 - 0x7e == 0) break;
    pcVar20 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x610);
  }
                    /* WARNING: Could not recover jumptable at 0x0001804d71a6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1804dbdac + *(int *)(&UNK_1804dbdac + *(longlong *)(unaff_RBP + 0x5c8) * 4)))
            (*(longlong *)(unaff_RBP + 0x5c8),
             &UNK_1804dbdac + *(int *)(&UNK_1804dbdac + *(longlong *)(unaff_RBP + 0x5c8) * 4),
             param_3,unaff_R13);
  return;
}

