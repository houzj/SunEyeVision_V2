
/* WARNING: Instruction at (ram,0x000180443947) overlaps instruction at (ram,0x000180443941)
    */

void FUN_180443770(undefined8 param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  byte *pbVar1;
  byte bVar2;
  uint uVar3;
  longlong lVar4;
  ulonglong unaff_RBP;
  ulonglong uVar6;
  undefined4 *unaff_RSI;
  longlong unaff_GS_OFFSET;
  char *pcVar5;
  
  func_0x0001804b8322();
  lVar4 = func_0x000180443882();
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
  if ((unaff_RBP & 0x2216) == 0) {
    func_0x0001804438e0();
                    /* WARNING: Could not recover jumptable at 0x000180443763. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (**(code **)((longlong)unaff_RSI + 0x66))();
    return;
  }
  *(char *)(unaff_GS_OFFSET + lVar4) = *(char *)(unaff_GS_OFFSET + lVar4) + (char)lVar4;
  pbVar1 = (byte *)((unaff_RBP & 0x2216) - 0x7b);
  bVar2 = *pbVar1;
  *pbVar1 = *pbVar1 + 0x32;
  *(undefined4 *)(param_3 + 0x18) = *unaff_RSI;
  uVar3 = ((int)lVar4 + -0x49000000) - (uint)(0xcd < bVar2);
  pcVar5 = (char *)(ulonglong)uVar3;
  uVar6 = unaff_RBP & 0x216;
  *pcVar5 = *pcVar5 + (char)uVar3;
  while( true ) {
    *(char **)(uVar6 + 0x508) = pcVar5;
    *(int *)(uVar6 + 0x504) = (int)pcVar5;
    *(char **)(uVar6 + 0x4f8) = pcVar5 + -0x5c;
    if (pcVar5 < (char *)0x5c || pcVar5 + -0x5c == (char *)0x0) break;
    pcVar5 = (char *)(ulonglong)*(uint *)(uVar6 + 0x540);
  }
                    /* WARNING: Could not emulate address calculation at 0x000180443979 */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180447bc0 + *(int *)(&UNK_180447bc0 + *(longlong *)(uVar6 + 0x508) * 4)))
            (*(longlong *)(uVar6 + 0x508),
             &UNK_180447bc0 + *(int *)(&UNK_180447bc0 + *(longlong *)(uVar6 + 0x508) * 4),~param_3,
             param_4 | 0x19da);
  return;
}

