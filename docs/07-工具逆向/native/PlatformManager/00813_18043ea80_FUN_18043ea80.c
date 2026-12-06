
void FUN_18043ea80(longlong param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  ulonglong unaff_RBP;
  ulonglong uVar3;
  longlong in_FS_OFFSET;
  
  lVar1 = func_0x0001804b26f7();
  *(int *)(in_FS_OFFSET + lVar1) = *(int *)(in_FS_OFFSET + lVar1) + (int)lVar1;
  *(char *)(param_1 + 0x54) = *(char *)(param_1 + 0x54) + (char)param_1;
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
  func_0x00018043ec6f();
  uVar3 = unaff_RBP & 0x7e56;
  *(longlong *)(uVar3 + 0x7a8) = **(longlong **)(uVar3 + 0x598) + 0x400f;
  do {
    uVar2 = (ulonglong)*(uint *)(uVar3 + 0x640);
    *(ulonglong *)(uVar3 + 0x5f8) = uVar2;
    *(uint *)(uVar3 + 0x5f4) = *(uint *)(uVar3 + 0x640);
    *(ulonglong *)(uVar3 + 0x5e8) = uVar2 - 0x66;
  } while (0x65 < uVar2 && uVar2 - 0x66 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018043ec36. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180443588 + *(int *)(&UNK_180443588 + *(longlong *)(uVar3 + 0x5f8) * 4)))
            (*(longlong *)(uVar3 + 0x5f8),
             &UNK_180443588 + *(int *)(&UNK_180443588 + *(longlong *)(uVar3 + 0x5f8) * 4));
  return;
}

