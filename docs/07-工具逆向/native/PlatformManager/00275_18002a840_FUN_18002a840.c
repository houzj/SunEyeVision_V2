
/* WARNING: Control flow encountered bad instruction data */

void FUN_18002a840(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 uVar2;
  longlong in_R10;
  longlong in_R11;
  byte in_ZF;
  undefined1 uVar3;
  
  uVar3 = (in_ZF & 1) != 0;
  do {
    func_0x00018004bae4();
    if (!(bool)uVar3) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    LOCK();
    uVar2 = *(undefined8 *)(param_4 + 0x19);
    *(undefined8 *)(param_4 + 0x19) = param_3;
    UNLOCK();
    in_R10 = in_R10 - *(longlong *)(in_R11 + 0x1b);
    uVar3 = in_R10 == 0;
    func_0x00018002a928();
    param_3 = uVar2;
  } while (!(bool)uVar3);
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + -0x20);
    *(ulonglong *)(unaff_RBP + -0x30) = uVar1;
    *(uint *)(unaff_RBP + -0x34) = *(uint *)(unaff_RBP + -0x20);
    *(ulonglong *)(unaff_RBP + -0x40) = uVar1 - 4;
  } while (3 < uVar1 && uVar1 - 4 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002a8a1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002aa98 + *(int *)(&UNK_18002aa98 + *(longlong *)(unaff_RBP + -0x30) * 4)))
            (*(longlong *)(unaff_RBP + -0x30),
             &UNK_18002aa98 + *(int *)(&UNK_18002aa98 + *(longlong *)(unaff_RBP + -0x30) * 4));
  return;
}

