
/* WARNING: Possible PIC construction at 0x00018071aae3: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00018071aae8) */
/* WARNING: Removing unreachable block (ram,0x00018071aaf0) */

void FUN_18071aab0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  
  plVar1 = (longlong *)*param_1;
  lVar2 = *plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (lVar2 == *param_1) {
    lVar2 = *param_1;
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(lVar2);
  return;
}

