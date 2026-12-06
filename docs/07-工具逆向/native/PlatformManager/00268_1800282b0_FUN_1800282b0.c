
/* WARNING: Instruction at (ram,0x000180028318) overlaps instruction at (ram,0x000180028315)
    */

void FUN_1800282b0(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  uint *puVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  ulonglong uVar8;
  undefined8 uVar9;
  ulonglong uVar10;
  uint uVar11;
  ulonglong uVar12;
  ulonglong *unaff_RBP;
  ulonglong unaff_RSI;
  bool bVar13;
  bool bVar14;
  
  func_0x000180046397();
  func_0x00018002820c();
  uVar8 = func_0x0001800283b4();
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar8;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = unaff_RSI;
  uVar8 = SUB168(auVar4 * auVar6,8);
  uVar9 = func_0x000180028366();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar8;
  auVar3._8_8_ = uVar8;
  auVar3._0_8_ = uVar9;
  param_1 = param_1 + -2;
                    /* WARNING: Call to offcut address within same function */
  uVar8 = func_0x00018002831e(param_1,SUB168(auVar3 % auVar2,0),~param_3);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar8;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = unaff_RSI;
  uVar10 = SUB168(auVar5 * auVar7,0);
  puVar1 = (uint *)(param_1 + -0x3576b73b);
  *puVar1 = *puVar1 >> 8 | *puVar1 << 0x18;
  uVar11 = SUB164(auVar5 * auVar7,8);
  bVar13 = uVar11 < 9;
  uVar11 = uVar11 - 9;
  uVar12 = (ulonglong)uVar11;
  bVar14 = uVar11 == 0;
  uVar8 = param_1 - 3;
  while( true ) {
    *unaff_RBP = uVar8;
    *(int *)((longlong)unaff_RBP + -4) = (int)uVar10;
    unaff_RBP[-2] = uVar12;
    if (bVar13 || bVar14) break;
    uVar10 = (ulonglong)(uint)unaff_RBP[2];
    bVar13 = uVar10 < 9;
    uVar12 = uVar10 - 9;
    bVar14 = uVar12 == 0;
    uVar8 = uVar10;
  }
                    /* WARNING: Could not recover jumptable at 0x000180028349. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180028880 + *(int *)(&UNK_180028880 + *unaff_RBP * 4)))
            (*unaff_RBP,&UNK_180028880 + *(int *)(&UNK_180028880 + *unaff_RBP * 4));
  return;
}

