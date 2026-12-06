
/* WARNING: Possible PIC construction at 0x0001806c7b78: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0001806c7b96: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00018071aa58: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001806c7b9c) */
/* WARNING: Removing unreachable block (ram,0x00018071aa40) */
/* WARNING: Removing unreachable block (ram,0x00018071aa58) */
/* WARNING: Removing unreachable block (ram,0x0001806c7b7d) */
/* WARNING: Removing unreachable block (ram,0x00018071aa5d) */
/* WARNING: Removing unreachable block (ram,0x00018071aa69) */
/* WARNING: Removing unreachable block (ram,0x00018071aa82) */
/* WARNING: Removing unreachable block (ram,0x00018071aa92) */

void FUN_1806c7b40(longlong param_1)

{
  longlong lVar1;
  
  FUN_1806e5610(param_1 + 0x1c8);
  lVar1 = *(longlong *)(param_1 + 0x198);
  if (lVar1 == 0) {
    FUN_1806e2840((longlong *)(param_1 + 0x188));
    lVar1 = *(longlong *)(param_1 + 0x188);
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(lVar1);
  return;
}

