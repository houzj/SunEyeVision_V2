
/* WARNING: Possible PIC construction at 0x00018071aa58: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00018071aa5d) */

void FUN_18071aa40(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  
  lVar3 = param_1[2];
  if (lVar3 == 0) {
    plVar1 = (longlong *)*param_1;
    plVar2 = (longlong *)*plVar1;
    *plVar1 = (longlong)plVar1;
    *(longlong *)(*param_1 + 8) = *param_1;
    param_1[1] = 0;
    if (plVar2 != (longlong *)*param_1) {
      do {
        plVar2 = (longlong *)*plVar2;
        func_0x000180745cac();
      } while (plVar2 != (longlong *)*param_1);
    }
    lVar3 = *param_1;
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(lVar3);
  return;
}

