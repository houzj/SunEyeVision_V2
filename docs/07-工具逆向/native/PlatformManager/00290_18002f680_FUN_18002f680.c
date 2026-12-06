
void FUN_18002f680(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong *unaff_RBP;
  longlong unaff_retaddr;
  
  lVar1 = func_0x0001800572ce();
  LOCK();
  *(undefined8 *)(unaff_retaddr + 0x19) = param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
  *(undefined1 **)((longlong)unaff_RBP + 0x15) = &stack0x00000008;
  func_0x00018002f67f();
  do {
    uVar2 = (ulonglong)*(uint *)(unaff_RBP + 4);
    unaff_RBP[2] = uVar2;
    *(uint *)((longlong)unaff_RBP + 0xc) = *(uint *)(unaff_RBP + 4);
    *unaff_RBP = uVar2 - 5;
  } while (4 < uVar2 && uVar2 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002f703. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002faf8 + *(int *)(&UNK_18002faf8 + unaff_RBP[2] * 4)))
            (unaff_RBP[2],&UNK_18002faf8 + *(int *)(&UNK_18002faf8 + unaff_RBP[2] * 4));
  return;
}

