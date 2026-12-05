
/* WARNING: Control flow encountered bad instruction data */

void FUN_180034270(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined8 uVar8;
  ulonglong uVar9;
  ulonglong unaff_RBP;
  ulonglong uVar10;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  
  uVar8 = func_0x00018005d65a();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar8;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = SUB168(auVar3 / auVar1,0);
  auVar6._8_8_ = 0;
  auVar6._0_8_ = unaff_RSI;
  if (unaff_RDI != 0) {
    func_0x0001763240f5(param_1 + -1,SUB168(auVar4 * auVar6,8),~param_3);
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  auVar5._8_8_ = 0;
  auVar5._0_8_ = SUB168(auVar4 * auVar6,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = unaff_RSI;
  uVar10 = unaff_RBP & 0x6936;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar5 * auVar7,8);
  func_0x0001800341f8(param_1 + -1,SUB168((auVar5 * auVar7) % auVar2,0));
  func_0x0001800343b5();
  do {
    uVar9 = (ulonglong)*(uint *)(uVar10 + 0x90);
    *(ulonglong *)(uVar10 + 0x80) = uVar9;
    *(uint *)(uVar10 + 0x7c) = *(uint *)(uVar10 + 0x90);
    *(ulonglong *)(uVar10 + 0x70) = uVar9 - 0x11;
  } while (0x10 < uVar9 && uVar9 - 0x11 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018003431b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180034d18 + *(int *)(&UNK_180034d18 + *(longlong *)(uVar10 + 0x80) * 4)))
            (*(longlong *)(uVar10 + 0x80),
             &UNK_180034d18 + *(int *)(&UNK_180034d18 + *(longlong *)(uVar10 + 0x80) * 4));
  return;
}

