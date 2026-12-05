
undefined8 FUN_180594870(undefined8 param_1,longlong param_2,longlong *param_3)

{
  undefined8 *puVar1;
  int iVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  int iVar6;
  
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar4 = FUN_18069afd0(0x1808f6a10);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar2 = iRam00000001808f6a50;
  iVar6 = 0;
  for (puVar1 = *(undefined8 **)*param_3; puVar1 != (undefined8 *)*param_3;
      puVar1 = (undefined8 *)*puVar1) {
    if ((8 < *(uint *)(puVar1 + 2)) || ((0x1a8U >> (*(uint *)(puVar1 + 2) & 0x1f) & 1) == 0)) {
      iVar6 = iVar6 + 1;
    }
  }
  iVar6 = iVar6 + *(int *)(param_2 + 8);
  if (iRam00000001808f6a50 < iVar6 + iVar4) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      FUN_18057a4b0(0x180879360,4,&UNK_1807cbdc0,&UNK_1807cbe18,0xdf,iVar4,iVar6,iVar2);
    }
    uVar5 = 0xe0000301;
  }
  else {
    uVar5 = 0;
  }
  return uVar5;
}

