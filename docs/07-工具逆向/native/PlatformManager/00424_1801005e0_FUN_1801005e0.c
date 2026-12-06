
/* WARNING: Control flow encountered bad instruction data */

void FUN_1801005e0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  char *pcVar7;
  undefined8 uVar8;
  longlong lVar9;
  ulonglong uVar10;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  ulonglong unaff_RBP;
  ulonglong uVar11;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  ulonglong uVar12;
  longlong lVar13;
  longlong in_R11;
  longlong unaff_R13;
  longlong unaff_R14;
  undefined8 uStack_50;
  longlong lStack_48;
  undefined *puStack_40;
  char *pcStack_38;
  
  func_0x00018011ca5b();
  lVar9 = 0x37d2;
  pcVar7 = (char *)func_0x000180100466();
  uVar12 = ~param_3;
  uVar11 = unaff_RBP & 0x36f6;
  lVar13 = unaff_R14 - *(longlong *)(in_R11 + 0x1b);
  *(undefined1 **)(uVar11 + 0x15) = &stack0xffffffffffffffe8;
  *(undefined1 **)(uVar11 + 0x15) = &stack0xffffffffffffffe8;
  uVar10 = *(ulonglong *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
  if (unaff_RDI == 0) {
    uVar12 = (ulonglong)pcVar7 & 0xffffffffffffff00;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = uVar10;
    auVar3._8_8_ = uVar10;
    auVar3._0_8_ = pcVar7;
    uVar10 = SUB168(auVar3 % auVar1,0);
    puStack_40 = &UNK_180100693;
    pcStack_38 = pcVar7;
    uVar8 = func_0x000180100813(0x43d2,uVar10,param_3,unaff_R13 + 0x20de);
    *(char ***)(uVar11 + 0x15) = &pcStack_38;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = uVar10;
    auVar4._8_8_ = uVar10;
    auVar4._0_8_ = uVar8;
    puStack_40 = SUB168(auVar4 / auVar2,0);
    lVar9 = *(longlong *)(uVar12 + 0x1b);
    uVar12 = ~param_3;
    auVar5._8_8_ = 0;
    auVar5._0_8_ = puStack_40;
    auVar6._8_8_ = 0;
    auVar6._0_8_ = unaff_RSI;
    uStack_50 = SUB168(auVar5 * auVar6,0);
    *(longlong **)(uVar11 + 0x15) = &lStack_48;
    if (lVar13 != lVar9) {
      if ((SUB168(auVar5 * auVar6,8) != 0) == lVar13 - lVar9 < 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
        halt_baddata();
      }
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    *(longlong **)(uVar11 + 0x15) = &lStack_48;
    *(undefined8 **)(uVar11 - 0x3cffffeb) = &uStack_50;
    lStack_48 = unaff_R13 + 0x20de;
  }
  else {
    cRam00000001ea320921 = cRam00000001ea320921 + (char)((ulonglong)(lVar9 + -1) >> 8);
    *(int *)(uVar11 + 0x280) =
         (int)CONCAT71((int7)((ulonglong)pcVar7 >> 8),(char)pcVar7 + *pcVar7) + 0x6a2201a5;
    *(ulonglong *)(uVar11 + 0x3b0) = (uVar10 - (lVar9 + -1)) + 0x6f6f;
  }
  do {
    uVar10 = (ulonglong)*(uint *)(uVar11 + 0x280);
    *(ulonglong *)(uVar11 + 0x260) = uVar10;
    *(uint *)(uVar11 + 0x25c) = *(uint *)(uVar11 + 0x280);
    *(ulonglong *)(uVar11 + 0x250) = uVar10 - 0x37;
  } while (0x36 < uVar10 && uVar10 - 0x37 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180100721. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180102804 + *(int *)(&UNK_180102804 + *(longlong *)(uVar11 + 0x260) * 4)))
            (*(longlong *)(uVar11 + 0x260),
             &UNK_180102804 + *(int *)(&UNK_180102804 + *(longlong *)(uVar11 + 0x260) * 4),uVar12);
  return;
}

