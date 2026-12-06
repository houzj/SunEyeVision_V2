
undefined8 FUN_1805afd90(longlong param_1)

{
  int iVar1;
  char cVar2;
  undefined8 uVar3;
  
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  EnterCriticalSection(0x1808f6940);
  iVar1 = iRam00000001808f6970;
  LeaveCriticalSection(0x1808f6940);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  if (iVar1 < iRam00000001808f6934) {
    uVar3 = FUN_180594870();
    if (((int)uVar3 == 0) && (*(int *)(param_1 + 0xe8) == 1)) {
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,2,&UNK_1807cd840,&UNK_1807cf2b8,0x430);
      }
      uVar3 = FUN_1805af5c0();
      if (((int)uVar3 == 0) && (uVar3 = FUN_180594a00(), (int)uVar3 == 0)) {
        uVar3 = FUN_1805af880();
      }
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807cf2e0,&UNK_1807cf2b8,0x41a);
    }
    uVar3 = 0xe0000326;
  }
  return uVar3;
}

