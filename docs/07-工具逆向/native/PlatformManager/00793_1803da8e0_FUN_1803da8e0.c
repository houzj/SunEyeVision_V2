
/* WARNING: Instruction at (ram,0x0001803daa19) overlaps instruction at (ram,0x0001803daa16)
    */

void FUN_1803da8e0(undefined8 param_1,ulonglong param_2,ulonglong param_3)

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
  undefined1 auVar20 [16];
  undefined1 auVar21 [16];
  undefined1 auVar22 [16];
  undefined1 auVar23 [16];
  undefined1 auVar24 [16];
  undefined1 auVar25 [16];
  undefined1 auVar26 [16];
  undefined1 auVar27 [16];
  undefined1 auVar28 [16];
  undefined1 auVar29 [16];
  undefined1 auVar30 [16];
  undefined1 auVar31 [16];
  undefined1 auVar32 [16];
  undefined1 auVar33 [16];
  undefined1 auVar34 [16];
  undefined1 auVar35 [16];
  undefined8 uVar36;
  char *pcVar37;
  ulonglong uVar38;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R15;
  
  uVar36 = func_0x0001803eb7dc();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar15._8_8_ = param_2;
  auVar15._0_8_ = uVar36;
  uVar38 = SUB168(auVar15 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar38;
  auVar16._8_8_ = uVar38;
  auVar16._0_8_ = SUB168(auVar15 / auVar1,0);
  auVar24._8_8_ = 0;
  auVar24._0_8_ = SUB168(auVar16 / auVar2,0);
  auVar30._8_8_ = 0;
  auVar30._0_8_ = unaff_RSI;
  auVar25._8_8_ = 0;
  auVar25._0_8_ = SUB168(auVar24 * auVar30,0);
  auVar31._8_8_ = 0;
  auVar31._0_8_ = unaff_RSI;
  auVar25 = auVar25 * auVar31;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = auVar25._8_8_;
  uVar38 = SUB168(auVar25 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar38;
  auVar17._8_8_ = uVar38;
  auVar17._0_8_ = SUB168(auVar25 / auVar3,0);
  uVar38 = SUB168(auVar17 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar38;
  auVar18._8_8_ = uVar38;
  auVar18._0_8_ = SUB168(auVar17 / auVar4,0);
  auVar26._8_8_ = 0;
  auVar26._0_8_ = SUB168(auVar18 / auVar5,0);
  auVar32._8_8_ = 0;
  auVar32._0_8_ = unaff_RSI;
  auVar26 = auVar26 * auVar32;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = auVar26._8_8_;
  uVar38 = SUB168(auVar26 % auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = uVar38;
  auVar19._8_8_ = uVar38;
  auVar19._0_8_ = SUB168(auVar26 / auVar6,0);
  auVar27._8_8_ = 0;
  auVar27._0_8_ = SUB168(auVar19 / auVar7,0);
  auVar33._8_8_ = 0;
  auVar33._0_8_ = unaff_RSI;
  auVar27 = auVar27 * auVar33;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = auVar27._8_8_;
  uVar38 = SUB168(auVar27 % auVar8,0);
  auVar9._8_8_ = 0;
  auVar9._0_8_ = uVar38;
  auVar20._8_8_ = uVar38;
  auVar20._0_8_ = SUB168(auVar27 / auVar8,0);
  uVar38 = SUB168(auVar20 % auVar9,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = uVar38;
  auVar21._8_8_ = uVar38;
  auVar21._0_8_ = SUB168(auVar20 / auVar9,0);
  uVar38 = SUB168(auVar21 % auVar10,0);
  auVar11._8_8_ = 0;
  auVar11._0_8_ = uVar38;
  auVar22._8_8_ = uVar38;
  auVar22._0_8_ = SUB168(auVar21 / auVar10,0);
  auVar28._8_8_ = 0;
  auVar28._0_8_ = SUB168(auVar22 / auVar11,0);
  auVar34._8_8_ = 0;
  auVar34._0_8_ = unaff_RSI;
  auVar12._8_8_ = 0;
  auVar12._0_8_ = SUB168(auVar28 * auVar34,8);
  auVar29._8_8_ = 0;
  auVar29._0_8_ = SUB168((auVar28 * auVar34) / auVar12,0);
  auVar35._8_8_ = 0;
  auVar35._0_8_ = unaff_RSI;
  auVar29 = auVar29 * auVar35;
  auVar13._8_8_ = 0;
  auVar13._0_8_ = auVar29._8_8_;
  uVar38 = SUB168(auVar29 % auVar13,0);
  auVar14._8_8_ = 0;
  auVar14._0_8_ = uVar38;
  auVar23._8_8_ = uVar38;
  auVar23._0_8_ = SUB168(auVar29 / auVar13,0);
  pcVar37 = (char *)(SUB168(auVar23 / auVar14,0) * unaff_RSI);
  *pcVar37 = *pcVar37 + (char)pcVar37;
  while( true ) {
    uVar38 = (ulonglong)pcVar37 & 0xffffffff;
    *(ulonglong *)(unaff_RBP + 0x390) = uVar38;
    *(int *)(unaff_RBP + 0x38c) = (int)pcVar37;
    *(ulonglong *)(unaff_RBP + 0x380) = uVar38 - 0x4a;
    if (uVar38 < 0x4a || uVar38 - 0x4a == 0) break;
    pcVar37 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x3c0);
  }
                    /* WARNING: Could not recover jumptable at 0x0001803daa59. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803dd72c + *(int *)(&UNK_1803dd72c + *(longlong *)(unaff_RBP + 0x390) * 4)))
            (*(longlong *)(unaff_RBP + 0x390),
             &UNK_1803dd72c + *(int *)(&UNK_1803dd72c + *(longlong *)(unaff_RBP + 0x390) * 4),
             ~param_3,unaff_R15);
  return;
}

