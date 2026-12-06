
/* WARNING: Instruction at (ram,0x0001800ff23d) overlaps instruction at (ram,0x0001800ff23a)
    */

void FUN_1800ff190(undefined8 param_1,undefined8 param_2,ulonglong param_3)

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
  ulonglong uVar14;
  char *pcVar15;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R14;
  
  uVar14 = func_0x0001801194af();
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar14;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = unaff_RSI;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = SUB168(auVar4 * auVar9,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = unaff_RSI;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = SUB168(auVar5 * auVar10,0);
  auVar11._8_8_ = 0;
  auVar11._0_8_ = unaff_RSI;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = SUB168(auVar6 * auVar11,8);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168((auVar6 * auVar11) / auVar1,0);
  auVar12._8_8_ = 0;
  auVar12._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar7 * auVar12,8);
  auVar8._8_8_ = 0;
  auVar8._0_8_ = SUB168((auVar7 * auVar12) / auVar2,0);
  auVar13._8_8_ = 0;
  auVar13._0_8_ = unaff_RSI;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar8 * auVar13,8);
  pcVar15 = (char *)(SUB168((auVar8 * auVar13) / auVar3,0) * unaff_RSI * unaff_RSI);
  *pcVar15 = *pcVar15 + (char)pcVar15;
  while( true ) {
    uVar14 = (ulonglong)pcVar15 & 0xffffffff;
    *(ulonglong *)(unaff_RBP + 0x158) = uVar14;
    *(int *)(unaff_RBP + 0x154) = (int)pcVar15;
    *(ulonglong *)(unaff_RBP + 0x148) = uVar14 - 0x1d;
    if (uVar14 < 0x1d || uVar14 - 0x1d == 0) break;
    pcVar15 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x170);
  }
                    /* WARNING: Could not recover jumptable at 0x0001800ff27d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18010055c + *(int *)(&UNK_18010055c + *(longlong *)(unaff_RBP + 0x158) * 4)))
            (*(longlong *)(unaff_RBP + 0x158),
             &UNK_18010055c + *(int *)(&UNK_18010055c + *(longlong *)(unaff_RBP + 0x158) * 4),
             ~param_3,unaff_R14);
  return;
}

