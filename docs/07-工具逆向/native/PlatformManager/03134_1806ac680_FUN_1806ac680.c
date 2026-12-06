
undefined8 FUN_1806ac680(longlong param_1)

{
  longlong *plVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  plVar1 = *(longlong **)(param_1 + 0x28);
  while( true ) {
    if (plVar1 == (longlong *)0x0) {
      return 0;
    }
    lVar2 = (**(code **)(*plVar1 + 0x30))(plVar1);
    if (lVar2 != 0) break;
    plVar1 = (longlong *)plVar1[9];
  }
                    /* WARNING: Could not recover jumptable at 0x0001806ac6ba. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar3 = (**(code **)(*plVar1 + 0x30))(plVar1);
  return uVar3;
}

