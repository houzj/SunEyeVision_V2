
void FUN_180030c60(undefined8 param_1,ulonglong param_2,undefined8 param_3)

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
  undefined8 uVar25;
  ulonglong uVar26;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar25 = func_0x00018005aa1c();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar8._8_8_ = param_2;
  auVar8._0_8_ = uVar25;
  uVar26 = SUB168(auVar8 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar26;
  auVar9._8_8_ = uVar26;
  auVar9._0_8_ = SUB168(auVar8 / auVar1,0);
  auVar13._8_8_ = 0;
  auVar13._0_8_ = SUB168(auVar9 / auVar2,0);
  auVar19._8_8_ = 0;
  auVar19._0_8_ = unaff_RSI;
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar13 * auVar19,0);
  auVar20._8_8_ = 0;
  auVar20._0_8_ = unaff_RSI;
  auVar15._8_8_ = 0;
  auVar15._0_8_ = SUB168(auVar14 * auVar20,0);
  auVar21._8_8_ = 0;
  auVar21._0_8_ = unaff_RSI;
  auVar16._8_8_ = 0;
  auVar16._0_8_ = SUB168(auVar15 * auVar21,0);
  auVar22._8_8_ = 0;
  auVar22._0_8_ = unaff_RSI;
  auVar17._8_8_ = 0;
  auVar17._0_8_ = SUB168(auVar16 * auVar22,0);
  auVar23._8_8_ = 0;
  auVar23._0_8_ = unaff_RSI;
  auVar17 = auVar17 * auVar23;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = auVar17._8_8_;
  uVar26 = SUB168(auVar17 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar26;
  auVar10._8_8_ = uVar26;
  auVar10._0_8_ = SUB168(auVar17 / auVar3,0);
  uVar26 = SUB168(auVar10 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar26;
  auVar11._8_8_ = uVar26;
  auVar11._0_8_ = SUB168(auVar10 / auVar4,0);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = SUB168(auVar11 / auVar5,0);
  auVar24._8_8_ = 0;
  auVar24._0_8_ = unaff_RSI;
  auVar18 = auVar18 * auVar24;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = auVar18._8_8_;
  uVar26 = SUB168(auVar18 % auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = uVar26;
  auVar12._8_8_ = uVar26;
  auVar12._0_8_ = SUB168(auVar18 / auVar6,0);
  do {
    uVar26 = (ulonglong)*(uint *)(unaff_RBP + 0x1c0);
    *(ulonglong *)(unaff_RBP + 0x1a0) = uVar26;
    *(uint *)(unaff_RBP + 0x19c) = *(uint *)(unaff_RBP + 0x1c0);
    *(ulonglong *)(unaff_RBP + 400) = uVar26 - 0x2b;
  } while (0x2a < uVar26 && uVar26 - 0x2b != 0);
                    /* WARNING: Could not recover jumptable at 0x000180030d42. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180032704 + *(int *)(&UNK_180032704 + *(longlong *)(unaff_RBP + 0x1a0) * 4)))
            (*(longlong *)(unaff_RBP + 0x1a0),
             &UNK_180032704 + *(int *)(&UNK_180032704 + *(longlong *)(unaff_RBP + 0x1a0) * 4),
             param_3,SUB168(auVar12 / auVar7,0),auVar17._0_8_);
  return;
}

