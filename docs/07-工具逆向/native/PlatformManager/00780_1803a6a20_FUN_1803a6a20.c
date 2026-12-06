
void FUN_1803a6a20(longlong param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  short sVar1;
  ulonglong uVar2;
  longlong unaff_RBP;
  undefined4 *puVar3;
  
  sVar1 = func_0x0001803c0c3b();
  LOCK();
  puVar3 = *(undefined4 **)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(longlong *)(unaff_RBP + 0x78) = param_1 + -1;
  if (*(short *)(unaff_RBP + 0xa4) < sVar1) {
    *(int *)(unaff_RBP + 0xb0) = *(int *)(unaff_RBP + 0x8c) + -1;
    puVar3 = (undefined4 *)(*(longlong *)(unaff_RBP + 0x78) + -0x47c7);
    *puVar3 = 2;
  }
  else {
    *(undefined2 *)(unaff_RBP + 0xa0) = 0x1749;
    *(undefined4 *)(unaff_RBP + 0xb0) = 3;
  }
  do {
    uVar2 = (ulonglong)*(uint *)(unaff_RBP + 0xb0);
    *(ulonglong *)(unaff_RBP + 0x90) = uVar2;
    *(uint *)(unaff_RBP + 0x8c) = *(uint *)(unaff_RBP + 0xb0);
    *(ulonglong *)(unaff_RBP + 0x80) = uVar2 - 0x1a;
  } while (0x19 < uVar2 && uVar2 - 0x1a != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803a6acc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803a7708 + *(int *)(&UNK_1803a7708 + *(longlong *)(unaff_RBP + 0x90) * 4)))
            (*(longlong *)(unaff_RBP + 0x90),
             &UNK_1803a7708 + *(int *)(&UNK_1803a7708 + *(longlong *)(unaff_RBP + 0x90) * 4),puVar3)
  ;
  return;
}

