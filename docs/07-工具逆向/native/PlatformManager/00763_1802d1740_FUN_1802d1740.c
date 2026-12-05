
void FUN_1802d1740(longlong param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong uVar1;
  uint uVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong unaff_RBP;
  ulonglong uVar5;
  longlong unaff_RSI;
  
  lVar3 = func_0x00018039063b();
  uVar5 = unaff_RBP & 0x7716;
  LOCK();
  uVar1 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar3 * unaff_RSI;
  do {
    uVar2 = *(uint *)(uVar5 - 0x20);
    uVar4 = (ulonglong)uVar2;
    *(ulonglong *)(uVar5 - 0x30) = uVar4;
    *(uint *)(uVar5 - 0x34) = uVar2;
    *(ulonglong *)(uVar5 - 0x40) = uVar4 - 3;
  } while (2 < uVar4 && uVar4 - 3 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802d17c3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802d1a30 + *(int *)(&UNK_1802d1a30 + *(longlong *)(uVar5 - 0x30) * 4)))
            (*(longlong *)(uVar5 - 0x30),
             &UNK_1802d1a30 + *(int *)(&UNK_1802d1a30 + *(longlong *)(uVar5 - 0x30) * 4),~uVar1,
             param_4 | 0x45a);
  return;
}

