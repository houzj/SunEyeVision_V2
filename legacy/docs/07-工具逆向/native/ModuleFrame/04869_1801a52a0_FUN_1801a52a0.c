
void FUN_1801a52a0(void)

{
  longlong *plVar1;
  
  plVar1 = DAT_1802b1618;
  if (DAT_1802b1618 != (longlong *)0x0) {
    if (*DAT_1802b1618 != 0) {
      FUN_1801a50f0(DAT_1802b1618);
    }
    operator_delete(plVar1);
    return;
  }
  return;
}

