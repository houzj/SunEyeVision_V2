
/* WARNING: Instruction at (ram,0x0001801312ad) overlaps instruction at (ram,0x0001801312a7)
    */

void FUN_180131280(undefined8 param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  byte *pbVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong unaff_RBP;
  ulonglong uVar4;
  
  uVar2 = func_0x000180137960();
  uVar4 = unaff_RBP & 0x1ff6;
  lRamffffffff8bc332c3 = lRamffffffff8bc332c3 + uVar2;
  pbVar1 = (byte *)(param_4 + 0x48c889c1);
  *pbVar1 = *pbVar1 >> 1 | *pbVar1 << 7;
  uVar3 = 0x32b2;
  while( true ) {
    *(ulonglong *)(uVar4 - 0x40) = uVar3;
    *(int *)(uVar4 - 0x44) = (int)uVar2;
    *(ulonglong *)(uVar4 - 0x50) = uVar3 - 3;
    if (uVar3 < 3 || uVar3 - 3 == 0) break;
    uVar2 = (ulonglong)*(uint *)(uVar4 - 0x30);
    uVar3 = uVar2;
  }
                    /* WARNING: Could not recover jumptable at 0x0001801312de. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18013143c + *(int *)(&UNK_18013143c + *(longlong *)(uVar4 - 0x40) * 4)))
            (*(longlong *)(uVar4 - 0x40),
             &UNK_18013143c + *(int *)(&UNK_18013143c + *(longlong *)(uVar4 - 0x40) * 4),~param_3);
  return;
}

