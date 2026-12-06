
undefined * FUN_180758304(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    plVar3 = *(longlong **)(param_2 + 0x68);
    if (0xf < (ulonglong)plVar3[3]) {
      plVar3 = (longlong *)*plVar3;
    }
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,4,&UNK_1807ed6c0,&UNK_1807ed600,0x58,*(undefined4 *)(param_2 + 0x50),plVar3)
    ;
  }
  return &UNK_1806b5357;
}

