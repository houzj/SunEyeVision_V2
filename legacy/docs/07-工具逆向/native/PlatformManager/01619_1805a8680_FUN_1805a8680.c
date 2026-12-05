
undefined8 FUN_1805a8680(longlong param_1,char param_2)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807ce290,&UNK_1807ce1b0,0x1a6);
  }
  if (param_2 != '\0') {
    lVar1 = param_1 + 0xc0;
    *(undefined4 *)(param_1 + 0x7c) = 0;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    FUN_1805966b0(param_1 + 0xe8);
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
  }
  ResetEvent(*(undefined8 *)(param_1 + 0x68));
  return 0;
}

