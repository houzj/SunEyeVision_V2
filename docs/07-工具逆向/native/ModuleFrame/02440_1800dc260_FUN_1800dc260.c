
longlong * FUN_1800dc260(longlong *param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  if (param_1 != param_2) {
    plVar3 = param_3 + 4;
    plVar2 = param_1 + 3;
    do {
      if (param_3 != (longlong *)0x0) {
        plVar1 = plVar3 + -3;
        *param_3 = plVar2[-3];
        *plVar3 = 7;
        plVar3[-1] = 0;
        *(undefined2 *)plVar1 = 0;
        if ((ulonglong)plVar2[1] < 8) {
          if (*plVar2 + 1 != 0) {
            memmove(plVar1,plVar2 + -2,(*plVar2 + 1) * 2);
          }
        }
        else {
          *plVar1 = plVar2[-2];
          plVar2[-2] = 0;
        }
        plVar3[-1] = *plVar2;
        *plVar3 = plVar2[1];
        plVar2[1] = 7;
        *plVar2 = 0;
        *(undefined2 *)(plVar2 + -2) = 0;
      }
      param_3 = param_3 + 5;
      plVar3 = plVar3 + 5;
      plVar1 = plVar2 + 2;
      plVar2 = plVar2 + 5;
    } while (plVar1 != param_2);
  }
  return param_3;
}

