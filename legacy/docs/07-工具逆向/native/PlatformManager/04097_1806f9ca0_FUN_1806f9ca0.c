
/* WARNING: Possible PIC construction at 0x0001806f9ce0: Changing call to branch */

void FUN_1806f9ca0(undefined8 *param_1)

{
  longlong lVar1;
  
  *param_1 = &UNK_18076ae70;
  lVar1 = param_1[2];
  if ((lVar1 == 0) || (param_1[1] != 0)) {
    DeleteCriticalSection(param_1[5]);
    lVar1 = param_1[5];
  }
  else {
    FUN_1807055d0(lVar1);
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(lVar1);
  return;
}

