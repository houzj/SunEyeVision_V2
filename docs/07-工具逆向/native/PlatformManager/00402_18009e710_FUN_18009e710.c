
/* WARNING: Control flow encountered bad instruction data */

void FUN_18009e710(longlong param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  char *pcVar7;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  undefined1 auStackX_8 [32];
  
  uVar6 = func_0x0001800b62d2();
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar6;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar4 * auVar5,8);
  pcVar7 = (char *)(SUB168((auVar4 * auVar5) / auVar3,0) * unaff_RSI);
  if (param_1 == 1) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  uVar6 = *(ulonglong *)(unaff_R13 + 0x4abb);
  *(undefined1 **)(unaff_RBP + 0x15) = auStackX_8;
  if ((uVar6 & unaff_R12) != 0) {
    LOCK();
    puVar1 = (undefined8 *)((param_4 | 0x431a) + 0x19);
    uVar2 = *puVar1;
    *puVar1 = param_3;
    UNLOCK();
    LOCK();
    *(undefined8 *)((param_4 | 0x431a) + 0x19) = uVar2;
    UNLOCK();
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  out(0x19,(char)pcVar7);
  *pcVar7 = *pcVar7 + (char)pcVar7;
  *(int *)(unaff_RBP + 0x21c) = *(int *)(unaff_RBP + 0x23c) + -2;
  if (*(short *)(unaff_RBP + 0x250) < 0x7415) {
    *(undefined4 *)(unaff_RBP + 0x270) = *(undefined4 *)(unaff_RBP + 0x21c);
    *(longlong *)(unaff_RBP + 0x1b0) = *(longlong *)(unaff_RBP + 0x78) + -0x3723;
    *(longlong *)(unaff_RBP + 0x1a8) = *(longlong *)(unaff_RBP + 0x428) + -0x20de;
    if (*(short *)(unaff_RBP + 0x250) < 0x5d86) {
      **(undefined4 **)(unaff_RBP + 0x1b0) = 0;
      **(undefined4 **)(unaff_RBP + 0x1a8) = 0;
      goto code_r0x00018009e7fa;
    }
  }
  *(undefined4 *)(unaff_RBP + 0x270) = 0x13;
  *(undefined2 *)(unaff_RBP + 0x254) = 0xc96;
code_r0x00018009e7fa:
  do {
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x240) = uVar6;
    *(uint *)(unaff_RBP + 0x23c) = *(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x230) = uVar6 - 0x39;
  } while (0x38 < uVar6 && uVar6 - 0x39 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018009e83a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800a0854 + *(int *)(&UNK_1800a0854 + *(longlong *)(unaff_RBP + 0x240) * 4)))
            (*(longlong *)(unaff_RBP + 0x240),
             &UNK_1800a0854 + *(int *)(&UNK_1800a0854 + *(longlong *)(unaff_RBP + 0x240) * 4));
  return;
}

