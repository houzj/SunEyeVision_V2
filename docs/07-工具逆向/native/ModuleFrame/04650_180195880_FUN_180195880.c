
void FUN_180195880(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  if ((param_1 != param_2) && (plVar3 = param_1 + 1, plVar3 != param_2)) {
    do {
      lVar1 = *plVar3;
      if (*(int *)(lVar1 + 0x38) < *(int *)(*param_1 + 0x38)) {
        lVar2 = (longlong)plVar3 - (longlong)param_1 >> 3;
        memmove(plVar3 + (1 - lVar2),param_1,lVar2 * 8);
        *param_1 = lVar1;
      }
      else {
        lVar2 = plVar3[-1];
        plVar4 = plVar3;
        plVar5 = plVar3;
        if (*(int *)(lVar1 + 0x38) < *(int *)(lVar2 + 0x38)) {
          do {
            plVar5 = plVar4 + -1;
            *plVar4 = lVar2;
            lVar2 = plVar4[-2];
            plVar4 = plVar5;
          } while (*(int *)(lVar1 + 0x38) < *(int *)(lVar2 + 0x38));
        }
        *plVar5 = lVar1;
      }
      plVar3 = plVar3 + 1;
    } while (plVar3 != param_2);
  }
  return;
}

