
void FUN_18027af40(undefined8 param_1,ulonglong param_2,undefined8 param_3)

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
  undefined8 uVar20;
  ulonglong uVar21;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar20 = func_0x00018033fae7();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar9._8_8_ = param_2;
  auVar9._0_8_ = uVar20;
  auVar14._8_8_ = 0;
  auVar14._0_8_ = SUB168(auVar9 / auVar1,0);
  auVar17._8_8_ = 0;
  auVar17._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar14 * auVar17,8);
  auVar15._8_8_ = 0;
  auVar15._0_8_ = SUB168((auVar14 * auVar17) / auVar2,0);
  auVar18._8_8_ = 0;
  auVar18._0_8_ = unaff_RSI;
  auVar15 = auVar15 * auVar18;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = auVar15._8_8_;
  uVar21 = SUB168(auVar15 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar21;
  auVar10._8_8_ = uVar21;
  auVar10._0_8_ = SUB168(auVar15 / auVar3,0);
  uVar21 = SUB168(auVar10 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar21;
  auVar11._8_8_ = uVar21;
  auVar11._0_8_ = SUB168(auVar10 / auVar4,0);
  uVar21 = SUB168(auVar11 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar21;
  auVar12._8_8_ = uVar21;
  auVar12._0_8_ = SUB168(auVar11 / auVar5,0);
  uVar21 = SUB168(auVar12 % auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = uVar21;
  auVar13._8_8_ = uVar21;
  auVar13._0_8_ = SUB168(auVar12 / auVar6,0);
  auVar16._8_8_ = 0;
  auVar16._0_8_ = SUB168(auVar13 / auVar7,0);
  auVar19._8_8_ = 0;
  auVar19._0_8_ = unaff_RSI;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = SUB168(auVar16 * auVar19,8);
  do {
    uVar21 = (ulonglong)*(uint *)(unaff_RBP + 0x350);
    *(ulonglong *)(unaff_RBP + 800) = uVar21;
    *(uint *)(unaff_RBP + 0x31c) = *(uint *)(unaff_RBP + 0x350);
    *(ulonglong *)(unaff_RBP + 0x310) = uVar21 - 0x4b;
  } while (0x4a < uVar21 && uVar21 - 0x4b != 0);
                    /* WARNING: Could not recover jumptable at 0x00018027b0c5. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18027ddd4 + *(int *)(&UNK_18027ddd4 + *(longlong *)(unaff_RBP + 800) * 4)))
            (*(longlong *)(unaff_RBP + 800),
             &UNK_18027ddd4 + *(int *)(&UNK_18027ddd4 + *(longlong *)(unaff_RBP + 800) * 4),param_3,
             SUB168((auVar16 * auVar19) / auVar8,0) * unaff_RSI * unaff_RSI);
  return;
}

