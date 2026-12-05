
void FUN_18003c5a0(void)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  cVar1 = *(char *)((longlong)*(longlong **)(DAT_1802b21a0 + 8) + 0x19);
  plVar3 = *(longlong **)(DAT_1802b21a0 + 8);
  while (cVar1 == '\0') {
    FUN_18003c700(&DAT_1802b21a0,plVar3[2]);
    plVar2 = (longlong *)*plVar3;
    operator_delete(plVar3);
    plVar3 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  *(longlong *)(DAT_1802b21a0 + 8) = DAT_1802b21a0;
  *(longlong *)DAT_1802b21a0 = DAT_1802b21a0;
  *(longlong *)(DAT_1802b21a0 + 0x10) = DAT_1802b21a0;
  DAT_1802b21a8 = 0;
  return;
}

