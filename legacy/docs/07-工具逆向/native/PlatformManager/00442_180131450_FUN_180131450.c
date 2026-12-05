
/* WARNING: Instruction at (ram,0x000180131485) overlaps instruction at (ram,0x000180131481)
    */

void FUN_180131450(char *param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  char *pcVar1;
  char *pcVar2;
  ulonglong unaff_RBP;
  ulonglong uVar3;
  undefined8 uVar4;
  
  func_0x000180137dd4();
  LOCK();
  uVar4 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  func_0x0001801313e9();
  pcVar1 = (char *)func_0x0001801313ee();
  uVar3 = unaff_RBP & 0x1f76;
  *pcVar1 = *pcVar1 + (char)pcVar1;
  param_1[0x48c889c1] = param_1[0x48c889c1] + (char)param_1;
  pcVar2 = (char *)((ulonglong)param_1 & 0xffffffff);
  while( true ) {
    *(char **)(uVar3 + 0x80) = param_1;
    *(int *)(uVar3 + 0x7c) = (int)pcVar1;
    *(char **)(uVar3 + 0x70) = pcVar2 + -0x11;
    if (pcVar2 < (char *)0x11 || pcVar2 + -0x11 == (char *)0x0) break;
    pcVar1 = (char *)(ulonglong)*(uint *)(uVar3 + 0x90);
    param_1 = pcVar1;
    pcVar2 = pcVar1;
  }
                    /* WARNING: Could not recover jumptable at 0x0001801314bf. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180131e10 + *(int *)(&UNK_180131e10 + *(longlong *)(uVar3 + 0x80) * 4)))
            (*(longlong *)(uVar3 + 0x80),
             &UNK_180131e10 + *(int *)(&UNK_180131e10 + *(longlong *)(uVar3 + 0x80) * 4),uVar4);
  return;
}

