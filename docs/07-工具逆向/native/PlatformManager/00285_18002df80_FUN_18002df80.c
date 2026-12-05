
/* WARNING: Control flow encountered bad instruction data */

void FUN_18002df80(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  ulonglong uVar1;
  uint *unaff_RBP;
  undefined8 uVar2;
  longlong in_R10;
  longlong in_R11;
  byte in_ZF;
  undefined1 uVar3;
  
  uVar3 = (in_ZF & 1) != 0;
  do {
    func_0x00018005322a();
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
    func_0x00018002e068();
    param_3 = uVar2;
  } while (!(bool)uVar3);
  do {
    uVar1 = (ulonglong)*unaff_RBP;
    *(ulonglong *)(unaff_RBP + -4) = uVar1;
    unaff_RBP[-5] = *unaff_RBP;
    *(ulonglong *)(unaff_RBP + -8) = uVar1 - 5;
  } while (4 < uVar1 && uVar1 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002dfe2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002e350 + *(int *)(&UNK_18002e350 + *(longlong *)(unaff_RBP + -4) * 4)))
            (*(longlong *)(unaff_RBP + -4),
             &UNK_18002e350 + *(int *)(&UNK_18002e350 + *(longlong *)(unaff_RBP + -4) * 4));
  return;
}

