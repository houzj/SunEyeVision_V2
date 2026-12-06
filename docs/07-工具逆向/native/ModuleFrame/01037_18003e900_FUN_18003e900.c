
longlong * FUN_18003e900(longlong *param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  
  if (param_1 != param_2) {
    plVar2 = param_1 + 2;
    do {
      if (param_3 != (longlong *)0x0) {
        param_3[3] = 7;
        param_3[2] = 0;
        *(undefined2 *)param_3 = 0;
        if ((ulonglong)plVar2[1] < 8) {
          if (*plVar2 + 1 != 0) {
            memmove(param_3,plVar2 + -2,(*plVar2 + 1) * 2);
          }
        }
        else {
          *param_3 = plVar2[-2];
          plVar2[-2] = 0;
        }
        param_3[2] = *plVar2;
        param_3[3] = plVar2[1];
        plVar2[1] = 7;
        *plVar2 = 0;
        *(undefined2 *)(plVar2 + -2) = 0;
      }
      param_3 = param_3 + 4;
      plVar1 = plVar2 + 2;
      plVar2 = plVar2 + 4;
    } while (plVar1 != param_2);
  }
  return param_3;
}

