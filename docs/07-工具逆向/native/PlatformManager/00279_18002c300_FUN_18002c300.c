
void FUN_18002c300(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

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
    func_0x00018004f07c();
    if (!(bool)uVar3) break;
    LOCK();
    uVar2 = *(undefined8 *)(param_4 + 0x19);
    *(undefined8 *)(param_4 + 0x19) = param_3;
    UNLOCK();
    in_R10 = in_R10 - *(longlong *)(in_R11 + 0x1b);
    uVar3 = in_R10 == 0;
    func_0x00018002c3e8();
    param_3 = uVar2;
  } while (!(bool)uVar3);
  do {
    uVar1 = (ulonglong)*unaff_RBP;
    *(ulonglong *)(unaff_RBP + -2) = uVar1;
    unaff_RBP[-3] = *unaff_RBP;
    *(ulonglong *)(unaff_RBP + -6) = uVar1 - 5;
  } while (4 < uVar1 && uVar1 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002c362. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002c6a8 + *(int *)(&UNK_18002c6a8 + *(longlong *)(unaff_RBP + -2) * 4)))
            (*(longlong *)(unaff_RBP + -2),
             &UNK_18002c6a8 + *(int *)(&UNK_18002c6a8 + *(longlong *)(unaff_RBP + -2) * 4));
  return;
}

