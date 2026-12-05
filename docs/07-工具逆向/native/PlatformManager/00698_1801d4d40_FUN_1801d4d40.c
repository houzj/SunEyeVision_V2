
/* WARNING: Instruction at (ram,0x0001801d4e8a) overlaps instruction at (ram,0x0001801d4e89)
    */

void FUN_1801d4d40(longlong param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  byte *pbVar1;
  byte bVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  int iVar5;
  ulonglong uVar6;
  undefined *puVar7;
  longlong lVar8;
  longlong lVar9;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  uVar6 = func_0x0001801f34bc();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + uVar6;
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar6;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  auVar3 = auVar3 * auVar4;
  lVar9 = auVar3._8_8_;
  if (unaff_RSI == *(ulonglong *)(0x17 - (param_3 + 0x18))) {
    lVar8 = 0x75b2;
    lRam00000000000075c3 = lRam00000000000075c3 + auVar3._0_8_;
    LOCK();
    *(ulonglong *)(param_4 + 0x19) = ~param_3;
    UNLOCK();
    pbVar1 = (byte *)(auVar3._0_8_ + 99);
    bVar2 = *pbVar1;
    *pbVar1 = *pbVar1 + 0xb2;
    puVar7 = (undefined *)CONCAT71(auVar3._1_7_,auVar3[0] + -0x78 + (0x4d < bVar2));
  }
  else {
    iVar5 = FUN_1801d8390();
    *(int *)(unaff_RBP + 0x240) = -(-0x434 - iVar5);
    do {
      uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x230);
      *(ulonglong *)(unaff_RBP + 0x210) = uVar6;
      *(uint *)(unaff_RBP + 0x20c) = *(uint *)(unaff_RBP + 0x230);
      *(ulonglong *)(unaff_RBP + 0x200) = uVar6 - 0x2a;
    } while (0x29 < uVar6 && uVar6 - 0x2a != 0);
    puVar7 = &UNK_1801d6960;
    lVar8 = *(longlong *)(unaff_RBP + 0x210);
    lVar9 = (longlong)*(int *)(&UNK_1801d6960 + lVar8 * 4);
  }
                    /* WARNING: Could not recover jumptable at 0x0001801d4e91. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(puVar7 + lVar9))(lVar8,puVar7 + lVar9);
  return;
}

