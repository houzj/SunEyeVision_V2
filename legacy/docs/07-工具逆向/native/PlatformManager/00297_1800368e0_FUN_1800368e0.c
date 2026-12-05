
/* WARNING: Instruction at (ram,0x000180036980) overlaps instruction at (ram,0x00018003697b)
    */

void FUN_1800368e0(undefined8 param_1,ulonglong param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  uint uVar6;
  longlong lVar7;
  byte *pbVar8;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  longlong unaff_RBP;
  undefined8 uVar9;
  ulonglong uVar10;
  bool bVar11;
  ulonglong in_stack_00000018;
  
  func_0x000180062acd();
  lVar7 = func_0x00018003689d();
  lRam0000000000004ee3 = lRam0000000000004ee3 + lVar7;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = param_2;
  auVar5._8_8_ = param_2;
  auVar5._0_8_ = lVar7;
  auVar5 = auVar5 / auVar4;
  pbVar8 = auVar5._0_8_;
  uVar3 = *(undefined8 *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
  bVar11 = false;
  uVar10 = in_stack_00000018 | 0xdfa;
  if (uVar10 == 0) {
    LOCK();
    UNLOCK();
    uVar9 = uRam0000000000000019;
    uRam0000000000000019 = param_3;
  }
  else {
    bVar11 = CARRY1(*pbVar8,auVar5[0]);
    *pbVar8 = *pbVar8 + auVar5[0];
    uVar9 = param_3;
  }
  uVar6 = (auVar5._0_4_ - *(int *)pbVar8) - (uint)bVar11;
  *(char *)(ulonglong)uVar6 = *(char *)(ulonglong)uVar6 + (char)uVar6;
  LOCK();
  uVar2 = *(undefined8 *)(uVar10 + 0x19);
  *(undefined8 *)(uVar10 + 0x19) = uVar9;
  UNLOCK();
  LOCK();
  uVar9 = *(undefined8 *)(uVar10 + 0x19);
  *(undefined8 *)(uVar10 + 0x19) = uVar2;
  UNLOCK();
  LOCK();
  puVar1 = (undefined8 *)((in_stack_00000018 | 0xdfa) + 0x19);
  uVar2 = *puVar1;
  *puVar1 = uVar9;
  UNLOCK();
                    /* WARNING: Call to offcut address within same function */
  func_0x000180036967(0x4ed1,uVar3,uVar2);
  do {
    uVar10 = (ulonglong)*(uint *)(unaff_RBP + 0x2c0);
    *(ulonglong *)(unaff_RBP + 0x2a8) = uVar10;
    *(uint *)(unaff_RBP + 0x2a4) = *(uint *)(unaff_RBP + 0x2c0);
    *(ulonglong *)(unaff_RBP + 0x298) = uVar10 - 0x2a;
  } while (0x29 < uVar10 && uVar10 - 0x2a != 0);
                    /* WARNING: Could not recover jumptable at 0x000180036a10. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180038794 + *(int *)(&UNK_180038794 + *(longlong *)(unaff_RBP + 0x2a8) * 4)))
            (*(longlong *)(unaff_RBP + 0x2a8),
             &UNK_180038794 + *(int *)(&UNK_180038794 + *(longlong *)(unaff_RBP + 0x2a8) * 4));
  return;
}

