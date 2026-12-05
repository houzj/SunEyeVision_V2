
/* WARNING: Control flow encountered bad instruction data */

void FUN_1804fd350(longlong param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  int *piVar7;
  longlong unaff_R14;
  longlong unaff_R15;
  
  uVar6 = func_0x00018055416c();
  LOCK();
  uVar1 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + uVar6;
  lVar3 = *(longlong *)(unaff_R15 + 0x1f);
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar6;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar4 = auVar4 * auVar5;
  if (unaff_R14 != lVar3) {
    iVar2 = *(int *)(auVar4._0_8_ + 0x2ac);
    piVar7 = (int *)(*(longlong *)(unaff_RBP + 0x6b8) + auVar4._8_8_ + -0x3498);
    *(int *)(unaff_RBP + 0x3f0) = *(int *)(unaff_RBP + 0x3bc) + -5;
    *piVar7 = iVar2 + -0x5863;
    *(int *)(unaff_RBP + 0x4e8) = 0x523c - (auVar4._0_4_ - *piVar7);
    do {
      uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x3f0);
      *(ulonglong *)(unaff_RBP + 0x3c0) = uVar6;
      *(uint *)(unaff_RBP + 0x3bc) = *(uint *)(unaff_RBP + 0x3f0);
      *(ulonglong *)(unaff_RBP + 0x3b0) = uVar6 - 0x51;
    } while (0x50 < uVar6 && uVar6 - 0x51 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001804fd4a5. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_18050081c + *(int *)(&UNK_18050081c + *(longlong *)(unaff_RBP + 0x3c0) * 4)))
              (*(longlong *)(unaff_RBP + 0x3c0),
               &UNK_18050081c + *(int *)(&UNK_18050081c + *(longlong *)(unaff_RBP + 0x3c0) * 4),
               uVar1);
    return;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

