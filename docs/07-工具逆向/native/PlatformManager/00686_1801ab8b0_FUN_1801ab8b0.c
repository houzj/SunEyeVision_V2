
/* WARNING: Instruction at (ram,0x0001801aba82) overlaps instruction at (ram,0x0001801aba7f)
    */

void FUN_1801ab8b0(undefined8 param_1,ulonglong param_2,undefined8 param_3)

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
  undefined1 auVar36 [16];
  undefined1 auVar37 [16];
  undefined1 auVar38 [16];
  undefined8 uVar39;
  char *pcVar40;
  ulonglong uVar41;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R12;
  
  uVar39 = func_0x0001801eb5d3();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar15._8_8_ = param_2;
  auVar15._0_8_ = uVar39;
  uVar41 = SUB168(auVar15 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar41;
  auVar16._8_8_ = uVar41;
  auVar16._0_8_ = SUB168(auVar15 / auVar1,0);
  uVar41 = SUB168(auVar16 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar41;
  auVar17._8_8_ = uVar41;
  auVar17._0_8_ = SUB168(auVar16 / auVar2,0);
  uVar41 = SUB168(auVar17 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar41;
  auVar18._8_8_ = uVar41;
  auVar18._0_8_ = SUB168(auVar17 / auVar3,0);
  auVar23._8_8_ = 0;
  auVar23._0_8_ = SUB168(auVar18 / auVar4,0);
  auVar31._8_8_ = 0;
  auVar31._0_8_ = unaff_RSI;
  auVar23 = auVar23 * auVar31;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = auVar23._8_8_;
  uVar41 = SUB168(auVar23 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar41;
  auVar19._8_8_ = uVar41;
  auVar19._0_8_ = SUB168(auVar23 / auVar5,0);
  auVar24._8_8_ = 0;
  auVar24._0_8_ = SUB168(auVar19 / auVar6,0);
  auVar32._8_8_ = 0;
  auVar32._0_8_ = unaff_RSI;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168(auVar24 * auVar32,8);
  auVar25._8_8_ = 0;
  auVar25._0_8_ = SUB168((auVar24 * auVar32) / auVar7,0);
  auVar33._8_8_ = 0;
  auVar33._0_8_ = unaff_RSI;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = SUB168(auVar25 * auVar33,8);
  auVar26._8_8_ = 0;
  auVar26._0_8_ = SUB168((auVar25 * auVar33) / auVar8,0);
  auVar34._8_8_ = 0;
  auVar34._0_8_ = unaff_RSI;
  auVar27._8_8_ = 0;
  auVar27._0_8_ = SUB168(auVar26 * auVar34,0);
  auVar35._8_8_ = 0;
  auVar35._0_8_ = unaff_RSI;
  auVar28._8_8_ = 0;
  auVar28._0_8_ = SUB168(auVar27 * auVar35,0);
  auVar36._8_8_ = 0;
  auVar36._0_8_ = unaff_RSI;
  auVar28 = auVar28 * auVar36;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = auVar28._8_8_;
  uVar41 = SUB168(auVar28 % auVar9,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = uVar41;
  auVar20._8_8_ = uVar41;
  auVar20._0_8_ = SUB168(auVar28 / auVar9,0);
  uVar39 = SUB168(auVar20 / auVar10,0);
  uVar41 = SUB168(auVar20 % auVar10,0);
  auVar11._8_8_ = 0;
  auVar11._0_8_ = uVar41;
  auVar21._8_8_ = uVar41;
  auVar21._0_8_ = uVar39;
  auVar29._8_8_ = 0;
  auVar29._0_8_ = SUB168(auVar21 / auVar11,0);
  auVar37._8_8_ = 0;
  auVar37._0_8_ = unaff_RSI;
  auVar29 = auVar29 * auVar37;
  auVar12._8_8_ = 0;
  auVar12._0_8_ = auVar29._8_8_;
  uVar41 = SUB168(auVar29 % auVar12,0);
  auVar13._8_8_ = 0;
  auVar13._0_8_ = uVar41;
  auVar22._8_8_ = uVar41;
  auVar22._0_8_ = SUB168(auVar29 / auVar12,0);
  auVar30._8_8_ = 0;
  auVar30._0_8_ = SUB168(auVar22 / auVar13,0);
  auVar38._8_8_ = 0;
  auVar38._0_8_ = unaff_RSI;
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar30 * auVar38,8);
  auVar14 = (auVar30 * auVar38) / auVar14;
  pcVar40 = auVar14._0_8_;
  *pcVar40 = *pcVar40 + auVar14[0];
  while( true ) {
    uVar41 = (ulonglong)pcVar40 & 0xffffffff;
    *(ulonglong *)(unaff_RBP + 0x590) = uVar41;
    *(int *)(unaff_RBP + 0x58c) = (int)pcVar40;
    *(ulonglong *)(unaff_RBP + 0x580) = uVar41 - 0x77;
    if (uVar41 < 0x77 || uVar41 - 0x77 == 0) break;
    pcVar40 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0x5d0);
  }
                    /* WARNING: Could not recover jumptable at 0x0001801abac2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801b04a4 + *(int *)(&UNK_1801b04a4 + *(longlong *)(unaff_RBP + 0x590) * 4)))
            (*(longlong *)(unaff_RBP + 0x590),
             &UNK_1801b04a4 + *(int *)(&UNK_1801b04a4 + *(longlong *)(unaff_RBP + 0x590) * 4),
             param_3,unaff_R12,uVar39);
  return;
}

