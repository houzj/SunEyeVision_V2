
/* WARNING: Possible PIC construction at 0x0001806c7792: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001806c7797) */

void FUN_1806c7780(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = param_1[2];
  if (lVar1 == 0) {
    FUN_1806e2840(param_1);
    lVar1 = *param_1;
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(lVar1);
  return;
}

