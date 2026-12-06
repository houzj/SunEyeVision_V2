
void FUN_1804e09e0(undefined8 param_1,ulonglong param_2,ulonglong param_3)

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
  undefined8 uVar21;
  ulonglong uVar22;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R13;
  
  uVar21 = func_0x000180535317();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar6._8_8_ = param_2;
  auVar6._0_8_ = uVar21;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = SUB168(auVar6 / auVar1,0);
  auVar15._8_8_ = 0;
  auVar15._0_8_ = unaff_RSI;
  auVar10._8_8_ = 0;
  auVar10._0_8_ = SUB168(auVar9 * auVar15,0);
  auVar16._8_8_ = 0;
  auVar16._0_8_ = unaff_RSI;
  auVar11._8_8_ = 0;
  auVar11._0_8_ = SUB168(auVar10 * auVar16,0);
  auVar17._8_8_ = 0;
  auVar17._0_8_ = unaff_RSI;
  auVar11 = auVar11 * auVar17;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = auVar11._8_8_;
  uVar22 = SUB168(auVar11 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar22;
  auVar7._8_8_ = uVar22;
  auVar7._0_8_ = SUB168(auVar11 / auVar2,0);
  auVar12._8_8_ = 0;
  auVar12._0_8_ = SUB168(auVar7 / auVar3,0);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = unaff_RSI;
  auVar13._8_8_ = 0;
  auVar13._0_8_ = SUB168(auVar12 * auVar18,0);
  auVar19._8_8_ = 0;
  auVar19._0_8_ = unaff_RSI;
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar13 * auVar19,0);
  auVar20._8_8_ = 0;
  auVar20._0_8_ = unaff_RSI;
  auVar14 = auVar14 * auVar20;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = auVar14._8_8_;
  uVar22 = SUB168(auVar14 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar22;
  auVar8._8_8_ = uVar22;
  auVar8._0_8_ = SUB168(auVar14 / auVar4,0);
  do {
    uVar22 = (ulonglong)*(uint *)(unaff_RBP + 0x520);
    *(ulonglong *)(unaff_RBP + 0x500) = uVar22;
    *(uint *)(unaff_RBP + 0x4fc) = *(uint *)(unaff_RBP + 0x520);
    *(ulonglong *)(unaff_RBP + 0x4f0) = uVar22 - 0x5e;
  } while (0x5d < uVar22 && uVar22 - 0x5e != 0);
                    /* WARNING: Could not recover jumptable at 0x0001804e0b4a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1804e4d5c + *(int *)(&UNK_1804e4d5c + *(longlong *)(unaff_RBP + 0x500) * 4)))
            (*(longlong *)(unaff_RBP + 0x500),
             &UNK_1804e4d5c + *(int *)(&UNK_1804e4d5c + *(longlong *)(unaff_RBP + 0x500) * 4),
             ~param_3,unaff_R13,SUB168(auVar8 / auVar5,0));
  return;
}

