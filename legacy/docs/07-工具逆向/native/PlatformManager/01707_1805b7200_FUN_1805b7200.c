
undefined8 FUN_1805b7200(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    plVar3 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar3 = (longlong *)*plVar3;
    }
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cff70,&UNK_1807cff40,0x2ea,plVar3);
  }
  FUN_1805b4ed0();
  FUN_1805b73a0(param_1);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cfee8,&UNK_1807cff40,0x2f5);
  }
  return 0;
}

