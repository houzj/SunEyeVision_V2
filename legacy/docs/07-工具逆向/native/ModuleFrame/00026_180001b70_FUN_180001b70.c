
void FUN_180001b70(ulonglong *param_1)

{
  longlong *plVar1;
  
  if ((*param_1 & 1) == 0) {
    *param_1 = 0;
    return;
  }
  plVar1 = (longlong *)(*param_1 & 0xfffffffffffffffe);
  if ((plVar1[1] == 0) && (plVar1 != (longlong *)0x0)) {
    if (*plVar1 != 0) {
      FUN_1801a50f0(plVar1);
    }
    operator_delete(plVar1);
    *param_1 = 0;
    return;
  }
  *param_1 = 0;
  return;
}

