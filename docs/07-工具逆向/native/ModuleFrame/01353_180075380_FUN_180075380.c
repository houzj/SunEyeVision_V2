
undefined4 * FUN_180075380(longlong *param_1,longlong *param_2,undefined4 *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  if (param_1 != param_2) {
    plVar3 = (longlong *)(param_3 + 8);
    plVar2 = param_1 + 3;
    do {
      if (param_3 != (undefined4 *)0x0) {
        plVar1 = plVar3 + -3;
        *param_3 = (int)plVar2[-3];
        *plVar3 = 0xf;
        plVar3[-1] = 0;
        *(undefined1 *)plVar1 = 0;
        if ((ulonglong)plVar2[1] < 0x10) {
          if (*plVar2 + 1U != 0) {
            memmove(plVar1,plVar2 + -2,*plVar2 + 1U);
          }
        }
        else {
          *plVar1 = plVar2[-2];
          plVar2[-2] = 0;
        }
        plVar3[-1] = *plVar2;
        *plVar3 = plVar2[1];
        plVar2[1] = 0xf;
        *plVar2 = 0;
        *(undefined1 *)(plVar2 + -2) = 0;
      }
      param_3 = param_3 + 10;
      plVar3 = plVar3 + 5;
      plVar1 = plVar2 + 2;
      plVar2 = plVar2 + 5;
    } while (plVar1 != param_2);
  }
  return param_3;
}

