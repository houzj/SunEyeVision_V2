
void FUN_1805714c0(ulonglong *param_1)

{
  longlong *plVar1;
  
  if ((*param_1 & 1) == 0) {
    *param_1 = 0;
    return;
  }
  plVar1 = (longlong *)(*param_1 & 0xfffffffffffffffe);
  if ((plVar1[1] == 0) && (plVar1 != (longlong *)0x0)) {
    if (*plVar1 != 0) {
      FUN_1806f69a0(plVar1);
    }
    __3_YAXPEAX_Z(plVar1);
    *param_1 = 0;
    return;
  }
  *param_1 = 0;
  return;
}

