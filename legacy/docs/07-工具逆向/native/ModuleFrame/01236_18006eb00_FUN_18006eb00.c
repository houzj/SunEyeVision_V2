
void FUN_18006eb00(longlong param_1)

{
  longlong *plVar1;
  longlong lVar2;
  
  plVar1 = *(longlong **)(param_1 + 0x18);
  if (plVar1 == (longlong *)0x0) {
    return;
  }
  lVar2 = *plVar1;
  do {
    if (lVar2 == 0) {
LAB_18006eb58:
      operator_delete((void *)plVar1[4]);
                    /* WARNING: Could not recover jumptable at 0x00018006eb6a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      operator_delete(plVar1);
      return;
    }
    lVar2 = *plVar1;
    if (lVar2 == plVar1[2]) {
      if ((lVar2 != 0) && (lVar2 == plVar1[2])) {
        *(undefined8 *)(lVar2 + 8) = 0;
      }
      goto LAB_18006eb58;
    }
    lVar2 = *(longlong *)(lVar2 + 0x10);
    free((void *)*plVar1);
    *plVar1 = lVar2;
  } while( true );
}

