
void FUN_18003bd60(longlong param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  int iVar1;
  ulonglong uVar2;
  ulonglong *unaff_RBP;
  undefined8 uVar3;
  longlong in_R10;
  longlong in_R11;
  byte in_ZF;
  undefined1 uVar4;
  
  uVar4 = (in_ZF & 1) != 0;
  do {
    iVar1 = func_0x000180066eb6();
    if (!(bool)uVar4) {
      *(int *)(unaff_RBP + 2) = (int)param_2 + iVar1;
      *(ulonglong *)(unaff_RBP[-4] + 8) = unaff_RBP[-3] - (param_1 + -0x76a9);
      break;
    }
    LOCK();
    uVar3 = *(undefined8 *)(param_4 + 0x19);
    *(undefined8 *)(param_4 + 0x19) = param_3;
    UNLOCK();
    in_R10 = in_R10 - *(longlong *)(in_R11 + 0x1b);
    uVar4 = in_R10 == 0;
    func_0x00018003be48();
    param_3 = uVar3;
  } while (!(bool)uVar4);
  do {
    uVar2 = (ulonglong)(uint)unaff_RBP[2];
    *unaff_RBP = uVar2;
    *(uint *)((longlong)unaff_RBP + -4) = (uint)unaff_RBP[2];
    unaff_RBP[-2] = uVar2 - 6;
  } while (5 < uVar2 && uVar2 - 6 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018003bdc1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18003c118 + *(int *)(&UNK_18003c118 + *unaff_RBP * 4)))
            (*unaff_RBP,&UNK_18003c118 + *(int *)(&UNK_18003c118 + *unaff_RBP * 4));
  return;
}

