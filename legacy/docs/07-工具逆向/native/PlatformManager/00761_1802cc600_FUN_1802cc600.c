
/* WARNING: Control flow encountered bad instruction data */

void FUN_1802cc600(undefined8 param_1,ulonglong param_2,ulonglong param_3,longlong param_4)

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
  undefined8 uVar10;
  longlong lVar11;
  longlong lVar12;
  ulonglong uVar13;
  code *unaff_RBP;
  ulonglong unaff_RSI;
  longlong in_R10;
  ulonglong in_R11;
  ulonglong unaff_R12;
  longlong unaff_R13;
  
  uVar10 = func_0x00018038da83();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar5._8_8_ = param_2;
  auVar5._0_8_ = uVar10;
  uVar13 = SUB168(auVar5 % auVar1,0);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar13;
  auVar6._8_8_ = uVar13;
  auVar6._0_8_ = SUB168(auVar5 / auVar1,0);
  uVar13 = SUB168(auVar6 % auVar2,0);
  lVar12 = 0x2392;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar13;
  auVar7._8_8_ = uVar13;
  auVar7._0_8_ = SUB168(auVar6 / auVar2,0);
  lVar11 = *(longlong *)((in_R11 & 0xffffffffffffff00) + 0x1b);
  auVar8._8_8_ = 0;
  auVar8._0_8_ = SUB168(auVar7 / auVar3,0);
  auVar9._8_8_ = 0;
  auVar9._0_8_ = unaff_RSI;
  auVar8 = auVar8 * auVar9;
  LOCK();
  uVar13 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  if (in_R10 != lVar11) {
    in(0xff);
    (*unaff_RBP)(0x2392,auVar8._8_8_,uVar13);
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) == 0) {
    uVar13 = (ulonglong)unaff_RBP & 0x7916;
    *(undefined1 **)(uVar13 + 0x15) = &stack0xffffffffffffffe8;
    lRam00000000000023a3 = lRam00000000000023a3 + auVar8._0_8_;
    auVar4._8_8_ = 0;
    auVar4._0_8_ = auVar8._8_8_;
    *(undefined1 **)(uVar13 + 0x15) = &stack0xffffffffffffffe8;
    *(undefined1 **)(uVar13 + 0x15) = &stack0xffffffffffffffe8;
    lVar11 = func_0x0001802cc6f3(0x2392,SUB168(auVar8 % auVar4,0));
    *(longlong *)(lVar12 + 0x11) = *(longlong *)(lVar12 + 0x11) + lVar11;
    *(undefined1 **)(uVar13 + 0x15) = &stack0xffffffffffffffe8;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

