
undefined8 FUN_1806a3b00(longlong param_1,undefined8 param_2,undefined4 param_3,char param_4)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  cVar3 = FUN_18057a5b0(1);
  if (cVar3 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,1,&UNK_1807eb5c0,&UNK_1807eb5a0,0xe8,*(undefined4 *)(param_1 + -0x78),uVar5)
    ;
  }
  lVar1 = param_1 + 0x20;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  lVar2 = *(longlong *)(param_1 + 0x18);
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  if (lVar2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807eb550,&UNK_1807eb5a0,0xeb);
    }
    uVar5 = 0xe0000312;
  }
  else if (param_4 == '\0') {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807eb580,&UNK_1807eb5a0,0xf1);
    }
    uVar5 = 0xe0000718;
  }
  else {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    uVar5 = FUN_1805e2f90(0x180879580,*(undefined4 *)(param_1 + -0x78),param_2,param_3);
  }
  return uVar5;
}

