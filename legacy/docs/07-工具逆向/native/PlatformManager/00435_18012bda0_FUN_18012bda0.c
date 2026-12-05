
/* WARNING: Instruction at (ram,0x00018012bdfa) overlaps instruction at (ram,0x00018012bdf7)
    */

void FUN_18012bda0(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  uint *puVar1;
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
  ulonglong uVar13;
  uint uVar14;
  ulonglong uVar15;
  ulonglong uVar16;
  longlong unaff_RBP;
  undefined8 unaff_R14;
  bool bVar17;
  bool bVar18;
  
  uVar12 = func_0x00018013b4d8();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar7._8_8_ = param_2;
  auVar7._0_8_ = uVar12;
  uVar15 = SUB168(auVar7 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar15;
  auVar8._8_8_ = uVar15;
  auVar8._0_8_ = SUB168(auVar7 / auVar2,0);
  uVar15 = SUB168(auVar8 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar15;
  auVar9._8_8_ = uVar15;
  auVar9._0_8_ = SUB168(auVar8 / auVar3,0);
  uVar15 = SUB168(auVar9 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar15;
  auVar10._8_8_ = uVar15;
  auVar10._0_8_ = SUB168(auVar9 / auVar4,0);
  uVar15 = SUB168(auVar10 % auVar5,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar15;
  auVar11._8_8_ = uVar15;
  auVar11._0_8_ = SUB168(auVar10 / auVar5,0);
  uVar13 = SUB168(auVar11 / auVar6,0);
  puVar1 = (uint *)(param_1 + -0x3576b73d);
  *puVar1 = *puVar1 >> 8 | *puVar1 << 0x18;
  uVar14 = SUB164(auVar11 % auVar6,0);
  bVar17 = uVar14 < 0xd;
  uVar14 = uVar14 - 0xd;
  uVar16 = (ulonglong)uVar14;
  bVar18 = uVar14 == 0;
  uVar15 = param_1 - 5;
  while( true ) {
    *(ulonglong *)(unaff_RBP + 0x18) = uVar15;
    *(int *)(unaff_RBP + 0x14) = (int)uVar13;
    *(ulonglong *)(unaff_RBP + 8) = uVar16;
    if (bVar17 || bVar18) break;
    uVar13 = (ulonglong)*(uint *)(unaff_RBP + 0x30);
    bVar17 = uVar13 < 0xd;
    uVar16 = uVar13 - 0xd;
    bVar18 = uVar16 == 0;
    uVar15 = uVar13;
  }
                    /* WARNING: Could not recover jumptable at 0x00018012be2b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18012c41c + *(int *)(&UNK_18012c41c + *(longlong *)(unaff_RBP + 0x18) * 4)))
            (*(longlong *)(unaff_RBP + 0x18),
             &UNK_18012c41c + *(int *)(&UNK_18012c41c + *(longlong *)(unaff_RBP + 0x18) * 4),
             ~param_3,unaff_R14);
  return;
}

