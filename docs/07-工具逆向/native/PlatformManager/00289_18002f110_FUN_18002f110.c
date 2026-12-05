
/* WARNING: Instruction at (ram,0x00018002f165) overlaps instruction at (ram,0x00018002f162)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x00018002f30a) */

void FUN_18002f110(ulonglong param_1,ulonglong param_2,undefined8 param_3,longlong param_4)

{
  uint *puVar1;
  undefined8 uVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined8 uVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  longlong unaff_RBX;
  ulonglong *unaff_RBP;
  ulonglong unaff_R14;
  bool bVar9;
  bool bVar10;
  
  uVar5 = func_0x000180056018();
  auVar3._8_8_ = 0;
  auVar3._0_8_ = param_2;
  auVar4._8_8_ = param_2;
  auVar4._0_8_ = uVar5;
  uVar6 = SUB168(auVar4 / auVar3,0);
  LOCK();
  uVar5 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  uVar2 = *(undefined8 *)(unaff_RBX + 0x13);
  puVar1 = (uint *)(param_1 - 0x3576b738);
  *puVar1 = *puVar1 >> 8 | *puVar1 << 0x18;
  uVar7 = (uint)uVar2;
  bVar9 = uVar7 < 9;
  uVar7 = uVar7 - 9;
  uVar8 = (ulonglong)uVar7;
  bVar10 = uVar7 == 0;
  while( true ) {
    unaff_RBP[2] = param_1;
    *(int *)((longlong)unaff_RBP + 0xc) = (int)uVar6;
    *unaff_RBP = uVar8;
    if (bVar9 || bVar10) break;
    uVar6 = (ulonglong)(uint)unaff_RBP[4];
    bVar9 = uVar6 < 9;
    uVar8 = uVar6 - 9;
    bVar10 = uVar8 == 0;
    param_1 = uVar6;
  }
                    /* WARNING: Could not recover jumptable at 0x00018002f196. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002f654 + *(int *)(&UNK_18002f654 + unaff_RBP[2] * 4)))
            (unaff_RBP[2],&UNK_18002f654 + *(int *)(&UNK_18002f654 + unaff_RBP[2] * 4),uVar5,
             unaff_R14 | 0x55fa);
  return;
}

