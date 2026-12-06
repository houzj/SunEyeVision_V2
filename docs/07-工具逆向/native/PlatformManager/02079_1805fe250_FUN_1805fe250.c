
undefined4 FUN_1805fe250(undefined8 param_1)

{
  int iVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 uStackX_10;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar6;
  undefined8 uVar5;
  
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    uVar5 = CONCAT44(uVar6,0x27d);
    FUN_18057a4b0(uVar4,2,&UNK_1807dd3f0,&UNK_1807dd358,uVar5);
    uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  EnterCriticalSection(0x1808f6940);
  iVar1 = iRam00000001808f6970;
  LeaveCriticalSection(0x1808f6940);
  if (iVar1 < 1) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uVar5 = CONCAT44(uVar6,0x283);
      FUN_18057a4b0(uVar4,4,&UNK_1807dd3d0,&UNK_1807dd358,uVar5);
      uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
    }
    uVar3 = 0xe0000316;
  }
  else {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    EnterCriticalSection(0x1808f6a18);
    iVar1 = iRam00000001808f6a48;
    LeaveCriticalSection(0x1808f6a18);
    if (iVar1 < 1) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        uVar5 = CONCAT44(uVar6,0x28b);
        FUN_18057a4b0(uVar4,4,&UNK_1807dd3b0,&UNK_1807dd358,uVar5);
        uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
      }
      uVar3 = 0xe0000304;
    }
    else {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      cVar2 = FUN_1805f5520();
      if (cVar2 == '\0') {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          uVar5 = CONCAT44(uVar6,0x293);
          FUN_18057a4b0(uVar4,4,&UNK_1807cca48,&UNK_1807dd358,uVar5);
          uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
        }
        uVar3 = 0xe0000718;
      }
      else {
        uStackX_10 = 0;
        uVar6 = 0;
        uVar3 = FUN_180600c50(param_1,0xfa2,0,0,0,&uStackX_10);
      }
    }
  }
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807dd378,&UNK_1807dd358,CONCAT44(uVar6,0x2b9));
  }
  return uVar3;
}

