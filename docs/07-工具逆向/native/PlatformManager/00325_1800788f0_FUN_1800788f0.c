
/* WARNING: Instruction at (ram,0x00018007894f) overlaps instruction at (ram,0x000180078949)
    */

void FUN_1800788f0(longlong param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  byte *pbVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong *unaff_RBP;
  
  uVar3 = func_0x000180081a83();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + uVar3;
  LOCK();
  uVar4 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  if (param_1 != 1) {
    return;
  }
  LOCK();
  uVar2 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = uVar4;
  UNLOCK();
  pbVar1 = (byte *)((param_4 | 0x265a) + 0x48c889c1);
  *pbVar1 = *pbVar1 & (byte)(param_4 | 0x265a);
  uVar4 = 0;
  while( true ) {
    unaff_RBP[2] = uVar4;
    *(int *)((longlong)unaff_RBP + 0xc) = (int)uVar3;
    *unaff_RBP = uVar4 - 9;
    if (uVar4 < 9 || uVar4 - 9 == 0) break;
    uVar3 = (ulonglong)*(uint *)(unaff_RBP + 4);
    uVar4 = uVar3;
  }
                    /* WARNING: Could not recover jumptable at 0x000180078980. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180078f54 + *(int *)(&UNK_180078f54 + unaff_RBP[2] * 4)))
            (unaff_RBP[2],&UNK_180078f54 + *(int *)(&UNK_180078f54 + unaff_RBP[2] * 4),~uVar2);
  return;
}

