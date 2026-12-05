
undefined4 FUN_18058b7a0(undefined4 *param_1)

{
  int iVar1;
  int iVar2;
  char cVar3;
  undefined8 uVar4;
  undefined4 uVar5;
  
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  cVar3 = FUN_1805a8fe0(0x180879460);
  if (cVar3 == '\0') {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    EnterCriticalSection(0x1808f6a18);
    iVar2 = iRam00000001808f6a48;
    LeaveCriticalSection(0x1808f6a18);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    EnterCriticalSection(0x1808f6940);
    iVar1 = iRam00000001808f6970;
    LeaveCriticalSection(0x1808f6940);
    if ((iVar2 < 1) && (iVar1 < 1)) {
      cVar3 = FUN_18057a5b0(3);
      if (cVar3 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,3,&UNK_1807ca480,&UNK_1807ca438,0x33,*param_1);
      }
      uVar5 = 0;
    }
    else {
      uVar5 = 1;
    }
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,2,&UNK_1807ca4e0,&UNK_1807ca438,0x3c,uVar5,iVar2,iVar1);
    }
  }
  else {
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,2,&UNK_1807ca460,&UNK_1807ca438,0x28);
    }
    uVar5 = 1;
  }
  return uVar5;
}

