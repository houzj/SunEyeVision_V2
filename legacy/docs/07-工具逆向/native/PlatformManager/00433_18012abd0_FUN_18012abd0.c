
/* WARNING: Instruction at (ram,0x00018012ac07) overlaps instruction at (ram,0x00018012ac04)
    */

void FUN_18012abd0(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  uint *puVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined8 uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  uint uVar11;
  ulonglong uVar12;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R13;
  bool bVar13;
  bool bVar14;
  
  uVar8 = func_0x000180136c1f();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar8;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = SUB168(auVar3 / auVar2,0) * unaff_RSI;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = unaff_RSI;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = SUB168(auVar4 * auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = unaff_RSI;
  uVar9 = SUB168(auVar5 * auVar7,0);
  puVar1 = (uint *)(param_1 + -0x3576b73a);
  *puVar1 = *puVar1 >> 8 | *puVar1 << 0x18;
  uVar11 = SUB164(auVar5 * auVar7,8);
  bVar13 = uVar11 < 0xf;
  uVar11 = uVar11 - 0xf;
  uVar12 = (ulonglong)uVar11;
  bVar14 = uVar11 == 0;
  uVar10 = param_1 - 2;
  while( true ) {
    *(ulonglong *)(unaff_RBP + 0x60) = uVar10;
    *(int *)(unaff_RBP + 0x5c) = (int)uVar9;
    *(ulonglong *)(unaff_RBP + 0x50) = uVar12;
    if (bVar13 || bVar14) break;
    uVar9 = (ulonglong)*(uint *)(unaff_RBP + 0x70);
    bVar13 = uVar9 < 0xf;
    uVar12 = uVar9 - 0xf;
    bVar14 = uVar12 == 0;
    uVar10 = uVar9;
  }
                    /* WARNING: Could not recover jumptable at 0x00018012ac38. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18012b474 + *(int *)(&UNK_18012b474 + *(longlong *)(unaff_RBP + 0x60) * 4)))
            (*(longlong *)(unaff_RBP + 0x60),
             &UNK_18012b474 + *(int *)(&UNK_18012b474 + *(longlong *)(unaff_RBP + 0x60) * 4),
             ~param_3,unaff_R13);
  return;
}

