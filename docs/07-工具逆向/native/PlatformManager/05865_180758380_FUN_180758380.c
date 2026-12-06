
undefined * FUN_180758380(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    plVar3 = *(longlong **)(param_2 + 0x70);
    if (0xf < (ulonglong)plVar3[3]) {
      plVar3 = (longlong *)*plVar3;
    }
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,4,&UNK_1807ed660,&UNK_1807ed6a0,0x79,plVar3);
  }
  return &UNK_1806b54f8;
}

