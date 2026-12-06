
int FUN_1805962c0(undefined8 param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  
  puVar1 = (undefined8 *)*param_2;
  puVar2 = (undefined8 *)*puVar1;
  while( true ) {
    if (puVar2 == puVar1) {
      return 0;
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar4 = FUN_1805fa0a0(0x180879580,*(undefined4 *)(puVar2 + 3),*(undefined4 *)(puVar2 + 2),
                          *(undefined4 *)((longlong)puVar2 + 0x14),1);
    if (iVar4 != 0) break;
    puVar2 = (undefined8 *)*puVar2;
  }
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') {
    return iVar4;
  }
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
  FUN_18057a4b0(0x180879360,4,&UNK_1807cc480,&UNK_1807cc420,0x297,*(undefined4 *)(puVar2 + 3),
                *(undefined4 *)(puVar2 + 2),*(undefined4 *)((longlong)puVar2 + 0x14));
  return iVar4;
}

