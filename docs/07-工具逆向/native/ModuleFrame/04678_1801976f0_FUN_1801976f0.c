
void FUN_1801976f0(void)

{
  longlong *plVar1;
  
  plVar1 = DAT_1802b15d0;
  if (DAT_1802b15d0 != (longlong *)0x0) {
    if (*DAT_1802b15d0 != 0) {
      FUN_1801a50f0(DAT_1802b15d0);
    }
    operator_delete(plVar1);
  }
  DAT_1802b15d0 = (longlong *)0x0;
  return;
}

