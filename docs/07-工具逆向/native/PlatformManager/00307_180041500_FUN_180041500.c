
/* WARNING: Instruction at (ram,0x000180041569) overlaps instruction at (ram,0x000180041566)
    */

void FUN_180041500(longlong param_1,ulonglong param_2,ulonglong param_3)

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
  undefined1 auVar12 [16];
  undefined8 uVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  uint uVar16;
  ulonglong uVar17;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  bool bVar18;
  bool bVar19;
  
  uVar13 = func_0x00018006ed5e();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar5._8_8_ = param_2;
  auVar5._0_8_ = uVar13;
  param_3 = ~param_3;
  param_1 = param_1 + -2;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168(auVar5 / auVar2,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = unaff_RSI;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = SUB168(auVar7 * auVar10,0);
  auVar11._8_8_ = 0;
  auVar11._0_8_ = unaff_RSI;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar8 * auVar11,8);
  func_0x000180041474(param_1,SUB168((auVar8 * auVar11) % auVar3,0),param_3);
  uVar14 = func_0x00018004161c();
  auVar9._8_8_ = 0;
  auVar9._0_8_ = uVar14;
  auVar12._8_8_ = 0;
  auVar12._0_8_ = unaff_RSI;
  uVar14 = SUB168(auVar9 * auVar12,8);
  uVar13 = func_0x0001800415ce();
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar14;
  auVar6._8_8_ = uVar14;
  auVar6._0_8_ = uVar13;
  uVar13 = SUB168(auVar6 % auVar4,0);
  uVar14 = param_1 - 2;
                    /* WARNING: Call to offcut address within same function */
  uVar15 = func_0x000180041586(uVar14,uVar13,~param_3);
  puVar1 = (uint *)(uVar14 - 0x3576b738);
  *puVar1 = *puVar1 >> 8 | *puVar1 << 0x18;
  bVar18 = (uint)uVar13 < 10;
  uVar16 = (uint)uVar13 - 10;
  uVar17 = (ulonglong)uVar16;
  bVar19 = uVar16 == 0;
  while( true ) {
    *(ulonglong *)(unaff_RBP + 0x40) = uVar14;
    *(int *)(unaff_RBP + 0x3c) = (int)uVar15;
    *(ulonglong *)(unaff_RBP + 0x30) = uVar17;
    if (bVar18 || bVar19) break;
    uVar15 = (ulonglong)*(uint *)(unaff_RBP + 0x50);
    bVar18 = uVar15 < 10;
    uVar17 = uVar15 - 10;
    bVar19 = uVar17 == 0;
    uVar14 = uVar15;
  }
                    /* WARNING: Could not recover jumptable at 0x00018004159a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180041b84 + *(int *)(&UNK_180041b84 + *(longlong *)(unaff_RBP + 0x40) * 4)))
            (*(longlong *)(unaff_RBP + 0x40),
             &UNK_180041b84 + *(int *)(&UNK_180041b84 + *(longlong *)(unaff_RBP + 0x40) * 4));
  return;
}

