
/* WARNING: Possible PIC construction at 0x0001806c77e2: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001806c77e7) */

void FUN_1806c77d0(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = param_1[2];
  if (lVar1 == 0) {
    FUN_18059fa80(param_1);
    lVar1 = *param_1;
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(lVar1);
  return;
}

