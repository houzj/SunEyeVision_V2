
void FUN_180029430(longlong param_1,undefined8 param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  ulonglong uVar5;
  undefined8 *unaff_RBP;
  ulonglong unaff_RSI;
  char cVar6;
  bool bVar7;
  undefined *puStack_10;
  
  lVar1 = func_0x0001800490f7();
  LOCK();
  lVar3 = *(longlong *)(param_4 + 0x19);
  *(longlong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
  *(BADSPACEBASE **)((longlong)unaff_RBP + 0x15) = register0x00000020;
  puStack_10 = &UNK_18002946b;
  lVar1 = func_0x00018002942b();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
  uVar5 = *(ulonglong *)(0x17 - (lVar3 + 0x18));
  cVar6 = unaff_RSI < uVar5;
  bVar7 = unaff_RSI == uVar5;
  puStack_10 = &UNK_180029491;
  uVar2 = func_0x0001800292b1();
  if (!bVar7) {
    out(99,(char)uVar2);
    unaff_RBP[1] = CONCAT71((int7)((ulonglong)uVar2 >> 8),((char)uVar2 + '\x11') - cVar6);
    *unaff_RBP = 0x10;
    puStack_10 = &UNK_1800295fc;
    lVar3 = FUN_180746640();
    lVar3 = -lVar3;
    unaff_RBP[0x16] = &stack0x000076df + lVar3;
    *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18002961f;
    lVar1 = FUN_180746640();
    lVar1 = -lVar1;
    unaff_RBP[0x15] = &stack0x000077d5 + lVar1 + lVar3;
    *(undefined **)((longlong)&puStack_10 + lVar1 + lVar3) = &UNK_18002963b;
    lVar4 = FUN_180746640();
    *(int *)(unaff_RBP + 10) = *(int *)((longlong)unaff_RBP + 0x3c) + -4;
    unaff_RBP[0x11] = &stack0x00002d35 + ((lVar1 + lVar3) - lVar4);
  }
  do {
    uVar5 = (ulonglong)*(uint *)(unaff_RBP + 10);
    unaff_RBP[8] = uVar5;
    *(uint *)((longlong)unaff_RBP + 0x3c) = *(uint *)(unaff_RBP + 10);
    unaff_RBP[6] = uVar5 - 10;
  } while (9 < uVar5 && uVar5 - 10 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800294d3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180029c34 + *(int *)(&UNK_180029c34 + unaff_RBP[8] * 4)))
            (unaff_RBP[8],&UNK_180029c34 + *(int *)(&UNK_180029c34 + unaff_RBP[8] * 4));
  return;
}

