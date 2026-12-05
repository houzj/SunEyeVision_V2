
void FUN_1806ad360(longlong param_1,undefined8 param_2,uint param_3)

{
  ulonglong uVar1;
  
  if (0 < (int)param_3) {
    uVar1 = (ulonglong)param_3;
    do {
      fprintf(param_2,&UNK_1807d194c);
      uVar1 = uVar1 - 1;
    } while (uVar1 != 0);
  }
                    /* WARNING: Could not recover jumptable at 0x0001806ad3b6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  fprintf(param_2,&UNK_1807eca28,*(longlong *)(param_1 + 0x38) + 0x10);
  return;
}

