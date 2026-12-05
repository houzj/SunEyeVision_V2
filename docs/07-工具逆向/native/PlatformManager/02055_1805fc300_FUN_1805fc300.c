
void FUN_1805fc300(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  ulonglong uVar2;
  
  while( true ) {
    uVar2 = func_0x0001805d2dc0(param_2);
    if ((0x20 < (byte)uVar2) || ((0x100002600U >> (uVar2 & 0x3f) & 1) == 0)) break;
    plVar1 = (longlong *)*param_2;
    if (*plVar1 != plVar1[2]) {
      *plVar1 = *plVar1 + 1;
    }
  }
  return;
}

