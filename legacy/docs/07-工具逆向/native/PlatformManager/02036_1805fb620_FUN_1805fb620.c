
void FUN_1805fb620(longlong param_1)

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
DAT_1805fb678:
      __3_YAXPEAX_Z(plVar1[4]);
                    /* WARNING: Could not recover jumptable at 0x0001805fb68a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      __3_YAXPEAX_Z(plVar1);
      return;
    }
    lVar2 = *plVar1;
    if (lVar2 == plVar1[2]) {
      if ((lVar2 != 0) && (lVar2 == plVar1[2])) {
        *(undefined8 *)(lVar2 + 8) = 0;
      }
      goto DAT_1805fb678;
    }
    lVar2 = *(longlong *)(lVar2 + 0x10);
    free(*plVar1);
    *plVar1 = lVar2;
  } while( true );
}

