
void FUN_180163150(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  undefined8 uVar1;
  ulonglong uVar2;
  ulonglong unaff_RBP;
  ulonglong uVar3;
  undefined8 unaff_R14;
  
  func_0x0001801747c2();
  LOCK();
  uVar1 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  uVar3 = unaff_RBP & 0x2bd6;
  do {
    uVar2 = (ulonglong)*(uint *)(uVar3 + 0x2a0);
    *(ulonglong *)(uVar3 + 0x278) = uVar2;
    *(uint *)(uVar3 + 0x274) = *(uint *)(uVar3 + 0x2a0);
    *(ulonglong *)(uVar3 + 0x268) = uVar2 - 0x38;
  } while (0x37 < uVar2 && uVar2 - 0x38 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801631e7. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801651b8 + *(int *)(&UNK_1801651b8 + *(longlong *)(uVar3 + 0x278) * 4)))
            (*(longlong *)(uVar3 + 0x278),
             &UNK_1801651b8 + *(int *)(&UNK_1801651b8 + *(longlong *)(uVar3 + 0x278) * 4),uVar1,
             unaff_R14);
  return;
}

