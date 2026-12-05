
void FUN_1803eb940(undefined8 param_1,ulonglong param_2,ulonglong param_3)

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
  undefined8 uVar28;
  ulonglong uVar29;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R12;
  
  uVar28 = func_0x000180462319();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar10._8_8_ = param_2;
  auVar10._0_8_ = uVar28;
  uVar29 = SUB168(auVar10 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar29;
  auVar11._8_8_ = uVar29;
  auVar11._0_8_ = SUB168(auVar10 / auVar1,0);
  uVar29 = SUB168(auVar11 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar29;
  auVar12._8_8_ = uVar29;
  auVar12._0_8_ = SUB168(auVar11 / auVar2,0);
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar12 / auVar3,0);
  auVar21._8_8_ = 0;
  auVar21._0_8_ = unaff_RSI;
  auVar14 = auVar14 * auVar21;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = auVar14._8_8_;
  uVar29 = SUB168(auVar14 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar29;
  auVar13._8_8_ = uVar29;
  auVar13._0_8_ = SUB168(auVar14 / auVar4,0);
  auVar15._8_8_ = 0;
  auVar15._0_8_ = SUB168(auVar13 / auVar5,0);
  auVar22._8_8_ = 0;
  auVar22._0_8_ = unaff_RSI;
  auVar16._8_8_ = 0;
  auVar16._0_8_ = SUB168(auVar15 * auVar22,0);
  auVar23._8_8_ = 0;
  auVar23._0_8_ = unaff_RSI;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = SUB168(auVar16 * auVar23,8);
  auVar17._8_8_ = 0;
  auVar17._0_8_ = SUB168((auVar16 * auVar23) / auVar6,0);
  auVar24._8_8_ = 0;
  auVar24._0_8_ = unaff_RSI;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168(auVar17 * auVar24,8);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = SUB168((auVar17 * auVar24) / auVar7,0);
  auVar25._8_8_ = 0;
  auVar25._0_8_ = unaff_RSI;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = SUB168(auVar18 * auVar25,8);
  auVar19._8_8_ = 0;
  auVar19._0_8_ = SUB168((auVar18 * auVar25) / auVar8,0);
  auVar26._8_8_ = 0;
  auVar26._0_8_ = unaff_RSI;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = SUB168(auVar19 * auVar26,8);
  auVar20._8_8_ = 0;
  auVar20._0_8_ = SUB168((auVar19 * auVar26) / auVar9,0);
  auVar27._8_8_ = 0;
  auVar27._0_8_ = unaff_RSI;
  do {
    uVar29 = (ulonglong)*(uint *)(unaff_RBP + 0x5e0);
    *(ulonglong *)(unaff_RBP + 0x5a8) = uVar29;
    *(uint *)(unaff_RBP + 0x5a4) = *(uint *)(unaff_RBP + 0x5e0);
    *(ulonglong *)(unaff_RBP + 0x598) = uVar29 - 0x62;
  } while (0x61 < uVar29 && uVar29 - 0x62 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803ebb13. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803f02c4 + *(int *)(&UNK_1803f02c4 + *(longlong *)(unaff_RBP + 0x5a8) * 4)))
            (*(longlong *)(unaff_RBP + 0x5a8),
             &UNK_1803f02c4 + *(int *)(&UNK_1803f02c4 + *(longlong *)(unaff_RBP + 0x5a8) * 4),
             ~param_3,unaff_R12,SUB168(auVar20 * auVar27,0));
  return;
}

