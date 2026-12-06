
undefined8 FUN_1806ac6c0(longlong param_1,longlong param_2)

{
  char cVar1;
  char cVar2;
  char *pcVar3;
  undefined8 uVar4;
  longlong *plVar5;
  longlong lVar6;
  
  plVar5 = *(longlong **)(param_1 + 0x28);
  do {
    if (plVar5 == (longlong *)0x0) {
      return 0;
    }
    pcVar3 = (char *)(plVar5[7] + 0x10);
    lVar6 = param_2 - (longlong)pcVar3;
    do {
      cVar1 = *pcVar3;
      cVar2 = pcVar3[lVar6];
      if (cVar1 != cVar2) break;
      pcVar3 = pcVar3 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) {
code_r0x0001806ac720:
      lVar6 = (**(code **)(*plVar5 + 0x30))(plVar5);
      if (lVar6 != 0) {
                    /* WARNING: Could not recover jumptable at 0x0001806ac78d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        uVar4 = (**(code **)(*plVar5 + 0x30))(plVar5);
        return uVar4;
      }
      plVar5 = (longlong *)plVar5[9];
      if (plVar5 == (longlong *)0x0) {
        return 0;
      }
      do {
        pcVar3 = (char *)(plVar5[7] + 0x10);
        lVar6 = param_2 - (longlong)pcVar3;
        do {
          cVar1 = *pcVar3;
          cVar2 = pcVar3[lVar6];
          if (cVar1 != cVar2) break;
          pcVar3 = pcVar3 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) goto code_r0x0001806ac720;
        plVar5 = (longlong *)plVar5[9];
        if (plVar5 == (longlong *)0x0) {
          return 0;
        }
      } while( true );
    }
    plVar5 = (longlong *)plVar5[9];
  } while( true );
}

